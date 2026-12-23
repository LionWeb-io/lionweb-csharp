// Copyright 2025 TRUMPF Laser SE and other contributors
// 
// Licensed under the Apache License, Version 2.0 (the "License")
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
// 
// SPDX-FileCopyrightText: 2024 TRUMPF Laser SE and other contributors
// SPDX-License-Identifier: Apache-2.0

namespace LionWeb.Core.Migration;

using M1;
using M2;
using M3;
using System.Diagnostics.CodeAnalysis;
using Utilities;

/// Extensions useful to work with <see cref="LenientNode"/>s during Migration.
public static class MigrationExtensions
{
    /// All <see cref="M1Extensions.Descendants"/> of <paramref name="nodes"/>, including annotations.
    public static IEnumerable<LenientNode> Descendants(this List<LenientNode> nodes) =>
        nodes.SelectMany(Descendants);

    /// All <see cref="M1Extensions.Descendants"/> of <paramref name="node"/>, including annotations.
    public static IEnumerable<LenientNode> Descendants(this LenientNode node) =>
        M1Extensions.Descendants(node, true, true);

    /// Collects all languages used in <paramref name="nodes"/> via their classifier + generalizations, features, types,
    /// and set features. Enumeration-literal <i>instance values</i> are not inspected; use the opt-in overload
    /// to also collect their languages.
    public static IEnumerable<DynamicLanguage> CollectUsedLanguages(List<LenientNode> nodes) =>
        CollectUsedLanguages(nodes, false, null);

    /// Collects all languages used in <paramref name="nodes"/> via their classifier + generalizations, features, types,
    /// and set features. If <paramref name="collectEnumerationLiteralLanguages"/> is set, also collects the languages
    /// of enumeration-literal <i>instance values</i> set on enumeration-typed properties (opt-in; the default
    /// behavior of all existing callers is unchanged, zero added cost when off).
    /// Resolution chain per value, in order: attribute route (<see cref="LionCoreMetaPointer"/> on the enum value,
    /// language taken from the attribute's Language type's static "Instance" field) -> factory registry of the
    /// languages collected by the classifier/feature/type walk (instance field on
    /// <see cref="ReflectiveBaseNodeFactory"/>; scope = one factory = one language, lifetime = the language object
    /// graph; no static state) -> <paramref name="resolveWithDomainKnowledge"/> callback -> throw
    /// <see cref="UnresolvedEnumValueLanguageException"/> (loud failure).
    /// Unset or null property values are skipped silently. Structured-data-type instance fields are out of scope.
    /// The opt-in pass is split into the private helpers <see cref="CollectEnumerationLiteralLanguages"/> (pass-2
    /// loop over set enumeration-typed properties), <see cref="ResolveEnumValueLanguage"/> (per-value resolution
    /// chain), and <see cref="TryResolveEnumLanguageFromRegistry"/> (factory-registry search over the pass-1
    /// languages with a per-call type cache).
    public static IEnumerable<DynamicLanguage> CollectUsedLanguages(List<LenientNode> nodes,
        bool collectEnumerationLiteralLanguages,
        Func<EnumValueLanguageContext, Language?>? resolveWithDomainKnowledge = null)
    {
        HashSet<Language> result = new(new LanguageIdentityComparer());
        HashSet<Classifier> visitedClassifiers = [];
        HashSet<Datatype> visitedDatatypes = [];

        // Pass 1: classifier + set-feature walk into the unfiltered result.
        foreach (var node in nodes.Descendants())
        {
            CollectUsedLanguages(node.GetClassifier(), result, visitedClassifiers, visitedDatatypes);

            // Lenient nodes accept features unknown to their classifier (see LenientNode.SetInternal), the
            // deserializer resolves features by metapointer across all registered languages
            // (DeserializerMetaInfo._features), and MigrationDeserializerHandler.UnknownFeature fabricates missing
            // features into the feature's own language -- so languages reachable only via set features were
            // previously invisible to migration.
            foreach (var feature in node.CollectAllSetFeatures())
                CollectUsedLanguages(feature, result, visitedClassifiers, visitedDatatypes);
        }

        // Pass 2 (opt-in): resolve the languages of enumeration-literal instance values.
        if (collectEnumerationLiteralLanguages)
            CollectEnumerationLiteralLanguages(nodes, result, resolveWithDomainKnowledge);

        return result
            .Where(l => l is not IBuiltInsLanguage and not ILionCoreLanguage)
            .Cast<DynamicLanguage>();
    }

