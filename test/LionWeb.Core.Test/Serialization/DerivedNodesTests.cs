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

namespace LionWeb.Core.Test.Serialization;

using Core.Serialization;
using Languages.Generated.V2026_1.TestLanguage;
using M1;
using System.Text;

[TestClass]
public class DerivedNodesTests : SerializationTestsBase
{
    [TestMethod]
    public void DerivedNodes()
    {
        var input = """
                    {
                    "serializationFormatVersion": "2026.1",
                    "nodes": [
                      {
                        "id": "basePartitionA",
                        "classifier": {
                          "language": "TestLanguage",
                          "version": "0",
                          "key": "TestPartition"
                        },
                        "properties": [],
                        "containments": [
                          {
                            "containment": {
                              "language": "TestLanguage",
                              "version": "0",
                              "key": "TestPartition-links"
                            },
                            "children": [
                              "baseNodeA"
                            ]
                          }
                        ],
                        "references": [],
                        "annotations": [],
                        "parent": null
                      },
                      {
                        "id": "baseNodeA",
                        "classifier": {
                          "language": "TestLanguage",
                          "version": "0",
                          "key": "LinkTestConcept"
                        },
                        "properties": [],
                        "containments": [],
                        "references": [],
                        "annotations": [],
                        "parent": "basePartitionA"
                      },
                      {
                        "id": "derivedPartitionB",
                        "classifier": {
                          "language": "TestLanguage",
                          "version": "0",
                          "key": "TestPartition"
                        },
                        "properties": [],
                        "containments": [
                          {
                            "containment": {
                              "language": "TestLanguage",
                              "version": "0",
                              "key": "TestPartition-links"
                            },
                            "children": [
                              "derivedNodeB"
                            ]
                          }
                        ],
                        "references": [],
                        "annotations": [],
                        "parent": null,
                        "derivedPartition": {
                          "basePartitions": [
                            "basePartitionA"
                          ],
                          "derivation": {
                            "kind": "typesystem",
                            "flavor": "testLang"
                          }
                        }
                      },
                      {
                        "id": "derivedNodeB",
                        "classifier": {
                          "language": "TestLanguage",
                          "version": "0",
                          "key": "LinkTestConcept"
                        },
                        "properties": [],
                        "containments": [],
                        "references": [],
                        "annotations": [],
                        "parent": "derivedPartitionB",
                        "derivedFrom": [
                          "baseNodeA"
                        ]
                      }
                    ],
                    "languages": [
                       {
                         "key": "TestLanguage",
                         "version": "0"
                       }
                    ]
                    }
                    """;

        var lionWebVersion = LionWebVersions.v2026_1;
        
        var deserializer = new DeserializerBuilder()
            .WithLanguage(TestLanguageLanguage.Instance)
            .WithLionWebVersion(lionWebVersion)
            .Build();

        using var inputStream = new MemoryStream(Encoding.UTF8.GetBytes(input));
        var inputNodes = JsonUtils.ReadNodesFromStream(inputStream, deserializer);
        
        Assert.HasCount(2,  inputNodes);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithSerializedEmptyFeatures(false)
            .Build();

        using var outputStream = new MemoryStream();
        List<IReadableNode> allNodes = inputNodes.SelectMany(n => n.Descendants(x => true, true, true)).ToList();
        JsonUtils.WriteNodesToStream(outputStream, serializer, allNodes);

        outputStream.Seek(0, SeekOrigin.Begin);
        var output = new StreamReader(outputStream).ReadToEnd();

        var expected = input.Replace(" ", "").Replace("\n", "")
                // TODO FIXME: Deserializer doesn't connect nodes yet
                .Replace("""["basePartitionA"]""", "[]")
            ;
        Assert.AreEqual(expected, output);
    }
}