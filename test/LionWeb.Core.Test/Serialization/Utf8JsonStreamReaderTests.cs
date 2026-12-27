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

namespace LionWeb.Core.Test.Serialization;

using Core.Serialization;
using M1;
using System.Text;
using System.Text.Json;

[TestClass]
public class Utf8JsonStreamReaderTests
{
    private static string Node(string id) =>
        $$"""{"id":"{{id}}","classifier":{"language":"l","version":"1","key":"c"},"properties":[],"containments":[],"references":[],"annotations":[],"parent":null}""";

    private static readonly string _three = $"[{Node("a")},{Node("b")},{Node("c")}]";

    /// Reads every top-level object with source-generated type info and collects the ids.
    private static void ReadIds(string json, int bufferSize, List<string> ids)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        using var reader = new Utf8JsonStreamReader(stream, bufferSize);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.StartObject)
                ids.Add(reader.DeserializeWithTypeInfo(LionWebJsonSerializerContext.Default.SerializedNode)!.Id);
        }
    }

    #region ValidInput

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void SeveralObjects_InARow(int bufferSize)
    {
        var ids = new List<string>();

        ReadIds(_three, bufferSize, ids);

        CollectionAssert.AreEqual(new[] { "a", "b", "c" }, ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(4096)]
    public void Object_LongerThanBuffer(int bufferSize)
    {
        var id = new string('x', 10_000);
        var ids = new List<string>();

        ReadIds($"[{Node(id)},{Node("b")}]", bufferSize, ids);

        CollectionAssert.AreEqual(new[] { id, "b" }, ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Input_EmptyArray(int bufferSize)
    {
        var ids = new List<string>();

        ReadIds("[]", bufferSize, ids);

        Assert.IsEmpty(ids);
    }

    #endregion

    #region IncompleteInput

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Input_Empty(int bufferSize)
    {
        var json = "";
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        Assert.IsEmpty(ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Input_Blank(int bufferSize)
    {
        var json = "   ";
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        Assert.IsEmpty(ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Input_TruncatedInFirstObject(int bufferSize)
    {
        var json = _three[..40];
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        Assert.IsEmpty(ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Input_TruncatedInSecondObject(int bufferSize)
    {
        var json = _three[..(Node("a").Length + 30)];
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        CollectionAssert.AreEqual(new[] { "a" }, ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Array_UnterminatedAfterObject(int bufferSize)
    {
        var json = $"[{Node("a")}";
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        CollectionAssert.AreEqual(new[] { "a" }, ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Array_UnterminatedAfterComma(int bufferSize)
    {
        var json = $"[{Node("a")},";
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        CollectionAssert.AreEqual(new[] { "a" }, ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Object_Unterminated(int bufferSize)
    {
        var json = Node("a")[..^1];
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        Assert.IsEmpty(ids);
    }

    #endregion

    #region InvalidValues

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Object_MissingValue(int bufferSize)
    {
        var json = """[{"id":}]""";
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        Assert.IsEmpty(ids);
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(64)]
    [DataRow(4096)]
    public void Object_NumberAsId(int bufferSize)
    {
        var json = """[{"id":5}]""";
        var ids = new List<string>();

        Assert.Throws<JsonException>(() => ReadIds(json, bufferSize, ids));

        Assert.IsEmpty(ids);
    }

    #endregion

    #region Options

    [TestMethod]
    public void CallersOptionsWithoutTypeResolverStayUntouched()
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = $$"""{"serializationFormatVersion":"2024.1","languages":[{"key":"l","version":"1"}],"nodes":[]}""";

        JsonUtils.ReadNodesFromStream(new MemoryStream(Encoding.UTF8.GetBytes(json)),
            new DeserializerBuilder().WithLionWebVersion(LionWebVersions.v2024_1).Build(), null, _ => true, options);

        Assert.IsNull(options.TypeInfoResolver);
        Assert.IsFalse(options.IsReadOnly);
    }

    #endregion
}
