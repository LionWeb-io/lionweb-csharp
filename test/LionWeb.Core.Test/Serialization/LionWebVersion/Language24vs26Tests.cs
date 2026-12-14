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

[TestClass]
public class Language24vs26Tests : LionWebVersionsTestBase
{
    [TestMethod]
    public void Serialize24_Deserialize26()
    {
        var language = CreateLanguage("2024_1_", LionWebVersions.v2024_1);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build();

        SerializationChunk chunk = serializer.SerializeToChunk(language.Descendants(true, true));

        Assert.ThrowsExactly<VersionMismatchException>(() => new LanguageDeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2026_1)
            .Build()
            .Deserialize(chunk)
        );
    }

    [TestMethod]
    public void Serialize24_Deserialize26_Compatible()
    {
        var language = CreateLanguage("2024_1_", LionWebVersions.v2024_1);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build();

        SerializationChunk chunk = serializer.SerializeToChunk(language.Descendants(true, true));

        var deserialized = new LanguageDeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2026_1_Compatible)
            .Build()
            .Deserialize(chunk)
            .Cast<IReadableNode>()
            .ToList();

        Assert.AreEqual(1, deserialized.Count);

        var expected = CreateLanguage("2026_1_", LionWebVersions.v2026_1);

        AssertEquals(expected, deserialized);
    }

    [TestMethod]
    public void Serialize26_Deserialize24()
    {
        var language = CreateLanguage("2026_1_", LionWebVersions.v2026_1);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2026_1)
            .Build();

        SerializationChunk chunk = serializer.SerializeToChunk(language.Descendants(true, true));

        Assert.ThrowsExactly<VersionMismatchException>(() => new LanguageDeserializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build()
            .Deserialize(chunk)
        );
    }

    [TestMethod]
    public void Language24_Chunk26()
    {
        var language = CreateLanguage("2024_1_", LionWebVersions.v2024_1);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2026_1)
            .Build();

        Assert.ThrowsExactly<VersionMismatchException>(() =>
            serializer.SerializeToChunk(language.Descendants(true, true))
        );
    }

    [TestMethod]
    public void Language26_Chunk24()
    {
        var language = CreateLanguage("2026_1_", LionWebVersions.v2026_1);

        var serializer = new SerializerBuilder()
            .WithLionWebVersion(LionWebVersions.v2024_1)
            .Build();

        Assert.ThrowsExactly<VersionMismatchException>(() =>
            serializer.SerializeToChunk(language.Descendants(true, true))
        );
    }
}