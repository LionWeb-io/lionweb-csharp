// Copyright 2024 TRUMPF Laser SE and other contributors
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

namespace LionWeb.Core.Test.Deserialization.CustomHandler;

using Core.Serialization;
using Languages.Generated.V2024_1.SDTLang;
using M1;
using M3;
using Serialization;

/// <summary>
/// Tests for <see cref="IDeserializerHandler.UnknownDatatype"/>
/// </summary>
[TestClass]
public class UnknownDatatypeTests
{
    private readonly LionWebVersions _lionWebVersion = LionWebVersions.Current;

    private class DeserializerHealingHandler(Func<Feature, string?, IWritableNode, object?> heal)
        : DeserializerExceptionHandler
    {
        public override object? UnknownDatatype(string? value, LanguageEntity datatype, Feature property,
            IReadableNode node) =>
            heal(property, value, (IWritableNode)node);
    }


    [TestMethod]
    public void unknown_datatype_does_not_heal()
    {
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages =
            [
                new SerializedLanguageReference { Key = "key-myLang", Version = "1" }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "foo",
                    Classifier = new MetaPointer("key-myLang", "1", "key-Clock"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("key-myLang", "1", "key-wallClockTime"), Value = "17:43"
                        }
                    ],
                }
            ]
        };

        var myLang =
            new DynamicLanguage("id-myLang", _lionWebVersion) { Key = "key-myLang", Name = "myLang", Version = "1" };
        DynamicConcept clock = myLang.Concept("id-Clock", "key-Clock", "Clock");
        DynamicPrimitiveType time = myLang.PrimitiveType("id-Time", "key-Time", "Time");
        DynamicProperty wallClockTime =
            clock.Property("id-wallClockTime", "key-wallClockTime", "wallClockTime").OfType(time);

        myLang.NodeFactory = new SerializationLenientTests.LenientFactory(myLang);

        var deserializerHealingHandler =
            new DeserializerHealingHandler((feature, s, arg3) => null);

        IDeserializer deserializer = new DeserializerBuilder()
            .WithHandler(deserializerHealingHandler)
            .WithLanguage(myLang)
            .Build();

        List<IReadableNode> deserializedNodes = deserializer.Deserialize(serializationChunk);
        Assert.AreEqual(1, deserializedNodes.Count);
        Assert.AreEqual(0, deserializedNodes[0].CollectAllSetFeatures().OfType<Property>().Count());
    }

    [TestMethod]
    public void unknown_datatype_heals()
    {
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages =
            [
                new SerializedLanguageReference { Key = "key-myLang", Version = "1" }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "foo",
                    Classifier = new MetaPointer("key-myLang", "1", "key-Clock"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("key-myLang", "1", "key-wallClockTime"), Value = "17:43"
                        }
                    ],
                }
            ]
        };

        var myLang =
            new DynamicLanguage("id-myLang", _lionWebVersion) { Key = "key-myLang", Name = "myLang", Version = "1" };
        DynamicConcept clock = myLang.Concept("id-Clock", "key-Clock", "Clock");
        DynamicPrimitiveType time = myLang.PrimitiveType("id-Time", "key-Time", "Time");
        DynamicProperty wallClockTime =
            clock.Property("id-wallClockTime", "key-wallClockTime", "wallClockTime").OfType(time);

        myLang.NodeFactory = new SerializationLenientTests.LenientFactory(myLang);

        var deserializerHealingHandler =
            new DeserializerHealingHandler((feature, s, arg3) => DateTime.Parse(s));

        IDeserializer deserializer = new DeserializerBuilder()
            .WithHandler(deserializerHealingHandler)
            .WithLanguage(myLang)
            .Build();

        List<IReadableNode> deserializedNodes = deserializer.Deserialize(serializationChunk);
        Assert.AreEqual(1, deserializedNodes.Count);
        Assert.AreEqual(1, deserializedNodes[0].CollectAllSetFeatures().OfType<Property>().Count());
        Assert.IsInstanceOfType<DateTime>(deserializedNodes[0].Get(wallClockTime));
    }

    #region Sdt

    [TestMethod]
    [DataRow("null")]
    [DataRow("[1]")]
    [DataRow("5")]
    [DataRow("\"s\"")]
    [DataRow("true")]
    public void sdt_which_is_not_an_object_does_not_heal(string input)
    {
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsNull(concept.Decimal);
    }

    /// Text that is not readable JSON, by description.
    private static readonly Dictionary<string, string> InvalidJsonInputs = new()
    {
        { "empty", "" },
        { "blank", "  " },
        { "unclosed object", "{" },
        { "trailing text", "{}x" },
        { "two objects", "{} {}" },
        { "single quotes", "{'a':'b'}" },
        { "NaN", "NaN" },
        { "block comment", "{/*c*/}" },
        { "line comment", "//c\n{}" },
        { "trailing comma", """{"key-SDTaName":"x",}""" },
        { "raw control character in string", "{\"key-SDTaName\":\"\n\"}" },
        { "byte order mark", "\ufeff{}" }
    };

    public static IEnumerable<object[]> InvalidJsonCases => InvalidJsonInputs.Keys.Select(k => new object[] { k });

    [TestMethod]
    [DynamicData(nameof(InvalidJsonCases))]
    public void sdt_with_invalid_json_does_not_heal(string description)
    {
        var input = InvalidJsonInputs[description];
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    [TestMethod]
    public void sdt_field_with_wrong_json_kind_does_not_heal()
    {
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal,
            """{"key-SDTInt":5,"key-SDTFrac":"1"}""", handler);

        CollectionAssert.AreEqual(new[] { "5" }, reported);
        Assert.AreEqual(new Decimal { Frac = 1 }, concept.Decimal);
    }

    [TestMethod]
    public void sdt_with_duplicate_key_does_not_heal()
    {
        var input = """{"key-SDTaName":"x","key-SDTaName":"y"}""";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    [TestMethod]
    public void sdt_with_duplicate_key_in_nested_value_does_not_heal()
    {
        var input = """{"key-SDTa2b":{"key-SDTbName":"x","key-SDTbName":"y"}}""";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    /// Broken UTF-16: \ud83d is only the first half of the emoji 😀
    [TestMethod]
    public void sdt_with_broken_utf16_does_not_heal()
    {
        var input = "{\"key-SDTaName\":\"\ud83d\"}";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    [TestMethod]
    public void sdt_with_escaped_broken_utf16_does_not_heal()
    {
        var input = """{"key-SDTaName":"\uD83D"}""";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    [TestMethod]
    public void sdt_with_escaped_broken_utf16_in_key_does_not_heal()
    {
        var input = """{"\uD83D":"x"}""";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    [TestMethod]
    public void sdt_with_escaped_broken_utf16_in_array_does_not_heal()
    {
        var input = """{"key-SDTaName":["\uD83D"]}""";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    /// The wrong JSON kind of the first field alone would be reported to the handler.
    [TestMethod]
    public void sdt_with_malformed_content_after_field_needing_handler_is_reported_once()
    {
        var input = """{"key-SDTInt":5,"key-SDTFrac":"\uD83D"}""";
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal, input, handler);

        CollectionAssert.AreEqual(new[] { input }, reported);
        Assert.IsNull(concept.Decimal);
    }

    /// A handler exception of a type the deserializer catches itself must not cause a second call.
    [TestMethod]
    [DataRow("null")]
    [DataRow("[1]")]
    [DataRow("5")]
    [DataRow("\"s\"")]
    [DataRow("true")]
    public void throwing_handler_is_called_once_for_sdt(string input)
    {
        List<string?> reported = [];
        var handler = new DeserializerHealingHandler((feature, s, node) =>
        {
            reported.Add(s);
            throw new NotSupportedException();
        });

        Assert.ThrowsExactly<NotSupportedException>(() =>
            DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal, input, handler));

        CollectionAssert.AreEqual(new[] { input }, reported);
    }

    /// Reads one node whose SDT <paramref name="property"/> has the serialized <paramref name="value"/>.
    private SDTConcept DeserializeSdt(Property property, string value, IDeserializerHandler handler)
    {
        var language = SDTLangLanguage.Instance;
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages = [new SerializedLanguageReference { Key = language.Key, Version = language.Version }],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "foo",
                    Classifier = language.SDTConcept.ToMetaPointer(),
                    Properties = [new SerializedProperty { Property = property.ToMetaPointer(), Value = value }]
                }
            ]
        };

        IDeserializer deserializer = new DeserializerBuilder()
            .WithHandler(handler)
            .WithLanguage(language)
            .Build();

        return (SDTConcept)deserializer.Deserialize(serializationChunk).Single();
    }

    #endregion
}