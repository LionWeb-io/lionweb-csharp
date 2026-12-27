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
using Core.Utilities;
using Languages.Generated.V2024_1.TestLanguage;
using M1;
using M3;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

[TestClass]
public class StreamingTests
{
    private readonly Language _language;
    private readonly LionWebVersions _lionWebVersion = LionWebVersions.Current;

    public StreamingTests()
    {
        _language = TestLanguageLanguage.Instance;
    }

    // private const long _maxSize = 1_500_000L;
    private const long _maxSize = 1_500L;

    [TestMethod]
    public void MassSerialization()
    {
        using Stream stream = File.Create("output.json");
        JsonUtils.WriteNodesToStream(stream, new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build(),
            CreateNodes(_maxSize));

        IEnumerable<INode> CreateNodes(long count)
        {
            LinkTestConcept? lastA = null;
            LinkTestConcept? lastB = null;
            LinkTestConcept? lastChild = null;
            for (long l = 0; l < count; l++)
            {
                var id = $"id{l}_{StringRandomizer.RandomLength()}";

                if (l % 10_000 == 0)
                {
                    TestContext.WriteLine(
                        $"Creating LinkTestConcept #{l} privateMem: {AsFraction(Process.GetCurrentProcess().PrivateMemorySize64)} gcMem: {AsFraction(GC.GetTotalMemory(false))}");
                }

                INode result;
                if (lastChild == null || l % 2 == 0)
                {
                    lastChild = new LinkTestConcept(id);
                    result = lastChild;
                } else if (l % 3 == 0)
                {
                    lastA = new LinkTestConcept(id) { Containment_1 = lastChild };
                    result = lastA;
                } else if (l % 17 == 0)
                {
                    lastB = new LinkTestConcept(id) { Containment_0_1 = lastChild };
                    result = lastB;
                } else if (l % 37 == 0)
                {
                    result = new TestPartition(id) { Links = [lastA!, lastB!] };
                } else
                {
                    lastChild = new LinkTestConcept(id);
                    result = lastChild;
                }

                yield return result;
            }
        }
    }

    static string AsFraction(long value) =>
        $"{value / 1_000_000D:0.000}" + "M";


    [TestMethod]
    public async Task MassDeserialization_Async()
    {
        using Stream stream =
            File.OpenRead("output.json");

        var deserializer = new DeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build();

        deserializer.RegisterInstantiatedLanguage(LionWebVersions.v2024_1.BuiltIns);
        deserializer.RegisterInstantiatedLanguage(_language);

        List<IReadableNode> nodes = await JsonUtils.ReadNodesFromStreamAsync(stream, deserializer);

        Assert.AreEqual(_maxSize, nodes.Cast<INode>().SelectMany(n => n.Descendants(true, true)).Count());
    }

    [TestMethod]
    public void MassDeserialization_Sync()
    {
        using Stream stream =
            File.OpenRead("output.json");

        var deserializer = new DeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build();

        deserializer.RegisterInstantiatedLanguage(LionWebVersions.v2024_1.BuiltIns);
        deserializer.RegisterInstantiatedLanguage(_language);

        List<IReadableNode> nodes = JsonUtils.ReadNodesFromStream(stream, deserializer);

        Assert.AreEqual(_maxSize, nodes.Cast<INode>().SelectMany(n => n.Descendants(true, true)).Count());
    }

    private static List<IReadableNode> CreateNamedNodes() =>
        Enumerable.Range(0, 500)
            .Select(i => (IReadableNode)new LinkTestConcept($"id{i}")
            {
                Name = i % 100 == 7 ? new string('x', 20_000) : $"n\u00e4me \"{i}\" \U0001F600"
            })
            .ToList();

    private MemoryStream WriteToMemory(IEnumerable<IReadableNode> nodes)
    {
        var stream = new MemoryStream();
        var serializer = new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build();
        JsonUtils.WriteNodesToStream(stream, serializer, nodes);
        stream.Position = 0;
        return stream;
    }

    private IDeserializer CreateDeserializer() =>
        new DeserializerBuilder()
            .WithLionWebVersion(_lionWebVersion)
            .WithLanguage(_language)
            .Build();

    private static void AssertSame(List<IReadableNode> expected, List<IReadableNode> actual)
    {
        Assert.HasCount(expected.Count, actual);
        var differences = new Comparer(expected!, actual!).Compare().ToList();
        Assert.IsEmpty(differences, differences.DescribeAll(new()));
    }

    #region SynchronousReading

    /// The chunk and some of its nodes are larger than the reader's buffer.
    [TestMethod]
    public void SynchronousDeserialization_ChunkLargerThanBuffer()
    {
        var expected = CreateNamedNodes();

        var actual = JsonUtils.ReadNodesFromStream(WriteToMemory(expected), CreateDeserializer());

        AssertSame(expected, actual);
    }

    [TestMethod]
    public void SynchronousDeserialization_LanguageReferences()
    {
        List<string> keys = [];

        JsonUtils.ReadNodesFromStream(WriteToMemory(CreateNamedNodes()), CreateDeserializer(),
            languageReferencesChecker: references =>
            {
                keys.AddRange(references.Select(r => r.Key));
                return true;
            });

        CollectionAssert.Contains(keys, _language.Key);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("  ")]
    [DataRow("""{"serializationFormatVersion":"2024.1","nodes":[""")]
    [DataRow("""{"serializationFormatVersion":"2024.1","nodes":[{"id":"a" """)]
    [DataRow("""{"serializationFormatVersion":"2024.1","nodes":[{"id":5}]}""")]
    public void SynchronousDeserialization_BrokenInput(string json)
    {
        Exception? exception = null;
        try
        {
            JsonUtils.ReadNodesFromStream(new MemoryStream(Encoding.UTF8.GetBytes(json)), CreateDeserializer());
        } catch (Exception e)
        {
            exception = e;
        }

        // the reader throws the internal subclass JsonReaderException
        Assert.IsInstanceOfType<JsonException>(exception);
    }

    [TestMethod]
    public void SynchronousDeserialization_CamelCaseOptions_WithoutTypeResolver()
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var expected = CreateNamedNodes();

        var actual = JsonUtils.ReadNodesFromStream(WriteToMemory(expected), CreateDeserializer(), null, _ => true,
            options);

        AssertSame(expected, actual);
    }

    [TestMethod]
    public void SynchronousDeserialization_CaseInsensitiveOptions_WithoutTypeResolver()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var expected = CreateNamedNodes();

        var actual = JsonUtils.ReadNodesFromStream(WriteToMemory(expected), CreateDeserializer(), null, _ => true,
            options);

        AssertSame(expected, actual);
    }

    #endregion

    /// <summary>
    /// Gets or sets the test context which provides
    /// information about and functionality for the current test run.
    /// </summary>
    public TestContext TestContext { get; set; }
}

public static class StringRandomizer
{
    // Constant seed for reproducible tests
    private static readonly Random _defaultRandom = new Random(0x1EE7);
    private const string _chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_-";

    public static string RandomLength() =>
        Random(_defaultRandom.Next(500));

    public static string Random(int length, string? chars = _chars) =>
        new string(Enumerable.Repeat(chars, length)
            .Select(s => s[_defaultRandom.Next(s.Length)]).ToArray());
    
    public static char RandomChar(string? chars = _chars) => chars[_defaultRandom.Next(chars.Length)];
}
