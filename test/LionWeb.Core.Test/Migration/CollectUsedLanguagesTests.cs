// Copyright 2026 TRUMPF Laser SE and other contributors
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

namespace LionWeb.Core.Test.Migration;

using Core.Migration;
using M2;
using M3;
using System.Text;

/// <summary>
/// Scenario tests for <see cref="MigrationExtensions.CollectUsedLanguages(List{LenientNode})"/> and the
/// <see cref="ModelMigrator"/> round loop built on it.
/// Order-independent collection, identity-based deduplication and datatype cycle safety are enforced here.
/// Tests whose doc comment starts with "Current:" document behavior that is still open for discussion.
/// </summary>
[TestClass]
public class CollectUsedLanguagesTests
{
    private static readonly LionWebVersions _lv = LionWebVersions.v2023_1;

    private static DynamicLanguage Language(string key, string version = "1") =>
        new(key, _lv) { Key = key, Version = version, Name = key };

    private static DynamicConcept Concept(DynamicLanguage language, string key) =>
        new(key, _lv, language) { Key = key, Name = key };

    private static LenientNode Node(string id, Classifier classifier) => new(id, classifier);

    private static List<string> Keys(IEnumerable<DynamicLanguage> languages) =>
        languages.Select(l => l.Key).Order().ToList();

