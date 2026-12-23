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
    /// and instance values (for <see cref="EnumerationLiteral"/>).  
    public static IEnumerable<DynamicLanguage> CollectUsedLanguages(List<LenientNode> nodes)
    {
        HashSet<Language> result = new(new LanguageIdentityComparer());
        HashSet<Classifier> visitedClassifiers = [];
        HashSet<Datatype> visitedDatatypes = [];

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