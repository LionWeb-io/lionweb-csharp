// Copyright 2024 TRUMPF Laser SE and other contributors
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
// SPDX-FileCopyrightText: 2024 TRUMPF Laser SE and other contributors
// SPDX-License-Identifier: Apache-2.0

namespace LionWeb.Core.Test.Serialization.LionWebVersion;

using Core.Serialization;
using M1;
using M3;

[TestClass]
public class Instance24vs26Tests : LionWebVersionsTestBase
{
    [TestMethod]
    public void Serialize24_Deserialize26()
    {
        DynamicLanguage language = Serialize(LionWebVersions.v2024_1, out INode conceptNodeA, out INode conceptNodeB,
            out SerializationChunk chunk);

        Assert.ThrowsExactly<VersionMismatchException>(() => Deserialize(language, LionWebVersions.v2026_1, chunk));
    }

    [TestMethod]
    public void Serialize26_Deserialize24()
    {
        DynamicLanguage language = Serialize(LionWebVersions.v2026_1, out INode conceptNodeA, out INode conceptNodeB,
            out SerializationChunk chunk);

        Assert.ThrowsExactly<VersionMismatchException>(() => Deserialize(language, LionWebVersions.v2024_1, chunk));
    }

    [TestMethod]
    public void Serialize24_Deserialize26_Compatible()
    {
        DynamicLanguage language = Serialize(LionWebVersions.v2024_1, out INode conceptNodeA, out INode conceptNodeB,
            out SerializationChunk chunk);

        List<IReadableNode> nodes = Deserialize(language, LionWebVersions.v2026_1_Compatible, chunk);

        AssertEquals([conceptNodeA, conceptNodeB], nodes);
    }

    [TestMethod]
    public void Serialize26_Deserialize26_Compatible()
    {
        DynamicLanguage language = Serialize(LionWebVersions.v2026_1, out INode conceptNodeA, out INode conceptNodeB,
            out SerializationChunk chunk);

        List<IReadableNode> nodes = Deserialize(language, LionWebVersions.v2026_1_Compatible, chunk);

        AssertEquals([conceptNodeA, conceptNodeB], nodes);
    }

    [TestMethod]
    public void InstanceLanguage24_Chunk26()
    {
        CreateInstances(LionWebVersions.v2024_1, out _, out _, out var input);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2026_1)
            .Build();

        Assert.ThrowsExactly<VersionMismatchException>(() => serializer.SerializeToChunk(input));
    }

    [TestMethod]
    public void InstanceLanguage24_Chunk26_Compatible()
    {
        CreateInstances(LionWebVersions.v2024_1, out _, out _, out var input);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2026_1_Compatible)
            .Build();

        var chunk = serializer.SerializeToChunk(input);
        Assert.AreEqual("2026.1", chunk.SerializationFormatVersion);
    }

    [TestMethod]
    public void InstanceLanguage26_Chunk24()
    {
        CreateInstances(LionWebVersions.v2026_1, out _, out _, out var input);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build();

        Assert.ThrowsExactly<VersionMismatchException>(() => serializer.SerializeToChunk(input));
    }

    [TestMethod]
    public void DeserializeInstancesFromDifferentVersions_26_Compatible()
    {
        var lang24 = CreateLanguage("2024_1_", LionWebVersions.v2024_1);
        lang24.Version = "xx2024.1";

        var lang26 = CreateLanguage("2026_1_", LionWebVersions.v2026_1);
        lang26.Version = "xx2026.1";

        var deserializer = new DeserializerBuilder()
            .WithLanguage(lang24)
            .WithLanguage(lang26)
            .WithLionWebVersion(LionWebVersions.v2026_1_Compatible)
            .Build();

        var chunk = new SerializationChunk
        {
            SerializationFormatVersion = "2026.1",
            Languages =
            [
                new SerializedLanguageReference { Key = lang24.Key, Version = lang24.Version },
                new SerializedLanguageReference { Key = lang26.Key, Version = lang26.Version }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "a",
                    Classifier = new MetaPointer(lang24.Key, lang24.Version, "key-myConcept"),
                    References =
                    [
                        new SerializedReference { Reference = new MetaPointer(lang24.Key, lang24.Version, "key-myRef"), Targets = [new SerializedReferenceTarget { Reference = "b" }] }
                    ],
                },
                new SerializedNode { Id = "b", Classifier = new MetaPointer(lang26.Key, lang26.Version, "key-myConcept"), }
            ]
        };

        var nodes = deserializer.Deserialize(chunk);
        Assert.AreEqual(2, nodes.Count);
    }

    [TestMethod]
    public void DeserializeInstancesFromDifferentVersions_24_Compatible()
    {
        var lang24 = CreateLanguage("2024_1_", LionWebVersions.v2024_1);
        lang24.Version = "xx2024.1";

        var lang26 = CreateLanguage("2026_1_", LionWebVersions.v2026_1);
        lang26.Version = "xx2026.1";

        var deserializer = new DeserializerBuilder()
            .WithLanguage(lang24)
            .WithLanguage(lang26)
            .WithLionWebVersion(LionWebVersions.v2026_1_Compatible)
            .Build();

        var chunk = new SerializationChunk
        {
            SerializationFormatVersion = "2024.1",
            Languages =
            [
                new SerializedLanguageReference { Key = lang24.Key, Version = lang24.Version },
                new SerializedLanguageReference { Key = lang26.Key, Version = lang26.Version }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "a",
                    Classifier = new MetaPointer(lang24.Key, lang24.Version, "key-myConcept"),
                    References =
                    [
                        new SerializedReference { Reference = new MetaPointer(lang24.Key, lang24.Version, "key-myRef"), Targets = [new SerializedReferenceTarget { Reference = "b" }] }
                    ],
                },
                new SerializedNode { Id = "b", Classifier = new MetaPointer(lang26.Key, lang26.Version, "key-myConcept"), }
            ]
        };

        var nodes = deserializer.Deserialize(chunk);
        Assert.AreEqual(2, nodes.Count);
    }
}