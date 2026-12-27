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
    /// and set features. Enumeration-literal <i>instance values</i> are not inspected;
    /// use <see cref="CollectUsedLanguages(System.Collections.Generic.List{LionWeb.Core.LenientNode},bool,System.Func{LionWeb.Core.Migration.EnumValueLanguageContext,LionWeb.Core.M3.Language})"/>
    /// to also collect their languages.
    public static IEnumerable<DynamicLanguage> CollectUsedLanguages(List<LenientNode> nodes) =>
        CollectUsedLanguages(nodes, false, null);

    /// Collects all languages used in <paramref name="nodes"/> via their classifier + generalizations, features, types,
    /// and set features. If <paramref name="collectEnumerationLiteralLanguages"/> is set, also collects the languages
    /// of enumeration-literal <i>instance values</i> set on enumeration-typed properties.
    /// Resolution chain per value:
    /// <list type="number">
    /// <item><see cref="LionCoreMetaPointer"/> on the enum value</item>
    /// <item><see cref="ReflectiveBaseNodeFactory"/> registry</item>
    /// <item><paramref name="resolveWithDomainKnowledge"/> callback</item>
    /// <item>throw <see cref="UnresolvedEnumValueLanguageException"/></item>
    /// </list>
    /// A language found by any of these steps resolves the value only if it is a <see cref="DynamicLanguage"/>,
    /// a built-ins or LionCore language (not part of the result), or has the same identity (key and version)
    /// as an already collected language. Otherwise, e.g. for a generated language, the chain goes on;
    /// the callback has to supply the dynamic equivalent.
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

            // For lenient nodes with features unknown to their classifier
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

            result.Add(ResolveEnumValueLanguage(node, property, value, result, pass1Languages, resolvedEnumTypes,
                resolveWithDomainKnowledge));
        }
    }

    private static Language ResolveEnumValueLanguage(LenientNode node, Property property, object value,
        HashSet<Language> collected, List<Language> pass1Languages, Dictionary<Type, Language> resolvedEnumTypes,
        Func<EnumValueLanguageContext, Language?>? resolveWithDomainKnowledge)
    {
        var enumType = value is Enum e ? e.GetType() : value.GetType();
        MetaPointerKey? literalKey = null;
        Language? valueLanguage = null;
        Language? generatedLanguage = null;

        if (value is Enum enumValue)
        {
            // Route a: generated enums carry a LionCoreMetaPointer attribute whose Language type
            // exposes the language as a static "Instance" field.
            var attr = AttributeExtensions.GetAttributeOfType<LionCoreMetaPointer>(enumValue);
            literalKey = attr?.Key;
            valueLanguage = attr?.Language.GetField("Instance")?.GetValue(null) as Language;

            if (valueLanguage != null && !IsResolved(valueLanguage, collected))
            {
                generatedLanguage = valueLanguage;
                valueLanguage = null;
            }

            // Route b: runtime-emitted enums are registered in the minting factory's registry.
            // Value-language == property-type-language by construction in the deserialization pipeline,
            // so the minting language is in scope whenever the feature/type walk collected it; this route
            // confirms in-scope values and makes them resolvable instead of falsely loud.
            if (valueLanguage == null)
                valueLanguage = TryResolveEnumLanguageFromRegistry(enumType, pass1Languages, resolvedEnumTypes);
        }

        if (valueLanguage == null || !IsResolved(valueLanguage, collected))
        {
            var context = new EnumValueLanguageContext(node.GetId(), property.Key, enumType, literalKey, value);

            // Route c: domain knowledge.
            if (resolveWithDomainKnowledge != null)
                valueLanguage = resolveWithDomainKnowledge(context);

            // Route d: loud failure.
            if (valueLanguage == null || !IsResolved(valueLanguage, collected))
                throw new UnresolvedEnumValueLanguageException(context, valueLanguage ?? generatedLanguage);
        }

        return valueLanguage;
    }

    /// Whether <paramref name="language"/> can be added to <paramref name="collected"/> without breaking the
    /// <see cref="DynamicLanguage"/> result: built-ins and LionCore are filtered out, and a language whose identity is
    /// already collected leaves the collected one in place.
    private static bool IsResolved(Language language, HashSet<Language> collected) =>
        language is DynamicLanguage or IBuiltInsLanguage or ILionCoreLanguage || collected.Contains(language);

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