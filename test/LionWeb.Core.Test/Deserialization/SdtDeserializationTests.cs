// Copyright 2026 TRUMPF Laser SE and other contributors
// 
// Licensed under the Apache License, Version 2.0 (the "License");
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
// SPDX-FileCopyrightText: 2026 TRUMPF Laser SE and other contributors
// SPDX-License-Identifier: Apache-2.0

namespace LionWeb.Core.Test.Deserialization;

using Core.Serialization;
using Languages.Generated.V2024_1.SDTLang;
using M1;
using M2;
using M3;
using Decimal = Languages.Generated.V2024_1.SDTLang.Decimal;
using V2026_1 = Languages.Generated.V2026_1.SDTLang;

/// <summary>
/// Tests for reading the value of a property with an SDT.
/// </summary>
[TestClass]
public class SdtDeserializationTests
{
    private readonly LionWebVersions _lionWebVersion = LionWebVersions.Current;

    private class UnknownDatatypeRecorder : DeserializerExceptionHandler
    {
        public List<string?> Values { get; } = [];

        public override object? UnknownDatatype(string? value, LanguageEntity datatype, Feature property,
            IReadableNode node)
        {
            Values.Add(value);
            return null;
        }
    }

    #region ValidValues

    [TestMethod]
    public void string_and_nested_fields_are_read()
    {
        var concept = ReadA("""
            {
              "key-SDTaName": "x",
              "key-SDTa2b": { "key-SDTbName": "hi" }
            }
            """);

        Assert.AreEqual(new A { Name = "x", A2b = new B { Name = "hi" } }, concept);
    }

    [TestMethod]
    public void surrounding_whitespace_is_ignored()
    {
        var concept = Deserialize(SDTLangLanguage.Instance.SDTConcept_decimal, " \r\n\t{} \r\n",
            new DeserializerExceptionHandler());

        Assert.AreEqual(new Decimal(), concept.Decimal);
    }

    [TestMethod]
    public void null_fields_stay_unset()
    {
        var concept = ReadA("""{"key-SDTa2b":null,"key-SDTa2c":null,"key-SDTaName":"x"}""");

        Assert.AreEqual(new A { Name = "x" }, concept);
    }

    /// Escape sequences, an escaped key, and characters outside ASCII.
    [TestMethod]
    public void strings_are_decoded()
    {
        var concept = ReadA("""
            {
              "key-SDTa\u004eame": "\"\\\/\b\f\n\r\t\u0000\u0041\u00e4\uD83D\uDE00",
              "key-SDTa2b": { "key-SDTbName": "ä漢😀" }
            }
            """);

        Assert.AreEqual(
            new A
            {
                Name = "\"\\/\b\f\n\r\t\0A\u00e4\U0001F600",
                A2b = new B { Name = "\u00e4\u6f22\U0001F600" }
            },
            concept);
    }

    #endregion

    #region DefaultHandler

    [TestMethod]
    [DataRow("null")]
    [DataRow("[1]")]
    [DataRow("{")]
    [DataRow("""{"other":"1"}""")]
    [DataRow("""{"key-SDTInt":"abc"}""")]
    public void default_handler_throws(string input) =>
        Assert.ThrowsExactly<DeserializerException>(() =>
            Deserialize(SDTLangLanguage.Instance.SDTConcept_decimal, input, new DeserializerExceptionHandler()));

    #endregion

    #region LionWeb2026_1

    [TestMethod]
    public void nested_value_is_read_with_2026_1()
    {
        var concept = Deserialize2026_1(V2026_1.SDTLangLanguage.Instance.SDTConcept_amount, """
                                                                                            {
                                                                                              "key-SDTCurr": "key-SDTEur",
                                                                                              "key-SDTDigital": "true",
                                                                                              "key-SDTValue": { "key-SDTInt": "5", "key-SDTFrac": "-7" }
                                                                                            }
                                                                                            """, new DeserializerExceptionHandler());

        Assert.AreEqual(
            new V2026_1.Amount
            {
                Value = new V2026_1.Decimal { Int = 5, Frac = -7 },
                Digital = true,
                Currency = V2026_1.Currency.EUR
            },
            concept.Amount);
    }

    [TestMethod]
    [DataRow("{")]
    [DataRow("[1]")]
    [DataRow("null")]
    [DataRow("""{"key-SDTaName":"x","key-SDTaName":"y"}""")]
    public void unreadable_value_is_unknown_datatype_with_2026_1(string input)
    {
        var handler = new UnknownDatatypeRecorder();

        var concept = Deserialize2026_1(V2026_1.SDTLangLanguage.Instance.SDTConcept_A, input, handler);

        CollectionAssert.AreEqual(new[] { input }, handler.Values);
        Assert.IsFalse(concept.TryGetA(out _));
    }

    #endregion

    private A ReadA(string value) =>
        Deserialize(SDTLangLanguage.Instance.SDTConcept_A, value, new DeserializerExceptionHandler()).A;

    private SDTConcept Deserialize(Property property, string value, IDeserializerHandler handler) =>
        (SDTConcept)Deserialize(_lionWebVersion, SDTLangLanguage.Instance, property, value, handler);

    private static V2026_1.SDTConcept Deserialize2026_1(Property property, string value,
        IDeserializerHandler handler) =>
        (V2026_1.SDTConcept)Deserialize(LionWebVersions.v2026_1, V2026_1.SDTLangLanguage.Instance, property, value,
            handler);

    /// Reads one node whose SDT <paramref name="property"/> has the serialized <paramref name="value"/>.
    private static IReadableNode Deserialize(LionWebVersions lionWebVersion, Language language, Property property,
        string value, IDeserializerHandler handler)
    {
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = lionWebVersion.VersionString,
            Languages = [new SerializedLanguageReference { Key = language.Key, Version = language.Version }],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "foo",
                    Classifier = property.GetFeatureClassifier().ToMetaPointer(),
                    Properties = [new SerializedProperty { Property = property.ToMetaPointer(), Value = value }]
                }
            ]
        };

        IDeserializer deserializer = new DeserializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithHandler(handler)
            .WithLanguage(language)
            .Build();

        return deserializer.Deserialize(serializationChunk).Single();
    }
}
