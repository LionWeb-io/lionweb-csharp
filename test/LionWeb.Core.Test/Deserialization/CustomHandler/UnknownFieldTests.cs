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

namespace LionWeb.Core.Test.Deserialization.CustomHandler;

using Core.Serialization;
using Languages.Generated.V2024_1.SDTLang;
using M1;
using M3;
using Decimal = Languages.Generated.V2024_1.SDTLang.Decimal;

/// <summary>
/// Tests for <see cref="DeserializerExceptionHandler.UnknownField"/>
/// </summary>
[TestClass]
public class UnknownFieldTests
{
    private readonly LionWebVersions _lionWebVersion = LionWebVersions.Current;

    private class DeserializerHealingHandler(Func<string, StructuredDataType, Field?> heal)
        : DeserializerExceptionHandler
    {
        public override Field? UnknownField(string fieldKey, StructuredDataType structuredDataType, Feature property,
            IReadableNode node) =>
            heal(fieldKey, structuredDataType);
    }


    [TestMethod]
    public void unknown_field_does_not_heal()
    {
        List<(string, string)> reported = [];
        var handler = new DeserializerHealingHandler((fieldKey, sdt) =>
        {
            reported.Add((sdt.Name, fieldKey));
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_amount, """
                                                                                 {
                                                                                   "other": { "a": [1] },
                                                                                   "key-SDTDigital": "true",
                                                                                   "key-SDTValue": { "key-SDTInt": "5", "KEY-SDTFRAC": "1", "key-SDTFrac": "-7" },
                                                                                   "key-SDTCurr": "key-SDTEur"
                                                                                 }
                                                                                 """, handler);

        CollectionAssert.AreEqual(new[] { ("Amount", "other"), ("Decimal", "KEY-SDTFRAC") }, reported);
        Assert.AreEqual(
            new Amount { Value = new Decimal { Int = 5, Frac = -7 }, Digital = true, Currency = Currency.EUR },
            concept.Amount);
    }

    [TestMethod]
    public void duplicate_key_in_ignored_value_is_not_reported()
    {
        List<string> reported = [];
        var handler = new DeserializerHealingHandler((fieldKey, sdt) =>
        {
            reported.Add(fieldKey);
            return null;
        });

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal,
            """{"other":{"a":1,"a":2}}""", handler);

        CollectionAssert.AreEqual(new[] { "other" }, reported);
        Assert.AreEqual(new Decimal(), concept.Decimal);
    }

    [TestMethod]
    public void unknown_field_is_skipped_up_to_nesting_depth_64()
    {
        List<string> reported = [];
        var handler = new DeserializerHealingHandler((fieldKey, sdt) =>
        {
            reported.Add(fieldKey);
            return null;
        });
        // the SDT object itself is one level of nesting
        var depth64 = """{"other":""" + new string('[', 63) + new string(']', 63) + "}";
        var depth65 = """{"other":""" + new string('[', 64) + new string(']', 64) + "}";

        var concept = DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal, depth64, handler);

        CollectionAssert.AreEqual(new[] { "other" }, reported);
        Assert.AreEqual(new Decimal(), concept.Decimal);
        // deeper values are reported as unknown datatype, which this handler does not heal
        Assert.ThrowsExactly<DeserializerException>(() =>
            DeserializeSdt(SDTLangLanguage.Instance.SDTConcept_decimal, depth65, handler));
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
                new SerializedNode { Id = "foo", Classifier = language.SDTConcept.ToMetaPointer(), Properties = [new SerializedProperty { Property = property.ToMetaPointer(), Value = value }] }
            ]
        };

        IDeserializer deserializer = new DeserializerBuilder()
            .WithHandler(handler)
            .WithLanguage(language)
            .Build();

        return (SDTConcept)deserializer.Deserialize(serializationChunk).Single();
    }
}