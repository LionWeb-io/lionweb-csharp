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
using M2;
using M3;
using System.Text.Json;

[TestClass]
public class InstanceTests : LionWebVersionsTestBase
{
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void SameVersion(Type versionIface)
    {
        var lionWebVersion = LionWebVersions.GetByInterface(versionIface);

        DynamicLanguage language = Serialize(lionWebVersion, out INode conceptNodeA, out INode conceptNodeB,
            out SerializationChunk chunk);

        List<IReadableNode> nodes = Deserialize(language, lionWebVersion, chunk);

        AssertEquals([conceptNodeA, conceptNodeB], nodes);
    }

    /// Reference to a built-in/M3 feature without target id: resolveInfo must be <c>&lt;prefix&gt;INamed.name</c> and resolve back.
    [TestMethod]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2026_1))]
    public void SameVersion_BuiltInFeatureReference(Type versionIface)
    {
        var lionWebVersion = LionWebVersions.GetByInterface(versionIface);
        var language = CreateInstances(lionWebVersion, out INode conceptNodeA, out INode conceptNodeB,
            out List<IReadableNode> input);

        var feature = lionWebVersion.BuiltIns.INamed_name;
        var myRef = ((Concept)language.ClassifierByKey("key-myConcept")).FeatureByKey("key-myRef");
        conceptNodeB.Set(myRef, ReferenceTarget.FromNode(feature));

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithPersistedLionCoreReferenceTargetIds(false)
            .Build();
        var chunk = serializer.SerializeToChunk(input);

        var serializedNodeB = chunk.Nodes.First(n => n.Id == conceptNodeB.GetId());
        var serializedRef = serializedNodeB.References.First(r => r.Reference.Key == "key-myRef");
        var target = serializedRef.Targets.Single();
        Assert.IsNull(target.Reference);
        Assert.AreEqual("LionWeb.LionCore_builtins.INamed.name", target.ResolveInfo);

        List<IReadableNode> nodes = Deserialize(language, lionWebVersion, chunk);

        var deserializedB = nodes.Single(n => n.GetId() == conceptNodeB.GetId());
        Assert.AreSame(feature, deserializedB.Get(myRef));
    }

    [TestMethod]
    public void SameVersion_BuiltInFeatureReference_2023_1()
    {
        var lionWebVersion = LionWebVersions.v2023_1;
        var language = CreateInstances(lionWebVersion, out INode conceptNodeA, out INode conceptNodeB,
            out List<IReadableNode> input);

        var feature = lionWebVersion.BuiltIns.INamed_name;
        var myRef = ((Concept)language.ClassifierByKey("key-myConcept")).FeatureByKey("key-myRef");
        conceptNodeB.Set(myRef, ReferenceTarget.FromNode(feature));

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithPersistedLionCoreReferenceTargetIds(false)
            .Build();
        var chunk = serializer.SerializeToChunk(input);

        var serializedNodeB = chunk.Nodes.First(n => n.Id == conceptNodeB.GetId());
        var serializedRef = serializedNodeB.References.First(r => r.Reference.Key == "key-myRef");
        var target = serializedRef.Targets.Single();
        Assert.IsNull(target.Reference);
        Assert.AreEqual("LionCore-builtins-INamed-name", target.ResolveInfo);

        List<IReadableNode> nodes = Deserialize(language, lionWebVersion, chunk);

        var deserializedB = nodes.Single(n => n.GetId() == conceptNodeB.GetId());
        Assert.AreSame(feature, deserializedB.Get(myRef));
    }

    /// Reference to a built-in/M3 feature without target id: resolveInfo must be <c>&lt;prefix&gt;Concept.extends</c> and resolve back.
    [TestMethod]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2026_1))]
    public void SameVersion_M3FeatureReference(Type versionIface)
    {
        var lionWebVersion = LionWebVersions.GetByInterface(versionIface);
        var language = CreateInstances(lionWebVersion, out INode conceptNodeA, out INode conceptNodeB,
            out List<IReadableNode> input);

        var feature = lionWebVersion.LionCore.Concept_extends;
        var myRef = ((Concept)language.ClassifierByKey("key-myConcept")).FeatureByKey("key-myRef");
        conceptNodeB.Set(myRef, ReferenceTarget.FromNode(feature));

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithPersistedLionCoreReferenceTargetIds(false)
            .Build();
        var chunk = serializer.SerializeToChunk(input);

        var serializedNodeB = chunk.Nodes.First(n => n.Id == conceptNodeB.GetId());
        var serializedRef = serializedNodeB.References.First(r => r.Reference.Key == "key-myRef");
        var target = serializedRef.Targets.Single();
        Assert.IsNull(target.Reference);
        Assert.AreEqual("LionWeb.LionCore_M3.Concept.extends", target.ResolveInfo);

        List<IReadableNode> nodes = Deserialize(language, lionWebVersion, chunk);

        var deserializedB = nodes.Single(n => n.GetId() == conceptNodeB.GetId());
        Assert.AreSame(feature, deserializedB.Get(myRef));
    }
    
    [TestMethod]
    public void SameVersion_M3FeatureReference_2023_1()
    {
        var lionWebVersion = LionWebVersions.v2023_1;
        var language = CreateInstances(lionWebVersion, out INode conceptNodeA, out INode conceptNodeB,
            out List<IReadableNode> input);

        var feature = lionWebVersion.LionCore.Concept_extends;
        var myRef = ((Concept)language.ClassifierByKey("key-myConcept")).FeatureByKey("key-myRef");
        conceptNodeB.Set(myRef, ReferenceTarget.FromNode(feature));

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithPersistedLionCoreReferenceTargetIds(false)
            .Build();
        var chunk = serializer.SerializeToChunk(input);

        var serializedNodeB = chunk.Nodes.First(n => n.Id == conceptNodeB.GetId());
        var serializedRef = serializedNodeB.References.First(r => r.Reference.Key == "key-myRef");
        var target = serializedRef.Targets.Single();
        Assert.IsNull(target.Reference);
        Assert.AreEqual("Concept-extends", target.ResolveInfo);

        List<IReadableNode> nodes = Deserialize(language, lionWebVersion, chunk);

        var deserializedB = nodes.Single(n => n.GetId() == conceptNodeB.GetId());
        Assert.AreSame(feature, deserializedB.Get(myRef));
    }

    [TestMethod]
    public void SerializeInstancesFromDifferentVersions()
    {
        var lang23 = CreateLanguage("2023_1_", LionWebVersions.v2023_1);
        lang23.Version = "xx2023.1";

        var lang24 = CreateLanguage("2024_1_", LionWebVersions.v2024_1);
        lang24.Version = "xx2024.1";

        var concept23 = lang23.ClassifierByKey("key-myConcept");
        var concept24 = lang24.ClassifierByKey("key-myConcept");

        var node23 = lang23.GetFactory().CreateNode(NextId("2023_1_inst_"), concept23);
        var node24 = lang24.GetFactory().CreateNode(NextId("2024_1_inst_"), concept24);

        node23.Set(concept23.FeatureByKey("key-myRef"), node24);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2023_1)
            .Build();

        Assert.ThrowsExactly<VersionMismatchException>(() => serializer.SerializeToChunk([node23, node24]));
    }

    [TestMethod]
    public void SerializeInstancesFromDifferentVersions_Compatible()
    {
        var lang23 = CreateLanguage("2023_1_", LionWebVersions.v2023_1);
        lang23.Version = "xx2023.1";

        var lang24 = CreateLanguage("2024_1_", LionWebVersions.v2024_1);
        lang24.Version = "xx2024.1";

        var concept23 = lang23.ClassifierByKey("key-myConcept");
        var concept24 = lang24.ClassifierByKey("key-myConcept");

        var node23 = lang23.GetFactory().CreateNode(NextId("2023_1_inst_"), concept23);
        var node24 = lang24.GetFactory().CreateNode(NextId("2024_1_inst_"), concept24);

        node23.Set(concept23.FeatureByKey("key-myRef"), node24);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1_Compatible)
            .Build();

        var chunk = serializer.SerializeToChunk([node23, node24]);

        Assert.AreEqual("2024.1", chunk.SerializationFormatVersion);
    }

    [TestMethod]
    public void DeserializeInstancesFromDifferentVersions()
    {
        var lang23 = CreateLanguage("2023_1_", LionWebVersions.v2023_1);
        lang23.Version = "xx2023.1";

        var lang24 = CreateLanguage("2024_1_", LionWebVersions.v2024_1);
        lang24.Version = "xx2024.1";

        Assert.ThrowsExactly<VersionMismatchException>(() =>
            new DeserializerBuilder()
                .WithLanguage(lang23)
                .WithLanguage(lang24)
                .WithLionWebVersion(LionWebVersions.v2023_1)
                .Build()
        );
    }

    [TestMethod]
    public void DeserializeStream_FormatStart()
    {
        var lang23 = CreateLanguage("2023_1_", LionWebVersions.v2023_1);
        lang23.Version = "xx2023.1";

        var deserializer = new DeserializerBuilder()
            .WithLanguage(lang23)
            .WithLionWebVersion(LionWebVersions.v2023_1)
            .Build();

        var stream = new MemoryStream();

        var chunk = new SerializationChunk { SerializationFormatVersion = "2024.1", Languages = [], Nodes = [] };
        JsonSerializer.Serialize(stream, chunk,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true });

        stream.Seek(0, SeekOrigin.Begin);

        Assert.ThrowsExactly<VersionMismatchException>(() => JsonUtils.ReadNodesFromStream(stream, deserializer));
    }

    [TestMethod]
    public void DeserializeStream_FormatEnd()
    {
        var lang23 = CreateLanguage("2023_1_", LionWebVersions.v2023_1);
        lang23.Version = "xx2023.1";

        var deserializer = new DeserializerBuilder()
            .WithLanguage(lang23)
            .WithLionWebVersion(LionWebVersions.v2023_1)
            .Build();

        var stream = new MemoryStream();

        var chunk = new LazySerializationChunk
        {
            SerializationFormatVersion = "2024.1",
            Languages =
            [
                new SerializedLanguageReference { Key = lang23.Key, Version = lang23.Version },
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "a",
                    Classifier = new MetaPointer(lang23.Key, lang23.Version, "key-myConcept"),
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer(lang23.Key, lang23.Version, "key-myRef"),
                            Targets = [new SerializedReferenceTarget { Reference = "b" }]
                        }
                    ],
                },
                new SerializedNode
                {
                    Id = "b",
                    Classifier = new MetaPointer(lang23.Key, lang23.Version, "key-myConcept"),
                }
            ]
        };
        JsonSerializer.Serialize(stream, chunk,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true });

        stream.Seek(0, SeekOrigin.Begin);

        Assert.ThrowsExactly<VersionMismatchException>(() => JsonUtils.ReadNodesFromStream(stream, deserializer));
    }
}