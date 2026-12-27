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
using Languages.Generated.V2023_1.WithEnum.M2;
using M2;
using M3;

/// <summary>
/// Tests for the opt-in enumeration-literal instance-value language collection of
/// <see cref="MigrationExtensions.CollectUsedLanguages(List{LenientNode})"/> (the overload with
/// <c>collectEnumerationLiteralLanguages</c>).
/// Resolution chain per value: attribute route -> factory registry of the languages collected by the
/// classifier/feature/type walk -> domain-knowledge callback -> loud failure.
/// </summary>
[TestClass]
public class CollectUsedLanguagesEnumValuesTests
{
    private static readonly LionWebVersions _lv = LionWebVersions.v2023_1;

    private static DynamicLanguage Language(string key, string version = "1") =>
        new(key, _lv) { Key = key, Version = version, Name = key };

    private static DynamicConcept Concept(DynamicLanguage language, string key) =>
        new(key, _lv, language) { Key = key, Name = key };

    private static LenientNode Node(string id, Classifier classifier) => new(id, classifier);

    private static List<string> Keys(IEnumerable<DynamicLanguage> languages) =>
        languages.Select(l => l.Key).Order().ToList();

    /// Test enum for the attribute route: the field carries a <see cref="LionCoreMetaPointer"/> attribute
    /// whose Language type exposes the language as a static "Instance" field.
    private enum TestEnum
    {
        [LionCoreMetaPointer(Language = typeof(AttributeRouteLanguageHolder), Key = "lit-key")]
        Literal1
    }

    private static class AttributeRouteLanguageHolder
    {
        public static Language Instance = null!;
    }

    /// Creates the pipeline-like scenario: language A with concept C + property P typed by enumeration E
    /// in language B (with one literal). Returns the node, the property, language B and the literal.
    private static (LenientNode node, DynamicProperty property, DynamicLanguage b, DynamicEnumerationLiteral literal)
        Scenario(string nodeId = "n")
    {
        var a = Language("A");
        var b = Language("B");
        var enumeration = new DynamicEnumeration("E", _lv, b) { Key = "E", Name = "E" };
        var literal = new DynamicEnumerationLiteral("lit", _lv, enumeration) { Key = "lit", Name = "lit" };
        var c = Concept(a, "C");
        var property = new DynamicProperty("P", _lv, c)
        {
            Key = "P", Name = "P", Optional = true, Type = enumeration
        };
        var node = Node(nodeId, c);
        return (node, property, b, literal);
    }

    /// <summary>
    /// Default off: the 1-arg overload does not inspect instance values -- a minted enumeration value
    /// contributes nothing beyond the classifier/feature/type walk.
    /// </summary>
    [TestMethod]
    public void DefaultOff_ValueContributesNothing()
    {
        var (node, property, b, literal) = Scenario();
        b.SetFactory(new MigrationFactory(b));

        var withoutValue = Keys(MigrationExtensions.CollectUsedLanguages([node]));

        var value = b.GetFactory().GetEnumerationLiteral(literal);
        node.Set(property, value);

        var withValue = Keys(MigrationExtensions.CollectUsedLanguages([node]));
        CollectionAssert.AreEqual(new[] { "A", "B" }, withValue);
        CollectionAssert.AreEqual(withoutValue, withValue);
    }

    /// <summary>
    /// Opt-in, pipeline-like: the value minted by the language's own <see cref="MigrationFactory"/> is resolved
    /// via the factory registry of the languages collected by the classifier/feature/type walk --
    /// no false loud failure, result = {A, B}.
    /// </summary>
    [TestMethod]
    public void OptIn_PipelineLike_MintedValue_IsResolvedViaFactoryRegistry()
    {
        var (node, property, b, literal) = Scenario();
        b.SetFactory(new MigrationFactory(b));
        var value = b.GetFactory().GetEnumerationLiteral(literal);
        node.Set(property, value);

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B" }, result);
    }

    /// <summary>
    /// Opt-in, attribute route: a generated-style enum value whose <see cref="LionCoreMetaPointer"/> attribute's
    /// Language type exposes a static "Instance" field contributes that language -- even when not reachable via
    /// the classifier/feature/type walk. Proves the attribute route works without any registry.
    /// </summary>
    [TestMethod]
    public void OptIn_AttributeRoute_AddsNewLanguage()
    {
        var g = Language("G");
        AttributeRouteLanguageHolder.Instance = g;
        var (node, property, _, _) = Scenario();
        node.Set(property, TestEnum.Literal1);

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B", "G" }, result);
    }