    private static void CollectUsedLanguages(Classifier? classifier, HashSet<Language> result,
        HashSet<Classifier> visitedClassifiers, HashSet<Datatype> visitedDatatypes)
    {
        if (classifier == null || !visitedClassifiers.Add(classifier))
            return;

        result.Add(classifier.GetLanguage());
        foreach (var feature in classifier.Features)
            CollectUsedLanguages(feature, result, visitedClassifiers, visitedDatatypes);

        switch (classifier)
        {
            case Annotation a:
                CollectUsedLanguages(a.Annotates, result, visitedClassifiers, visitedDatatypes);
                CollectUsedLanguages(a.Extends, result, visitedClassifiers, visitedDatatypes);
                foreach (var iface in a.Implements)
                    CollectUsedLanguages(iface, result, visitedClassifiers, visitedDatatypes);
                break;

            case Concept c:
                CollectUsedLanguages(c.Extends, result, visitedClassifiers, visitedDatatypes);
                foreach (var iface in c.Implements)
                    CollectUsedLanguages(iface, result, visitedClassifiers, visitedDatatypes);
                break;

            case Interface i:
                foreach (var iface in i.Extends)
                    CollectUsedLanguages(iface, result, visitedClassifiers, visitedDatatypes);
                break;
        }
    }

    private static void CollectUsedLanguages(Feature? feature, HashSet<Language> result,
        HashSet<Classifier> visitedClassifiers, HashSet<Datatype> visitedDatatypes)
    {
        if (feature == null)
            return;

        result.Add(feature.GetLanguage());

        switch (feature)
        {
            case Property p:
                CollectUsedLanguages(p.Type, result, visitedDatatypes);
                break;
            case Link l:
                // Link types are classifiers, property types are datatypes.
                CollectUsedLanguages(l.Type, result, visitedClassifiers, visitedDatatypes);
                break;
        }
    }

    private static void CollectUsedLanguages(Datatype? datatype, HashSet<Language> result,
        HashSet<Datatype> visitedDatatypes)
    {
        if (datatype == null || !visitedDatatypes.Add(datatype))
            return;

        result.Add(datatype.GetLanguage());

        if (datatype is not StructuredDataType s)
            return;

        foreach (var field in s.Fields)
            CollectUsedLanguages(field.Type, result, visitedDatatypes);
    }

    /// Pass 2 (opt-in) of <c>CollectUsedLanguages</c>: walks all set enumeration-typed properties of the
    /// descendants of <paramref name="nodes"/> and adds the language of each enumeration-literal instance value to
    /// <paramref name="result"/>. Unset or null values are skipped silently; unresolvable values throw
    /// <see cref="UnresolvedEnumValueLanguageException"/>. Registry search scope: the languages collected by
    /// pass 1 (snapshot).
    private static void CollectEnumerationLiteralLanguages(List<LenientNode> nodes, HashSet<Language> result,
        Func<EnumValueLanguageContext, Language?>? resolveWithDomainKnowledge)
    {
        var pass1Languages = result.ToList();
        Dictionary<Type, Language> resolvedEnumTypes = [];

        foreach (var node in nodes.Descendants())
        foreach (var property in node.CollectAllSetFeatures().OfType<Property>())
        {
            if (property.Type is not Enumeration)
                continue;
            if (!node.TryGet(property, out var value) || value == null)
                continue; // unset/null: skip silently

            result.Add(ResolveEnumValueLanguage(node, property, value, pass1Languages, resolvedEnumTypes,
                resolveWithDomainKnowledge));
        }
    }

