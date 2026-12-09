// Copyright 2026 TRUMPF Laser SE and other contributors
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

namespace LionWeb.Protocol.Delta.Test.External;

using Core;
using Core.M1;
using Core.M2;
using Core.M3;
using Core.Serialization;
using Core.Utilities;
using Message;

/// <summary>
/// Shared infrastructure to run externally provided delta protocol scenarios.
/// </summary>
/// <remarks>
/// Scenarios live in <c>resources/&lt;LionWeb version&gt;/&lt;role&gt;/&lt;scenario&gt;/</c>, with role being
/// <c>client</c> or <c>repository</c>.
/// Each scenario contains <c>00model.json</c> as initial model, and per step <c>NN</c>
/// an input (<c>NNevent.json</c> for clients, <c>NNcommand.json</c> for repositories) and the expected model <c>NNmodel.json</c>.
/// <c>resources/&lt;LionWeb version&gt;/languages/*.json</c> contains all languages used by that version's scenarios;
/// they are loaded dynamically, so this project does not depend on any generated language.
/// </remarks>
public abstract class ExternalDeltaTestsBase
{
    private const string _languages = "languages";

    protected static readonly TimeSpan StepTimeout = TimeSpan.FromSeconds(2);

    private static readonly string _resourcesBase = Path.Combine(AppContext.BaseDirectory, "resources");

    /// <summary>
    /// Gets or sets the test context which provides
    /// information about and functionality for the current test run.
    /// </summary>
    public TestContext TestContext { get; set; }

    #region Scenario discovery

    /// Lists all scenarios available for <paramref name="role"/> in LionWeb version <paramref name="versionString"/>.
    /// Takes the version as string so it can be passed as constant <see cref="DynamicDataAttribute"/> argument.
    public static IEnumerable<object[]> ListScenarios(string versionString, string role)
    {
        var lionWebVersion = LionWebVersions.GetPureByVersionString(versionString);
        var roleDir = new DirectoryInfo(Path.Combine(_resourcesBase, lionWebVersion.VersionString, role));
        if (!roleDir.Exists)
            return [];

        return roleDir.EnumerateDirectories()
            .OrderBy(d => d.Name, StringComparer.Ordinal)
            .Select(scenarioDir => (object[])[scenarioDir.Name])
            .ToList();
    }

    /// Lists all files of one scenario, grouped by step number.
    protected static List<IGrouping<string, FileInfo>> ListSteps(LionWebVersions lionWebVersion, string role, string scenario) =>
        new DirectoryInfo(Path.Combine(_resourcesBase, lionWebVersion.VersionString, role, scenario))
            .EnumerateFiles("*.json")
            .GroupBy(f => f.Name[..2])
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

    #endregion

    #region Languages

    /// Loads all languages of <paramref name="lionWebVersion"/>.
    protected static List<Language> LoadLanguages(LionWebVersions lionWebVersion)
    {
        var version = lionWebVersion.VersionString;
        var languageDir = new DirectoryInfo(Path.Combine(_resourcesBase, version, _languages));
        if (!languageDir.Exists)
        {
            return [];
        }

        List<SerializationChunk> chunks = languageDir.EnumerateFiles("*.json")
            .OrderBy(f => f.Name, StringComparer.Ordinal)
            .Select(ReadChunk)
            .ToList();

        var languageDeserializer = new LanguageDeserializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .Build();

        List<Language> languages = [];
        
        foreach (var chunk in chunks)
        {
            Assert.AreEqual(version, chunk.SerializationFormatVersion,
                $"Language chunk in {languageDir.FullName} has unexpected serializationFormatVersion");

            languages.AddRange(languageDeserializer.Deserialize(chunk));
        }

        return languages;
    }

    #endregion

    #region Assertion

    protected static void AssertEqual(IForest expected, IForest actual, string step)
    {
        var differences = new IdComparer(
                expected.Partitions.Cast<IReadableNode?>().ToList(),
                actual.Partitions.Cast<IReadableNode?>().ToList())
            .Compare()
            .ToList();

        Assert.IsEmpty(differences,
            $"Step {step}:\n" + differences.DescribeAll(new ComparerOutputConfig { LeftDescription = "expected", RightDescription = "actual" }));
    }

    #endregion

    #region (De)serialization

    private static SerializationChunk ReadChunk(FileInfo fileInfo) =>
        JsonUtils.ReadJsonFromString<SerializationChunk>(File.ReadAllText(fileInfo.FullName));

    protected static IForest DeserializeModel(FileInfo fileInfo, LionWebVersions lionWebVersion, List<Language> languages)
    {
        var chunk = ReadChunk(fileInfo);
        Assert.AreEqual(lionWebVersion.VersionString, chunk.SerializationFormatVersion,
            $"{fileInfo.FullName} has unexpected serializationFormatVersion");

        var deserializer = new DeserializerBuilder()
            .WithLionWebVersion(lionWebVersion)
            .WithLanguages(languages)
            .Build();

        var result = new Forest();
        result.AddPartitions(deserializer.Deserialize(chunk).Cast<IPartitionInstance>());
        return result;
    }

    protected static T DeserializeDelta<T>(FileInfo fileInfo) where T : class, IDeltaContent =>
        new DeltaSerializer().Deserialize<T>(File.ReadAllText(fileInfo.FullName));

    #endregion
}