    [TestMethod]
    public void SingleLanguage_IsCollected()
    {
        var language = Language("L");
        var node = Node("n", Concept(language, "C"));
        CollectionAssert.AreEqual(new[] { "L" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    [TestMethod]
    public void MultipleLanguages_AreCollected()
    {
        var nodes = new List<LenientNode>
        {
            Node("n1", Concept(Language("L1"), "C1")),
            Node("n2", Concept(Language("L2"), "C2"))
        };
        CollectionAssert.AreEqual(new[] { "L1", "L2" }, Keys(MigrationExtensions.CollectUsedLanguages(nodes)));
    }

    [TestMethod]
    public void EmptyNodeList_ReturnsEmpty()
    {
        Assert.AreEqual(0, MigrationExtensions.CollectUsedLanguages(new List<LenientNode>()).Count());
    }

    [TestMethod]
    public void FeatureTypeInOtherLanguage_RichClassifierFirst_IsCollected()
    {
        var l = Language("L");
        var m = Language("M");
        var datatype = new DynamicPrimitiveType("D", _lv, m) { Key = "D", Name = "D" };
        var rich = Concept(l, "Rich");
        new DynamicProperty("P", _lv, rich) { Key = "P", Name = "P", Optional = true, Type = datatype };
        var poor = Concept(l, "Poor");
        var nodes = new List<LenientNode> { Node("n1", rich), Node("n2", poor) };
        CollectionAssert.AreEqual(new[] { "L", "M" }, Keys(MigrationExtensions.CollectUsedLanguages(nodes)));
    }

    /// <summary>
    /// The classifier recursion guards per classifier (not per language), so collection does not depend on
    /// node order: M is collected regardless of which classifier of L is seen first.
    /// </summary>
    [TestMethod]
    public void FeatureTypeInOtherLanguage_PoorClassifierFirst_IsCollected()
    {
        var l = Language("L");
        var m = Language("M");
        var datatype = new DynamicPrimitiveType("D", _lv, m) { Key = "D", Name = "D" };
        var rich = Concept(l, "Rich");
        new DynamicProperty("P", _lv, rich) { Key = "P", Name = "P", Optional = true, Type = datatype };
        var poor = Concept(l, "Poor");
        var nodes = new List<LenientNode> { Node("n1", poor), Node("n2", rich) };
        CollectionAssert.AreEqual(new[] { "L", "M" }, Keys(MigrationExtensions.CollectUsedLanguages(nodes)));
    }

    /// <summary>
    /// The Extends edge is followed for every visited classifier, even if its language was already collected
    /// via another classifier, so X is collected regardless of node order.
    /// </summary>
    [TestMethod]
    public void ExtendsInOtherLanguage_AlreadyCollectedLanguage_IsCollected()
    {
        var l = Language("L");
        var x = Language("X");
        var derived = Concept(l, "Derived");
        derived.Extends = Concept(x, "Base");
        var plain = Concept(l, "Plain");
        var nodes = new List<LenientNode> { Node("n1", plain), Node("n2", derived) };
        CollectionAssert.AreEqual(new[] { "L", "X" }, Keys(MigrationExtensions.CollectUsedLanguages(nodes)));
    }

    /// <summary>
    /// Link types are classifiers (unlike property types, which are datatypes), so the target classifier's
    /// language is collected via the classifier recursion — also when another classifier of the same language
    /// was visited first.
    /// </summary>
    [TestMethod]
    public void LinkTypeInOtherLanguage_PoorClassifierFirst_IsCollected()
    {
        var l = Language("L");
        var m = Language("M");
        var target = Concept(m, "Target");
        var poor = Concept(l, "Poor");
        var c = Concept(l, "C");
        new DynamicReference("R", _lv, c)
        {
            Key = "R", Name = "R", Optional = true, Multiple = false, Type = target
        };
        var nodes = new List<LenientNode> { Node("n1", poor), Node("n2", c) };
        CollectionAssert.AreEqual(new[] { "L", "M" }, Keys(MigrationExtensions.CollectUsedLanguages(nodes)));
    }

    [TestMethod]
    public void BuiltInsLanguage_IsExcluded()
    {
        var l = Language("L");
        var c = Concept(l, "C");
        new DynamicProperty("P", _lv, c)
        {
            Key = "P", Name = "P", Optional = true, Type = _lv.BuiltIns.String
        };
        var node = Node("n", c);
        CollectionAssert.AreEqual(new[] { "L" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    [TestMethod]
    public void AnnotationLanguage_IsCollected()
    {
        var l = Language("L");
        var a = Language("A");
        var annotationClassifier = new DynamicAnnotation("Ann", _lv, a) { Key = "Ann", Name = "Ann" };
        var node = Node("n", Concept(l, "C"));
        var annotation = Node("ann", annotationClassifier);
        ((IWritableNode)node).AddAnnotations([annotation]);
        // Descendants includes annotations, so the annotation's classifier language is collected.
        // The annotation's default Annotates (built-ins Node) is excluded as built-ins language.
        CollectionAssert.AreEqual(new[] { "A", "L" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// The enumeration's language is collected via the property type.
    /// Note: the doc comment of CollectUsedLanguages also promises collecting languages of enumeration literal
    /// <i>instance values</i>; that is not implemented (doc/code drift, see report).
    /// </summary>
    [TestMethod]
    public void EnumerationTypeLanguage_IsCollected()
    {
        var l = Language("L");
        var e = Language("E");
        var enumeration = new DynamicEnumeration("Enum", _lv, e) { Key = "Enum", Name = "Enum" };
        var c = Concept(l, "C");
        new DynamicProperty("P", _lv, c) { Key = "P", Name = "P", Optional = true, Type = enumeration };
        var node = Node("n", c);
        CollectionAssert.AreEqual(new[] { "E", "L" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// Two language objects with the same identity (key + version) are deduped: the result HashSet compares
    /// languages by identity (LanguageIdentityComparer), consistent with the Serializer's _usedLanguages.
    /// </summary>
    [TestMethod]
    public void SameIdentityDuplicates_AreDedupedByIdentity()
    {
        var nodes = new List<LenientNode>
        {
            Node("n1", Concept(Language("Dup"), "C1")),
            Node("n2", Concept(Language("Dup"), "C2"))
        };
        var collected = MigrationExtensions.CollectUsedLanguages(nodes).ToList();
        Assert.AreEqual(1, collected.Count);
        Assert.AreEqual("Dup", collected[0].Key);
    }

    /// <summary>
    /// A cyclic structured datatype (a field typed by the SDT itself) terminates: the datatype recursion
    /// guards per visited datatype instead of recursing until stack overflow.
    /// </summary>
    [TestMethod]
    public void CyclicStructuredDataType_Terminates()
    {
        var l = Language("L");
        var sdt = new DynamicStructuredDataType("S", _lv, l) { Key = "S", Name = "S" };
        new DynamicField("F", _lv, sdt) { Key = "F", Name = "F", Type = sdt };
        var c = Concept(l, "C");
        new DynamicProperty("P", _lv, c) { Key = "P", Name = "P", Optional = true, Type = sdt };
        var node = Node("n", c);
        CollectionAssert.AreEqual(new[] { "L" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// A set feature unknown to the node's classifier still contributes its own language:
    /// lenient nodes accept features unknown to their classifier, so languages reachable only via
    /// set features must be collected (previously missed).
    /// </summary>
    [TestMethod]
    public void SetFeatureUnknownToClassifier_ForeignProperty_IsCollected()
    {
        var a = Language("A");
        var b = Language("B");
        var node = Node("n", Concept(a, "C"));
        var foreignClassifier = Concept(b, "Foreign");
        var foreignProperty = new DynamicProperty("foreignP", _lv, foreignClassifier)
        {
            Key = "foreignP", Name = "foreignP", Optional = true, Type = _lv.BuiltIns.String
        };
        node.Set(foreignProperty, "x");
        CollectionAssert.AreEqual(new[] { "A", "B" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// A set feature unknown to the node's classifier contributes both the feature's language and
    /// the language of the feature's type (here: an enumeration with a literal).
    /// </summary>
    [TestMethod]
    public void SetFeatureUnknownToClassifier_ForeignEnumTypedProperty_IsCollected()
    {
        var a = Language("A");
        var b = Language("B");
        var node = Node("n", Concept(a, "C"));
        var enumeration = new DynamicEnumeration("Enum", _lv, b) { Key = "Enum", Name = "Enum" };
        new DynamicEnumerationLiteral("lit", _lv, enumeration) { Key = "lit", Name = "lit" };
        var foreignClassifier = Concept(b, "Foreign");
        var foreignProperty = new DynamicProperty("foreignP", _lv, foreignClassifier)
        {
            Key = "foreignP", Name = "foreignP", Optional = true, Type = enumeration
        };
        node.Set(foreignProperty, "x");
        CollectionAssert.AreEqual(new[] { "A", "B" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// A set reference unknown to the node's classifier contributes the language of its type classifier.
    /// The reference itself belongs to another classifier of the node's own language, so B is collected
    /// only via the type walk of the set feature.
    /// </summary>
    [TestMethod]
    public void SetFeatureUnknownToClassifier_ForeignReference_IsCollected()
    {
        var a = Language("A");
        var b = Language("B");
        var node = Node("n", Concept(a, "C"));
        var otherClassifier = Concept(a, "Other");
        var target = Concept(b, "Target");
        var foreignReference = new DynamicReference("foreignR", _lv, otherClassifier)
        {
            Key = "foreignR", Name = "foreignR", Optional = true, Multiple = false, Type = target
        };
        node.Set(foreignReference, Node("target", target));
        CollectionAssert.AreEqual(new[] { "A", "B" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// A set feature that IS part of the classifier's features does not change the result:
    /// collection is idempotent, no duplicates are introduced.
    /// </summary>
    [TestMethod]
    public void SetFeatureKnownToClassifier_ResultUnchanged()
    {
        var a = Language("A");
        var c = Concept(a, "C");
        var property = new DynamicProperty("P", _lv, c)
        {
            Key = "P", Name = "P", Optional = true, Type = _lv.BuiltIns.String
        };
        var node = Node("n", c);
        var withoutSet = Keys(MigrationExtensions.CollectUsedLanguages([node]));
        node.Set(property, "x");
        var withSet = Keys(MigrationExtensions.CollectUsedLanguages([node]));
        CollectionAssert.AreEqual(new[] { "A" }, withSet);
        CollectionAssert.AreEqual(withoutSet, withSet);
    }

    /// <summary>
    /// After an in-place retag collides with a known language identity, the round loop still completes:
    /// CollectUsedLanguages dedupes by LanguageIdentity, so no raw ArgumentException from ToDictionary.
    /// </summary>
    [TestMethod]
    public async Task ModelMigrator_RetagCollision_DoesNotCrash()
    {
        var known = Language("test-lang", "2");
        Concept(known, "A");
        Concept(known, "B");
        const string json = """
        {
          "serializationFormatVersion": "2023.1",
          "languages": [
            { "key": "test-lang", "version": "2" },
            { "key": "test-lang", "version": "1" }
          ],
          "nodes": [
            { "id": "n1", "classifier": { "language": "test-lang", "version": "2", "key": "A" },
              "properties": [], "containments": [], "references": [], "annotations": [], "parent": null },
            { "id": "n2", "classifier": { "language": "test-lang", "version": "2", "key": "B" },
              "properties": [], "containments": [], "references": [], "annotations": [], "parent": null },
            { "id": "n3", "classifier": { "language": "test-lang", "version": "1", "key": "B" },
              "properties": [], "containments": [], "references": [], "annotations": [], "parent": null }
          ]
        }
        """;
        var migrator = new ModelMigrator(_lv, [known]);
        migrator.RegisterMigration(new RetagMigration());
        Assert.IsTrue(await migrator.MigrateAsync(new MemoryStream(Encoding.UTF8.GetBytes(json)), Stream.Null));
    }

    /// <summary>
    /// After a retag round, current-round and initialized languages can carry the same identity
    /// (fabricated object and known clone); KnownLanguages dedupes by LanguageIdentity,
    /// preferring the current-round object.
    /// </summary>
    [TestMethod]
    public async Task ModelMigrator_KnownLanguages_DedupesIdentitiesAfterRetag()
    {
        var known = Language("test-lang", "2");
        Concept(known, "A");
        const string json = """
        {
          "serializationFormatVersion": "2023.1",
          "languages": [ { "key": "test-lang", "version": "1" } ],
          "nodes": [
            { "id": "n1", "classifier": { "language": "test-lang", "version": "1", "key": "A" },
              "properties": [], "containments": [], "references": [], "annotations": [], "parent": null }
          ]
        }
        """;
        var migrator = new ModelMigrator(_lv, [known]);
        migrator.RegisterMigration(new RetagMigration());
        Assert.IsTrue(await migrator.MigrateAsync(new MemoryStream(Encoding.UTF8.GetBytes(json)), Stream.Null));
        var knownLanguages = migrator.KnownLanguages.ToList();
        Assert.AreEqual(1, knownLanguages.Count);
        Assert.AreEqual(new LanguageIdentity("test-lang", "2"), LanguageIdentity.FromLanguage(knownLanguages[0]));
    }

    /// Retags fabricated test-lang@1 language objects to version 2 in place, like a language version migration.
    private class RetagMigration : IMigration
    {
        public int Priority => 0;

        public void Initialize(ILanguageRegistry languageRegistry)
        {
        }

        public bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            languageIdentities.Contains(new LanguageIdentity("test-lang", "1"));

        public MigrationResult Migrate(List<LenientNode> inputRootNodes)
        {
            var retagged = new HashSet<Language>();
            foreach (var node in inputRootNodes.SelectMany(r => r.Descendants()))
            {
                if (node.GetClassifier().GetLanguage() is DynamicLanguage language
                    && language.Key == "test-lang" && language.Version == "1" && retagged.Add(language))
                {
                    language.Version = "2";
                }
            }

            return new MigrationResult(true, inputRootNodes);
        }
    }

    /// <summary>
    /// A set containment unknown to the node's classifier contributes the language of its type classifier.
    /// The containment belongs to another classifier of the node's own language, and the attached child's
    /// classifier is also in that language (lenient nodes accept containment values that don't fit the
    /// containment's type), so B is collected only via the type walk of the set feature -- the child
    /// itself would otherwise leak its classifier language via the descendants walk.
    /// </summary>
    [TestMethod]
    public void SetFeatureUnknownToClassifier_ForeignContainment_IsCollected()
    {
        var a = Language("A");
        var b = Language("B");
        var node = Node("n", Concept(a, "C"));
        var otherClassifier = Concept(a, "Other");
        var targetType = Concept(b, "Target");
        var foreignContainment = new DynamicContainment("foreignC", _lv, otherClassifier)
        {
            Key = "foreignC", Name = "foreignC", Optional = true, Multiple = false, Type = targetType
        };
        node.Set(foreignContainment, Node("child", Concept(a, "ChildInA")));
        CollectionAssert.AreEqual(new[] { "A", "B" }, Keys(MigrationExtensions.CollectUsedLanguages([node])));
    }

    /// <summary>
    /// Set features on descendant nodes (not only the root) are walked: a foreign feature set on a
    /// child node contributes its language.
    /// </summary>
    [TestMethod]
    public void SetFeatureOnChildNode_IsCollected()
    {
        var a = Language("A");
        var b = Language("B");
        var rootConcept = Concept(a, "Root");
        var childConcept = Concept(a, "Child");
        var containment = new DynamicContainment("cont", _lv, rootConcept)
        {
            Key = "cont", Name = "cont", Optional = true, Multiple = false, Type = childConcept
        };
        var root = Node("root", rootConcept);
        var child = Node("child", childConcept);
        root.Set(containment, child);
        var foreignClassifier = Concept(b, "Foreign");
        var foreignProperty = new DynamicProperty("foreignP", _lv, foreignClassifier)
        {
            Key = "foreignP", Name = "foreignP", Optional = true, Type = _lv.BuiltIns.String
        };
        child.Set(foreignProperty, "x");
        CollectionAssert.AreEqual(new[] { "A", "B" }, Keys(MigrationExtensions.CollectUsedLanguages([root])));
    }
}