    /// <summary>
    /// Opt-in, loud failure: an unresolvable value (a foreign enum hand-set on the enum-typed property)
    /// without a domain callback throws <see cref="UnresolvedEnumValueLanguageException"/> with a
    /// descriptive message and context.
    /// </summary>
    [TestMethod]
    public void OptIn_UnresolvableValue_WithoutCallback_Throws()
    {
        var (node, property, _, _) = Scenario("n1");
        node.Set(property, StringComparison.Ordinal);

        var exception = Assert.ThrowsExactly<UnresolvedEnumValueLanguageException>(() =>
            MigrationExtensions.CollectUsedLanguages([node], true).ToList());
        StringAssert.Contains(exception.Message, "n1");
        StringAssert.Contains(exception.Message, "P");
        Assert.AreEqual("n1", exception.Context.NodeId);
        Assert.AreEqual("P", exception.Context.PropertyKey);
        Assert.AreEqual(typeof(StringComparison), exception.Context.EnumType);
        Assert.IsNull(exception.Context.LiteralKey);
        Assert.AreEqual(StringComparison.Ordinal, exception.Context.Value);
    }

    /// <summary>
    /// Opt-in: the same unresolvable value with a domain callback returning language G collects G, no throw.
    /// </summary>
    [TestMethod]
    public void OptIn_UnresolvableValue_WithCallback_CollectsLanguage()
    {
        var (node, property, _, _) = Scenario("n1");
        node.Set(property, StringComparison.Ordinal);
        var g = Language("G");
        EnumValueLanguageContext? captured = null;

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true, ctx =>
        {
            captured = ctx;
            return g;
        }));

        CollectionAssert.AreEqual(new[] { "A", "B", "G" }, result);
        Assert.IsNotNull(captured);
        Assert.AreEqual("n1", captured.NodeId);
        Assert.AreEqual("P", captured.PropertyKey);
        Assert.AreEqual(typeof(StringComparison), captured.EnumType);
        Assert.IsNull(captured.LiteralKey);
        Assert.AreEqual(StringComparison.Ordinal, captured.Value);
    }

    /// <summary>
    /// Opt-in: a domain callback returning null does not resolve the value -- loud failure.
    /// </summary>
    [TestMethod]
    public void OptIn_UnresolvableValue_CallbackReturningNull_Throws()
    {
        var (node, property, _, _) = Scenario("n1");
        node.Set(property, StringComparison.Ordinal);

        Assert.ThrowsExactly<UnresolvedEnumValueLanguageException>(() =>
            MigrationExtensions.CollectUsedLanguages([node], true, _ => null).ToList());
    }

    /// <summary>
    /// A non-null value that is NOT an <see cref="Enum"/> (a raw string hand-set on an enum-typed property)
    /// is treated as unresolvable: loud without a callback, resolved via callback with one.
    /// The context carries the raw value, LiteralKey is null.
    /// </summary>
    [TestMethod]
    public void OptIn_NonEnumValue_IsLoud()
    {
        var (node, property, _, _) = Scenario("n2");
        node.Set(property, "raw-string");

        var exception = Assert.ThrowsExactly<UnresolvedEnumValueLanguageException>(() =>
            MigrationExtensions.CollectUsedLanguages([node], true).ToList());
        Assert.AreEqual("raw-string", exception.Context.Value);
        Assert.AreEqual(typeof(string), exception.Context.EnumType);
        Assert.IsNull(exception.Context.LiteralKey);

        var g = Language("G");
        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true, _ => g));
        CollectionAssert.AreEqual(new[] { "A", "B", "G" }, result);
    }

    /// <summary>
    /// Unset or null property values are skipped silently: no throw, no extra language.
    /// </summary>
    [TestMethod]
    public void OptIn_NullOrUnsetValue_IsSkipped()
    {
        var (node, property, _, _) = Scenario("n3");

        var unsetResult = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B" }, unsetResult);

        // Explicitly setting null removes the feature on a LenientNode -> still skipped.
        node.Set(property, null);
        var nullResult = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B" }, nullResult);
    }

    /// <summary>
    /// Pass 2 skips set properties whose type is not an enumeration: a node with BOTH a set string-typed
    /// property and a set enum-typed property (resolvable minted value) collects correctly, no throw.
    /// </summary>
    [TestMethod]
    public void OptIn_NonEnumSetProperty_IsSkippedInPass2()
    {
        var a = Language("A");
        var b = Language("B");
        var stringType = new DynamicPrimitiveType("Str", _lv, a) { Key = "Str", Name = "Str" };
        var enumeration = new DynamicEnumeration("E", _lv, b) { Key = "E", Name = "E" };
        var literal = new DynamicEnumerationLiteral("lit", _lv, enumeration) { Key = "lit", Name = "lit" };
        var c = Concept(a, "C");
        var stringProperty = new DynamicProperty("P_str", _lv, c)
        {
            Key = "P_str", Name = "P_str", Optional = true, Type = stringType
        };
        var enumProperty = new DynamicProperty("P_enum", _lv, c)
        {
            Key = "P_enum", Name = "P_enum", Optional = true, Type = enumeration
        };
        b.SetFactory(new MigrationFactory(b));
        var node = Node("n", c);
        node.Set(stringProperty, "hello");
        node.Set(enumProperty, b.GetFactory().GetEnumerationLiteral(literal));

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B" }, result);
    }

    /// <summary>
    /// Two set properties holding values of the SAME runtime-emitted enum type (two literals of one
    /// enumeration minted via one MigrationFactory share the emitted Type): the first value resolves via
    /// the factory registry and populates the resolvedEnumTypes cache, the second value hits the cache
    /// branch. Both resolve, no throw.
    /// </summary>
    [TestMethod]
    public void OptIn_SameEmittedEnumType_SecondValueHitsResolutionCache()
    {
        var a = Language("A");
        var b = Language("B");
        var enumeration = new DynamicEnumeration("E", _lv, b) { Key = "E", Name = "E" };
        var literal1 = new DynamicEnumerationLiteral("lit1", _lv, enumeration) { Key = "lit1", Name = "lit1" };
        var literal2 = new DynamicEnumerationLiteral("lit2", _lv, enumeration) { Key = "lit2", Name = "lit2" };
        var c = Concept(a, "C");
        var property1 = new DynamicProperty("P1", _lv, c)
        {
            Key = "P1", Name = "P1", Optional = true, Type = enumeration
        };
        var property2 = new DynamicProperty("P2", _lv, c)
        {
            Key = "P2", Name = "P2", Optional = true, Type = enumeration
        };
        b.SetFactory(new MigrationFactory(b));
        var factory = b.GetFactory();
        var value1 = factory.GetEnumerationLiteral(literal1);
        var value2 = factory.GetEnumerationLiteral(literal2);
        Assert.AreEqual(value1.GetType(), value2.GetType()); // same runtime-emitted enum Type
        var node = Node("n", c);
        node.Set(property1, value1);
        node.Set(property2, value2);

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B" }, result);
    }

    /// <summary>
    /// Pass 2 walks all descendants including annotations: a root node with an enum value, a child node
    /// (via containment) whose enum value was minted by a different language C's factory, and an annotation
    /// node with an enum value -- all resolve, result contains all languages.
    /// </summary>
    [TestMethod]
    public void OptIn_MultipleNodes_ChildAndAnnotation_AllResolved()
    {
        var a = Language("A");
        var b = Language("B");
        var c = Language("C");
        var enumB = new DynamicEnumeration("EB", _lv, b) { Key = "EB", Name = "EB" };
        var litB = new DynamicEnumerationLiteral("litB", _lv, enumB) { Key = "litB", Name = "litB" };
        var enumC = new DynamicEnumeration("EC", _lv, c) { Key = "EC", Name = "EC" };
        var litC = new DynamicEnumerationLiteral("litC", _lv, enumC) { Key = "litC", Name = "litC" };
        var rootConcept = Concept(a, "Root");
        var childConcept = Concept(a, "Child");
        var annConcept = new DynamicAnnotation("Ann", _lv, a) { Key = "Ann", Name = "Ann" };
        var rootProperty = new DynamicProperty("P_root", _lv, rootConcept)
        {
            Key = "P_root", Name = "P_root", Optional = true, Type = enumB
        };
        var containment = new DynamicContainment("cont", _lv, rootConcept)
        {
            Key = "cont", Name = "cont", Optional = true, Multiple = false, Type = childConcept
        };
        var childProperty = new DynamicProperty("P_child", _lv, childConcept)
        {
            Key = "P_child", Name = "P_child", Optional = true, Type = enumC
        };
        var annProperty = new DynamicProperty("P_ann", _lv, annConcept)
        {
            Key = "P_ann", Name = "P_ann", Optional = true, Type = enumB
        };
        b.SetFactory(new MigrationFactory(b));
        c.SetFactory(new MigrationFactory(c));
        var root = Node("root", rootConcept);
        root.Set(rootProperty, b.GetFactory().GetEnumerationLiteral(litB));
        var child = Node("child", childConcept);
        child.Set(childProperty, c.GetFactory().GetEnumerationLiteral(litC));
        root.Set(containment, child);
        var annotation = Node("ann", annConcept);
        annotation.Set(annProperty, b.GetFactory().GetEnumerationLiteral(litB));
        ((IWritableNode)root).AddAnnotations([annotation]);

        var result = Keys(MigrationExtensions.CollectUsedLanguages([root], true));
        CollectionAssert.AreEqual(new[] { "A", "B", "C" }, result);
    }

    /// <summary>
    /// Opt-in + Gap A combination: a foreign enum-typed property (belonging to language B's classifier,
    /// not the node's classifier) with a value minted by B's MigrationFactory. Pass 1 collects B via the
    /// set-feature walk; pass 2 resolves the value via B's factory registry (in scope) -- result {A, B},
    /// no throw. Without the set-feature walk, B would be out of scope and pass 2 would throw.
    /// </summary>
    [TestMethod]
    public void OptIn_ForeignEnumProperty_MintedValue_ResolvedInScope()
    {
        var a = Language("A");
        var b = Language("B");
        var enumeration = new DynamicEnumeration("E", _lv, b) { Key = "E", Name = "E" };
        var literal = new DynamicEnumerationLiteral("lit", _lv, enumeration) { Key = "lit", Name = "lit" };
        var foreignClassifier = Concept(b, "Foreign");
        var foreignProperty = new DynamicProperty("foreignP", _lv, foreignClassifier)
        {
            Key = "foreignP", Name = "foreignP", Optional = true, Type = enumeration
        };
        b.SetFactory(new MigrationFactory(b));
        var node = Node("n", Concept(a, "C"));
        node.Set(foreignProperty, b.GetFactory().GetEnumerationLiteral(literal));

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true));
        CollectionAssert.AreEqual(new[] { "A", "B" }, result);
    }

    /// <summary>
    /// Out-of-scope emitted enum: the value was minted by language C's MigrationFactory, but C is reachable
    /// via no feature/type (the value is hand-set on a property typed by B's enumeration). Opt-in without a
    /// callback throws; the emitted enum carries its LionCoreMetaPointer attribute, so Context.LiteralKey is
    /// C's literal key even though the attribute's Instance route dead-ends, and Context.EnumType is the
    /// emitted type. With a callback returning C, C is collected.
    /// </summary>
    [TestMethod]
    public void OptIn_OutOfScopeEmittedEnum_ThrowsAndCallbackCollects()
    {
        var a = Language("A");
        var b = Language("B");
        var c = Language("C");
        var enumB = new DynamicEnumeration("EB", _lv, b) { Key = "EB", Name = "EB" };
        new DynamicEnumerationLiteral("litB", _lv, enumB) { Key = "litB", Name = "litB" };
        var enumC = new DynamicEnumeration("EC", _lv, c) { Key = "EC", Name = "EC" };
        var litC = new DynamicEnumerationLiteral("litC", _lv, enumC) { Key = "litC-key", Name = "litC" };
        var concept = Concept(a, "C");
        var property = new DynamicProperty("P", _lv, concept)
        {
            Key = "P", Name = "P", Optional = true, Type = enumB
        };
        c.SetFactory(new MigrationFactory(c));
        var value = c.GetFactory().GetEnumerationLiteral(litC);
        var node = Node("n1", concept);
        node.Set(property, value);

        var exception = Assert.ThrowsExactly<UnresolvedEnumValueLanguageException>(() =>
            MigrationExtensions.CollectUsedLanguages([node], true).ToList());
        Assert.AreEqual("litC-key", exception.Context.LiteralKey);
        Assert.AreEqual(value.GetType(), exception.Context.EnumType);
        Assert.AreEqual("n1", exception.Context.NodeId);
        Assert.AreEqual("P", exception.Context.PropertyKey);

        var result = Keys(MigrationExtensions.CollectUsedLanguages([node], true, _ => c));
        CollectionAssert.AreEqual(new[] { "A", "B", "C" }, result);
    }

    /// Scenario with a property typed by the dynamic clone of the really generated WithEnum language's enumeration,
    /// holding a generated enum value: the clone's identity is collected by the feature/type walk.
    private static (LenientNode node, DynamicLanguage clone) ClonedEnumTypeScenario()
    {
        var clone = new DynamicLanguageCloner(_lv).Clone(WithEnumLanguage.Instance);
        var enumeration = clone.Entities.OfType<Enumeration>().Single();
        var concept = Concept(Language("A"), "C");
        var property = new DynamicProperty("P", _lv, concept)
        {
            Key = "P", Name = "P", Optional = true, Type = enumeration
        };
        var node = Node("n", concept);
        node.Set(property, MyEnum.literal1);
        return (node, clone);
    }

    /// <summary>
    /// Opt-in, generated enum value whose language identity is already collected: the collected dynamic clone
    /// stays, the callback is not asked.
    /// </summary>
    [TestMethod]
    public void OptIn_GeneratedEnum_IdentityAlreadyCollected_KeepsDynamicClone()
    {
        var (node, clone) = ClonedEnumTypeScenario();
        var callbackCount = 0;

        var result = MigrationExtensions.CollectUsedLanguages([node], true, _ =>
        {
            callbackCount++;
            return null;
        }).ToList();

        Assert.HasCount(2, result);
        Assert.Contains(clone, result);
        Assert.AreEqual(0, callbackCount);
    }

    /// <summary>
    /// Opt-in, generated enum value whose language is not collected: a generated language cannot be returned,
    /// so without a callback this is a loud failure naming that language.
    /// </summary>
    [TestMethod]
    public void OptIn_GeneratedEnum_NotCollected_WithoutCallback_Throws()
    {
        var (node, property, _, _) = Scenario("n1");
        node.Set(property, MyEnum.literal1);

        var exception = Assert.ThrowsExactly<UnresolvedEnumValueLanguageException>(() =>
            MigrationExtensions.CollectUsedLanguages([node], true).ToList());

        Assert.Contains($"'{WithEnumLanguage.Instance.Key}'", exception.Message);
        Assert.Contains($"version '{WithEnumLanguage.Instance.Version}'", exception.Message);
        Assert.Contains("dynamic equivalent", exception.Message);
        Assert.AreEqual(typeof(MyEnum), exception.Context.EnumType);
    }

    /// <summary>
    /// Opt-in, generated enum value whose language is not collected: the callback supplies the dynamic clone.
    /// </summary>
    [TestMethod]
    public void OptIn_GeneratedEnum_CallbackReturningDynamicClone_CollectsClone()
    {
        var (node, property, _, _) = Scenario("n1");
        node.Set(property, MyEnum.literal1);
        var clone = new DynamicLanguageCloner(_lv).Clone(WithEnumLanguage.Instance);

        var result = MigrationExtensions.CollectUsedLanguages([node], true, _ => clone).ToList();

        Assert.HasCount(3, result);
        Assert.Contains(clone, result);
    }

    /// <summary>
    /// Opt-in: a callback returning a generated language does not resolve the value -- loud failure.
    /// </summary>
    [TestMethod]
    public void OptIn_GeneratedEnum_CallbackReturningGeneratedLanguage_Throws()
    {
        var (node, property, _, _) = Scenario("n1");
        node.Set(property, MyEnum.literal1);

        var exception = Assert.ThrowsExactly<UnresolvedEnumValueLanguageException>(() =>
            MigrationExtensions.CollectUsedLanguages([node], true, _ => WithEnumLanguage.Instance).ToList());

        Assert.Contains("dynamic equivalent", exception.Message);
    }
}
