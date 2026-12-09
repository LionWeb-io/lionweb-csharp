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
using Languages.Generated.V2024_1.Shapes.M2;
using Languages.Generated.V2024_1.TestLanguage;
using M1;
using M2;
using System.Text;

/// <summary>
/// Tests for <see cref="IDeserializerHandler.DuplicateNodeId"/>
/// </summary>>
[TestClass]
public class DuplicateNodeIdTests
{
    private class DeserializerHealingHandler(Func<NodeId, IWritableNode, INode, string?> heal)
        : DeserializerExceptionHandler
    {
        public override string? DuplicateNodeId(NodeId nodeId, IReadableNode existingNode, IReadableNode node) =>
            heal(nodeId, (IWritableNode)existingNode, (INode)node);
    }

    [TestMethod]
    public void duplicate_node_id_does_not_heal()
    {
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages =
            [
                new SerializedLanguageReference { Key = "key-Shapes", Version = "1" }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "A",
                    Classifier = new MetaPointer("key-Shapes", "1", "key-OffsetDuplicate"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("LionCore-builtins", "2024.1",
                                "LionCore-builtins-INamed-name"),
                            Value = "First"
                        }
                    ],
                    Containments =
                    [
                        new SerializedContainment
                        {
                            Containment = new MetaPointer("key-Shapes", "1", "key-offset"),
                            Children =
                            [
                                "ChildFirst"
                            ]
                        }
                    ],
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer("key-Shapes", "1", "key-source"),
                            Targets =
                            [
                                new SerializedReferenceTarget { Reference = "RefFirst" }
                            ]
                        }
                    ],
                    Parent = null
                },
                new SerializedNode { Id = "ChildFirst", Classifier = new MetaPointer("key-Shapes", "1", "key-Coord"), Parent = "A" },
                new SerializedNode { Id = "RefFirst", Classifier = new MetaPointer("key-Shapes", "1", "key-Circle"), Parent = null },
                new SerializedNode
                {
                    Id = "A",
                    Classifier = new MetaPointer("key-Shapes", "1", "key-OffsetDuplicate"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("LionCore-builtins", "2024.1",
                                "LionCore-builtins-INamed-name"),
                            Value = "Second"
                        }
                    ],
                    Containments =
                    [
                        new SerializedContainment
                        {
                            Containment = new MetaPointer("key-Shapes", "1", "key-offset"),
                            Children =
                            [
                                "ChildSecond"
                            ]
                        }
                    ],
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer("key-Shapes", "1", "key-source"),
                            Targets =
                            [
                                new SerializedReferenceTarget { Reference = "RefSecond" }
                            ]
                        }
                    ],
                    Parent = null
                },
                new SerializedNode { Id = "ChildSecond", Classifier = new MetaPointer("key-Shapes", "1", "key-Coord"), Parent = "A" },
                new SerializedNode { Id = "RefSecond", Classifier = new MetaPointer("key-Shapes", "1", "key-Circle"), Parent = null },
            ]
        };

        List<IReadableNode> nodes = new DeserializerBuilder()
            .WithHandler(new DeserializerIgnoringHandler())
            .WithLanguage(ShapesLanguage.Instance)
            .Build()
            .Deserialize(serializationChunk);

        Assert.AreEqual(4, nodes.Count);
        OffsetDuplicate a = nodes.OfType<OffsetDuplicate>().First();
        Assert.AreEqual("A", a.GetId());
        Assert.AreEqual("First", a.Name);

        Assert.IsNotNull(a.Offset);
        Assert.AreEqual("ChildFirst", a.Offset.GetId());

        Assert.IsNotNull(a.Source);
        Assert.AreEqual("RefFirst", a.Source.GetId());

        Assert.AreEqual(2, nodes.OfType<Circle>().Count());

        Assert.AreEqual(1, nodes.OfType<Coord>().Count());
        Assert.AreEqual("ChildSecond", nodes.OfType<Coord>().First().GetId());
    }

    [TestMethod]
    public void duplicate_node_id_heals()
    {
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages =
            [
                new SerializedLanguageReference { Key = "key-Shapes", Version = "1" }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "A",
                    Classifier = new MetaPointer("key-Shapes", "1", "key-OffsetDuplicate"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("LionCore-builtins", "2024.1",
                                "LionCore-builtins-INamed-name"),
                            Value = "First"
                        }
                    ],
                    Containments =
                    [
                        new SerializedContainment
                        {
                            Containment = new MetaPointer("key-Shapes", "1", "key-offset"),
                            Children =
                            [
                                "ChildFirst"
                            ]
                        }
                    ],
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer("key-Shapes", "1", "key-source"),
                            Targets =
                            [
                                new SerializedReferenceTarget { Reference = "RefFirst" }
                            ]
                        }
                    ],
                    Parent = null
                },
                new SerializedNode { Id = "ChildFirst", Classifier = new MetaPointer("key-Shapes", "1", "key-Coord"), Parent = "A" },
                new SerializedNode { Id = "RefFirst", Classifier = new MetaPointer("key-Shapes", "1", "key-Circle"), Parent = null },
                new SerializedNode
                {
                    Id = "A",
                    Classifier = new MetaPointer("key-Shapes", "1", "key-OffsetDuplicate"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("LionCore-builtins", "2024.1",
                                "LionCore-builtins-INamed-name"),
                            Value = "Second"
                        }
                    ],
                    Containments =
                    [
                        new SerializedContainment
                        {
                            Containment = new MetaPointer("key-Shapes", "1", "key-offset"),
                            Children =
                            [
                                "ChildSecond"
                            ]
                        }
                    ],
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer("key-Shapes", "1", "key-source"),
                            Targets =
                            [
                                new SerializedReferenceTarget { Reference = "RefSecond" }
                            ]
                        }
                    ],
                    Parent = null
                },
                new SerializedNode { Id = "ChildSecond", Classifier = new MetaPointer("key-Shapes", "1", "key-Coord"), Parent = "A" },
                new SerializedNode { Id = "RefSecond", Classifier = new MetaPointer("key-Shapes", "1", "key-Circle"), Parent = null },
            ]
        };

        var deserializerHealingHandler = new DeserializerHealingHandler((id, node, arg3) => "renamed-A");

        List<IReadableNode> nodes = new DeserializerBuilder()
            .WithHandler(deserializerHealingHandler)
            .WithLanguage(ShapesLanguage.Instance)
            .Build()
            .Deserialize(serializationChunk);

        Assert.AreEqual(4, nodes.Count);
        OffsetDuplicate first = nodes.OfType<OffsetDuplicate>().First();
        Assert.AreEqual("A", first.GetId());
        Assert.AreEqual("First", first.Name);

        Assert.IsNotNull(first.Offset);
        Assert.AreEqual("ChildFirst", first.Offset.GetId());

        Assert.IsNotNull(first.Source);
        Assert.AreEqual("RefFirst", first.Source.GetId());

        OffsetDuplicate last = nodes.OfType<OffsetDuplicate>().Last();
        Assert.AreEqual("renamed-A", last.GetId());
        Assert.AreEqual("Second", last.Name);

        Assert.IsNotNull(last.Offset);
        Assert.AreEqual("ChildSecond", last.Offset.GetId());

        Assert.IsNotNull(last.Source);
        Assert.AreEqual("RefSecond", last.Source.GetId());

        Assert.AreEqual(2, nodes.OfType<Circle>().Count());
        Assert.AreEqual(0, nodes.OfType<Coord>().Count());
    }

    private readonly Dictionary<NodeId, int> _healingHandlerCallCount = new();
    private static readonly LionWebVersions _lionWebVersion = LionWebVersions.Current;

    [TestMethod]
    public void duplicate_node_id_heals_after_second_attempt()
    {
        var serializationChunk = new SerializationChunk
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages =
            [
                new SerializedLanguageReference { Key = "key-Shapes", Version = "1" }
            ],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "A",
                    Classifier = new MetaPointer("key-Shapes", "1", "key-OffsetDuplicate"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("LionCore-builtins", "2024.1",
                                "LionCore-builtins-INamed-name"),
                            Value = "First"
                        }
                    ],
                    Containments =
                    [
                        new SerializedContainment
                        {
                            Containment = new MetaPointer("key-Shapes", "1", "key-offset"),
                            Children =
                            [
                                "ChildFirst"
                            ]
                        }
                    ],
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer("key-Shapes", "1", "key-source"),
                            Targets =
                            [
                                new SerializedReferenceTarget { Reference = "RefFirst" }
                            ]
                        }
                    ],
                    Parent = null
                },
                new SerializedNode { Id = "ChildFirst", Classifier = new MetaPointer("key-Shapes", "1", "key-Coord"), Parent = "A" },
                new SerializedNode { Id = "RefFirst", Classifier = new MetaPointer("key-Shapes", "1", "key-Circle"), Parent = null },
                new SerializedNode
                {
                    Id = "A",
                    Classifier = new MetaPointer("key-Shapes", "1", "key-OffsetDuplicate"),
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = new MetaPointer("LionCore-builtins", "2024.1",
                                "LionCore-builtins-INamed-name"),
                            Value = "Second"
                        }
                    ],
                    Containments =
                    [
                        new SerializedContainment
                        {
                            Containment = new MetaPointer("key-Shapes", "1", "key-offset"),
                            Children =
                            [
                                "ChildSecond"
                            ]
                        }
                    ],
                    References =
                    [
                        new SerializedReference
                        {
                            Reference = new MetaPointer("key-Shapes", "1", "key-source"),
                            Targets =
                            [
                                new SerializedReferenceTarget { Reference = "RefSecond" }
                            ]
                        }
                    ],
                    Parent = null
                },
                new SerializedNode { Id = "ChildSecond", Classifier = new MetaPointer("key-Shapes", "1", "key-Coord"), Parent = "A" },
                new SerializedNode { Id = "RefSecond", Classifier = new MetaPointer("key-Shapes", "1", "key-Circle"), Parent = null },
            ]
        };

        var deserializerHealingHandler = new DeserializerHealingHandler((nodeId, existingNode, node) =>
        {
            if (!_healingHandlerCallCount.TryAdd(nodeId, 1))
            {
                _healingHandlerCallCount[nodeId] += 1;
            }

            return _healingHandlerCallCount[nodeId] == 1 ? "A" : "renamed-A";
        });

        List<IReadableNode> nodes = new DeserializerBuilder()
            .WithHandler(deserializerHealingHandler)
            .WithLanguage(ShapesLanguage.Instance)
            .Build()
            .Deserialize(serializationChunk);

        Assert.AreEqual(4, nodes.Count);
        OffsetDuplicate first = nodes.OfType<OffsetDuplicate>().First();
        Assert.AreEqual("A", first.GetId());
        Assert.AreEqual("First", first.Name);

        Assert.IsNotNull(first.Offset);
        Assert.AreEqual("ChildFirst", first.Offset.GetId());

        Assert.IsNotNull(first.Source);
        Assert.AreEqual("RefFirst", first.Source.GetId());

        OffsetDuplicate last = nodes.OfType<OffsetDuplicate>().Last();
        Assert.AreEqual("renamed-A", last.GetId());
        Assert.AreEqual("Second", last.Name);

        Assert.IsNotNull(last.Offset);
        Assert.AreEqual("ChildSecond", last.Offset.GetId());

        Assert.IsNotNull(last.Source);
        Assert.AreEqual("RefSecond", last.Source.GetId());

        Assert.AreEqual(2, nodes.OfType<Circle>().Count());
        Assert.AreEqual(0, nodes.OfType<Coord>().Count());
    }

    #region Exception via APIs

    private static readonly SerializationChunk _duplicateChunk = new()
    {
        SerializationFormatVersion = _lionWebVersion.VersionString,
        Languages = [new SerializedLanguageReference { Key = TestLanguageLanguage.Instance.Key, Version = TestLanguageLanguage.Instance.Version }],
        Nodes =
        [
            new SerializedNode { Id = "duplicate", Classifier = TestLanguageLanguage.Instance.TestPartition.ToMetaPointer() },
            new SerializedNode { Id = "duplicate", Classifier = TestLanguageLanguage.Instance.TestPartition.ToMetaPointer() }
        ]
    };

    private static readonly string _duplicateString = JsonUtils.WriteJsonToString(_duplicateChunk);

    private static readonly IDeserializer _duplicateDeserializer = new DeserializerBuilder()
        .WithLionWebVersion(_lionWebVersion)
        .WithLanguage(TestLanguageLanguage.Instance)
        .Build();

    [TestMethod]
    public void Exception_Deserializer()
    {
        var deserializerException = Assert.ThrowsExactly<DeserializerException>(() => _duplicateDeserializer.Deserialize(_duplicateChunk));
        Assert.AreEqual("Duplicate node with id=duplicate", deserializerException.Message);
    }

    [TestMethod]
    public void Exception_ReadNodesFromStream()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(_duplicateString));
        var deserializerException = Assert.ThrowsExactly<DeserializerException>(() => JsonUtils.ReadNodesFromStream(stream, _duplicateDeserializer));
        Assert.AreEqual("Duplicate node with id=duplicate", deserializerException.Message);
    }

    [TestMethod]
    public async Task Exception_ReadNodesFromStreamAsync()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(_duplicateString));
        var deserializerException = await Assert.ThrowsExactlyAsync<DeserializerException>(async () => await JsonUtils.ReadNodesFromStreamAsync(stream, _duplicateDeserializer));
        Assert.AreEqual("Duplicate node with id=duplicate", deserializerException.Message);
    }

    [TestMethod]
    public void Exception_Deserializer_M2()
    {
        SerializationChunk languageChunk = new()
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages = [new SerializedLanguageReference { Key = _lionWebVersion.LionCore.Key, Version = _lionWebVersion.LionCore.Version }],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "duplicate",
                    Classifier = _lionWebVersion.LionCore.Language.ToMetaPointer(),
                    Properties =
                    [
                        new SerializedProperty { Property = _lionWebVersion.BuiltIns.INamed_name.ToMetaPointer(), Value = "MyLang" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.IKeyed_key.ToMetaPointer(), Value = "MyLangKey" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Language_version.ToMetaPointer(), Value = "MyLangVersion" },
                    ]
                },
                new SerializedNode
                {
                    Id = "duplicate",
                    Classifier = _lionWebVersion.LionCore.Concept.ToMetaPointer(),
                    Properties =
                    [
                        new SerializedProperty { Property = _lionWebVersion.BuiltIns.INamed_name.ToMetaPointer(), Value = "MyConcept" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.IKeyed_key.ToMetaPointer(), Value = "MyConceptKey" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Concept_abstract.ToMetaPointer(), Value = "false" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Concept_partition.ToMetaPointer(), Value = "false" },
                    ]
                }
            ]
        };

        var deserializer = new LanguageDeserializerBuilder()
            .WithLionWebVersion(_lionWebVersion)
            .Build();
        var deserializerException = Assert.ThrowsExactly<DeserializerException>(() => deserializer.Deserialize(languageChunk));
        Assert.AreEqual("Duplicate node with id=duplicate", deserializerException.Message);
    }

    [TestMethod]
    public void Exception_Deserializer_M2_Annotations()
    {
        SerializationChunk languageChunk = new()
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages = [new SerializedLanguageReference { Key = _lionWebVersion.LionCore.Key, Version = _lionWebVersion.LionCore.Version }],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "lang",
                    Classifier = _lionWebVersion.LionCore.Language.ToMetaPointer(),
                    Properties =
                    [
                        new SerializedProperty { Property = _lionWebVersion.BuiltIns.INamed_name.ToMetaPointer(), Value = "MyLang" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.IKeyed_key.ToMetaPointer(), Value = "MyLangKey" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Language_version.ToMetaPointer(), Value = "MyLangVersion" },
                    ],
                    Containments = [
                        new SerializedContainment
                        {
                            Containment = _lionWebVersion.LionCore.Classifier_features.ToMetaPointer(),
                            Children = ["conc"]
                        }
                    ],
                    Annotations = [
                        "duplicate"
                    ]
                },
                new SerializedNode
                {
                    Id = "conc",
                    Classifier = _lionWebVersion.LionCore.Concept.ToMetaPointer(),
                    Properties =
                    [
                        new SerializedProperty { Property = _lionWebVersion.BuiltIns.INamed_name.ToMetaPointer(), Value = "MyConcept" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.IKeyed_key.ToMetaPointer(), Value = "MyConceptKey" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Concept_abstract.ToMetaPointer(), Value = "false" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Concept_partition.ToMetaPointer(), Value = "false" },
                    ],
                    Parent = "lang",
                    Annotations = [
                        "duplicate"
                    ]
                },
                new SerializedNode
                {
                    Id = "duplicate",
                    Classifier = TestLanguageLanguage.Instance.TestAnnotation.ToMetaPointer(),
                    Parent = "lang"
                },                    
                new SerializedNode
                {
                    Id = "duplicate",
                    Classifier = TestLanguageLanguage.Instance.TestAnnotation.ToMetaPointer(),
                    Parent = "conc"
                },                    
            ]
        };

        var deserializer = new LanguageDeserializerBuilder()
            .WithLionWebVersion(_lionWebVersion)
            .WithLanguage(TestLanguageLanguage.Instance)
            .Build();
        var deserializerException = Assert.ThrowsExactly<DeserializerException>(() => deserializer.Deserialize(languageChunk));
        Assert.AreEqual("Duplicate node with id=duplicate", deserializerException.Message);
    }

    [TestMethod]
    public void Exception_Deserializer_M2_Annotations_mixed()
    {
        SerializationChunk languageChunk = new()
        {
            SerializationFormatVersion = _lionWebVersion.VersionString,
            Languages = [new SerializedLanguageReference { Key = _lionWebVersion.LionCore.Key, Version = _lionWebVersion.LionCore.Version }],
            Nodes =
            [
                new SerializedNode
                {
                    Id = "lang",
                    Classifier = _lionWebVersion.LionCore.Language.ToMetaPointer(),
                    Properties =
                    [
                        new SerializedProperty { Property = _lionWebVersion.BuiltIns.INamed_name.ToMetaPointer(), Value = "MyLang" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.IKeyed_key.ToMetaPointer(), Value = "MyLangKey" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Language_version.ToMetaPointer(), Value = "MyLangVersion" },
                    ],
                    Containments = [
                        new SerializedContainment
                        {
                            Containment = _lionWebVersion.LionCore.Classifier_features.ToMetaPointer(),
                            Children = ["conc"]
                        }
                    ],
                    Annotations = [
                        "duplicate"
                    ]
                },
                new SerializedNode
                {
                    Id = "duplicate",
                    Classifier = _lionWebVersion.LionCore.Concept.ToMetaPointer(),
                    Properties =
                    [
                        new SerializedProperty { Property = _lionWebVersion.BuiltIns.INamed_name.ToMetaPointer(), Value = "MyConcept" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.IKeyed_key.ToMetaPointer(), Value = "MyConceptKey" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Concept_abstract.ToMetaPointer(), Value = "false" },
                        new SerializedProperty { Property = _lionWebVersion.LionCore.Concept_partition.ToMetaPointer(), Value = "false" },
                    ],
                    Parent = "lang"
                },
                new SerializedNode
                {
                    Id = "duplicate",
                    Classifier = TestLanguageLanguage.Instance.TestAnnotation.ToMetaPointer(),
                    Parent = "lang"
                }                    
            ]
        };

        var deserializer = new LanguageDeserializerBuilder()
            .WithLionWebVersion(_lionWebVersion)
            .WithLanguage(TestLanguageLanguage.Instance)
            .Build();
        var deserializerException = Assert.ThrowsExactly<DeserializerException>(() => deserializer.Deserialize(languageChunk));
        Assert.AreEqual("Duplicate node with id=duplicate", deserializerException.Message);
    }

    #endregion
}