    /// Resolves the language of a single enumeration-literal instance <paramref name="value"/> set on
    /// <paramref name="property"/> of <paramref name="node"/>. Resolution chain, in order: attribute route
    /// (<see cref="LionCoreMetaPointer"/> on the enum value, language taken from the attribute's Language type's
    /// static "Instance" field) -> factory registry of <paramref name="pass1Languages"/> ->
    /// <paramref name="resolveWithDomainKnowledge"/> callback -> throw
    /// <see cref="UnresolvedEnumValueLanguageException"/> (loud failure).
    private static Language ResolveEnumValueLanguage(LenientNode node, Property property, object value,
        List<Language> pass1Languages, Dictionary<Type, Language> resolvedEnumTypes,
        Func<EnumValueLanguageContext, Language?>? resolveWithDomainKnowledge)
    {
        var enumType = value is Enum e ? e.GetType() : value.GetType();
        MetaPointerKey? literalKey = null;
        Language? valueLanguage = null;

        if (value is Enum enumValue)
        {
            // Route a: generated enums carry a LionCoreMetaPointer attribute whose Language type
            // exposes the language as a static "Instance" field.
            var attr = AttributeExtensions.GetAttributeOfType<LionCoreMetaPointer>(enumValue);
            literalKey = attr?.Key;
            valueLanguage = attr?.Language.GetField("Instance")?.GetValue(null) as Language;

            // Route b: runtime-emitted enums are registered in the minting factory's registry.
            // Value-language == property-type-language by construction in the deserialization pipeline,
            // so the minting language is in scope whenever the feature/type walk collected it; this route
            // confirms in-scope values and makes them resolvable instead of falsely loud.
            if (valueLanguage == null)
                valueLanguage = TryResolveEnumLanguageFromRegistry(enumType, pass1Languages, resolvedEnumTypes);
        }

        if (valueLanguage == null)
        {
            var context = new EnumValueLanguageContext(node.GetId(), property.Key, enumType, literalKey, value);

            // Route c: domain knowledge.
            if (resolveWithDomainKnowledge != null)
                valueLanguage = resolveWithDomainKnowledge(context);

            // Route d: loud failure.
            if (valueLanguage == null)
                throw new UnresolvedEnumValueLanguageException(context);
        }

        return valueLanguage;
    }

    /// Route b: searches the factory registry of each language in <paramref name="pass1Languages"/> for the language
    /// that emitted <paramref name="enumType"/> (instance field on <see cref="ReflectiveBaseNodeFactory"/>; scope =
    /// one factory = one language, lifetime = the language object graph; no static state). Successful resolutions
    /// are cached per runtime type in <paramref name="resolvedEnumTypes"/>. Returns null when no registry knows the
    /// type.
    private static Language? TryResolveEnumLanguageFromRegistry(Type enumType, List<Language> pass1Languages,
        Dictionary<Type, Language> resolvedEnumTypes)
    {
        if (resolvedEnumTypes.TryGetValue(enumType, out var cached))
            return cached;

        foreach (var l in pass1Languages)
        {
            if (l.GetFactory() is ReflectiveBaseNodeFactory r &&
                r.TryGetEmittedEnumLanguage(enumType, out var fromRegistry) &&
                fromRegistry != null)
            {
                resolvedEnumTypes[enumType] = fromRegistry;
                return fromRegistry;
            }
        }

        return null;
    }

    /// Finds the equivalent of <paramref name="key"/> within <paramref name="language"/>.
    /// Matches by key <em>and</em> type: a feature with the same key but a different kind
    /// (e.g. a property where a containment is looked up) must not shadow the searched feature.
    internal static bool TryLookup<T>(string key, Language language, [NotNullWhen(true)] out T? result) where T : IKeyed
    {
        var mapped = M1Extensions
            .Descendants<IKeyed>(language, true)
            .FirstOrDefault(k => k.Key == key && k is T);

        if (mapped is T r)
        {
            result = r;
            return true;
        }

        result = default;
        return false;
    }
}