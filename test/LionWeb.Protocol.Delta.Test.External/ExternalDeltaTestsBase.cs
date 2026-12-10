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
using System.Text.RegularExpressions;

/// <summary>
/// Shared infrastructure to run externally provided delta protocol scenarios.
/// </summary>
/// <remarks>
/// Scenarios live in <c>resources/&lt;LionWeb version&gt;/&lt;role&gt;/&lt;scenario&gt;/</c>, with role being
/// <c>client</c> or <c>repository</c>.
/// Each scenario contains <c>00model.json</c> as initial model, and per step <c>NN</c>
/// an input (<c>NNevent.json</c> for clients, <c>NNcommand.json</c> for repositories) and the expected model <c>NNmodel.json</c>.
/// <c>resources/&lt;LionWeb version&gt;/languages/*.json</c> contains all languages used by that version's scenarios;
/// by default (see <see cref="ResolveLanguages"/>) they are loaded dynamically, so the dynamic test variants do not depend on any generated language.
/// The <c>Generated</c> test variants replace them with generated equivalents looked up in <see cref="GeneratedLanguages"/>.
/// </remarks>
public abstract class ExternalDeltaTestsBase
{
    private const string _languages = "languages";

    private const string _versionPlaceholder = "${lionWebVersion}";

    protected static readonly TimeSpan StepTimeout = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Gets or sets the test context which provides
    /// information about and functionality for the current test run.
    /// </summary>
    public TestContext TestContext { get; set; }

    #region Scenario discovery

    /// Lists all scenarios available for <paramref name="role"/> in LionWeb version <paramref name="versionString"/>.
    /// Takes the version as string so it can be passed as constant <see cref="DynamicDataAttribute"/> argument.
    public static IEnumerable<object[]> ListScenarios(string versionString, ScenarioRole role)
    {
        var lionWebVersion = LionWebVersions.GetPureByVersionString(versionString);
        return Scenario.List(ResourceFolders.Of(lionWebVersion), role)
            .Select(scenario => (object[])[scenario.Name])
            .ToList();
    }

    /// Lists all (LionWeb version, scenario) pairs for the version-agnostic scenarios of <paramref name="role"/>.
    public static IEnumerable<object[]> ListVersionAgnosticScenarios(ScenarioRole role)
    {
        var scenarios = Scenario.List(ResourceFolders.All, role);
        return LionWebVersions.AllPureVersions
            .SelectMany(v => scenarios.Select(s => (object[])[v.VersionString, s.Name]))
            .ToList();
    }

    #endregion

    #region Languages

    /// Provides the languages used by the scenarios in <paramref name="folder"/>.
    /// Defaults to dynamically loading them from the JSON files; derived classes may substitute other implementations.
    protected virtual List<Language> ResolveLanguages(DirectoryInfo folder, LionWebVersions lionWebVersion) =>
        LoadLanguages(folder, lionWebVersion);

    /// Loads all languages from <paramref name="folder"/>, expanded for <paramref name="lionWebVersion"/>.
    protected static List<Language> LoadLanguages(DirectoryInfo folder, LionWebVersions lionWebVersion)
    {
        var version = lionWebVersion.VersionString;
        var languageDir = new DirectoryInfo(Path.Combine(folder.FullName, _languages));
        if (!languageDir.Exists)
        {
            return [];
        }

        List<SerializationChunk> chunks = languageDir.EnumerateFiles("*.json")
            .OrderBy(f => f.Name, StringComparer.Ordinal)
            .Select(f => ReadChunk(f, lionWebVersion))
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

    private static SerializationChunk ReadChunk(FileInfo fileInfo, LionWebVersions lionWebVersion) =>
        JsonUtils.ReadJsonFromString<SerializationChunk>(Expand(File.ReadAllText(fileInfo.FullName), lionWebVersion));

    protected static IForest DeserializeModel(FileInfo fileInfo, LionWebVersions lionWebVersion, List<Language> languages)
    {
        var chunk = ReadChunk(fileInfo, lionWebVersion);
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

    protected static T DeserializeDelta<T>(FileInfo fileInfo, LionWebVersions lionWebVersion) where T : class, IDeltaContent =>
        new DeltaSerializer().Deserialize<T>(Expand(File.ReadAllText(fileInfo.FullName), lionWebVersion));

    private static readonly Regex _builtinReference = new(
        """("resolveInfo"\s*:\s*)"LionWeb\.LionCore_(builtins|M3)\.([^"]+)"(\s*,\s*"reference"\s*:\s*)null""",
        RegexOptions.Compiled);

    /// Expands version-agnostic resource content for <paramref name="lionWebVersion"/>:
    /// <list type="bullet">
    /// <item>replaces <c>${lionWebVersion}</c> with the version string;</item>
    /// <item>for LionWeb 2023.1 only, rewrites references to LionCore-builtins / LionCore-M3 elements from
    /// resolveInfo-with-prefix and <c>null</c> reference (2024.1+ style) to plain name resolveInfo and id reference (2023.1 style).</item>
    /// </list>
    /// Content of real version folders contains neither, so this is a no-op for them.
    public static string Expand(string json, LionWebVersions lionWebVersion)
    {
        var result = json.Replace(_versionPlaceholder, lionWebVersion.VersionString);

        if (lionWebVersion != LionWebVersions.v2023_1)
            return result;

        return _builtinReference.Replace(result, m =>
        {
            var language = m.Groups[2].Value == "builtins"
                ? (Language)LionWebVersions.v2023_1.BuiltIns
                : LionWebVersions.v2023_1.LionCore;
            var parts = m.Groups[3].Value.Split('.');
            IKeyed? target = language.Entities.FirstOrDefault(e => e.Name == parts[0]);
            if (target != null && parts.Length > 1)
                target = ((INode)target).Children().OfType<IKeyed>().FirstOrDefault(c => c.Name == parts[1]);
            if (target == null || parts.Length > 2)
                Assert.Fail($"Cannot resolve '{m.Groups[3].Value}' in language {language.Name} of LionWeb 2023.1");

            return $"{m.Groups[1].Value}\"{target.Name}\"{m.Groups[4].Value}\"{target.GetId()}\"";
        });
    }

    #endregion
}
