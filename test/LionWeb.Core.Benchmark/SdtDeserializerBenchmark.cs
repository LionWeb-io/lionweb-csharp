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

namespace LionWeb.Core.Benchmark;

using BenchmarkDotNet.Attributes;
using M1;
using Serialization;
using Test.Languages.Generated.V2024_1.SDTLang;
using Decimal = Test.Languages.Generated.V2024_1.SDTLang.Decimal;

/// Reads a chunk synchronously, with and without properties with an SDT.
[MemoryDiagnoser]
public class SdtDeserializerBenchmark
{
    private MemoryStream _stream;

    [Params(1, 1_000, 50_000)] public int Nodes;

    public enum Value
    {
        None,
        Small,
        Nested
    }

    [ParamsAllValues] public Value Sdt;

    [GlobalSetup]
    public void Setup()
    {
        var nodes = Enumerable.Range(0, Nodes).Select(i => (IReadableNode)CreateNode($"id{i}")).ToList();

        _stream = new MemoryStream();
        var serializer = new SerializerBuilder().WithLionWebVersion(LionWebVersions.v2024_1).Build();
        JsonUtils.WriteNodesToStream(_stream, serializer, nodes);
    }

    private SDTConcept CreateNode(string id)
    {
        var node = new SDTConcept(id);
        if (Sdt == Value.Small)
            node.Decimal = new Decimal { Int = 42 };
        if (Sdt == Value.Nested)
            node.Amount = new Amount { Value = new Decimal { Int = 42 } };
        return node;
    }

    [Benchmark]
    public List<IReadableNode> Deserialize_Stream()
    {
        _stream.Position = 0;
        var deserializer = new DeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .WithLanguage(SDTLangLanguage.Instance)
            .Build();
        return JsonUtils.ReadNodesFromStream(_stream, deserializer);
    }
}