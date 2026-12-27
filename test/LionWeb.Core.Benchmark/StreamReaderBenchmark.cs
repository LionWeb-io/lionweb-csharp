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
using Test.Languages.Generated.V2024_1.TestLanguage;

/// Deserializes one node through the synchronous stream reader.
[MemoryDiagnoser]
public class StreamReaderBenchmark
{
    private MemoryStream _stream;

    /// Length of the node's name: a small node and one larger than the reader's buffer.
    [Params(8, 100_000)]
    public int NameLength;

    [GlobalSetup]
    public void Setup()
    {
        _stream = new MemoryStream();
        var serializer = new SerializerBuilder().WithLionWebVersion(LionWebVersions.v2024_1).Build();
        JsonUtils.WriteNodesToStream(_stream, serializer,
            [new LinkTestConcept("node") { Name = new string('x', NameLength) }]);
    }

    [Benchmark]
    public List<IReadableNode> Deserialize_Node()
    {
        _stream.Position = 0;
        var deserializer = new DeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .WithLanguage(TestLanguageLanguage.Instance)
            .Build();
        return JsonUtils.ReadNodesFromStream(_stream, deserializer);
    }
}
