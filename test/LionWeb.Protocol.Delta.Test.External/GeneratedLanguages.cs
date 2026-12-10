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

namespace LionWeb.Protocol.Delta.Test.External;

using Core;
using Core.M3;

/// <summary>
/// Equivalence table: (LionWeb version, language key, language version) &rarr; generated language
/// that is equivalent to the language provided as JSON in the resources.
/// </summary>
public static class GeneratedLanguages
{
    private static readonly Dictionary<(LionWebVersions, string, string), Language> _table = new Language[]
    {
        global::LionWeb.Core.Test.Languages.Generated.V2023_1.TestLanguage.TestLanguageLanguage.Instance,
        global::LionWeb.Core.Test.Languages.Generated.V2024_1.TestLanguage.TestLanguageLanguage.Instance,
        global::LionWeb.Core.Test.Languages.Generated.V2026_1.TestLanguage.TestLanguageLanguage.Instance,
    }.ToDictionary(l => (l.LionWebVersion, l.Key, l.Version));

    /// Finds the generated equivalent of <paramref name="dynamicLanguage"/>, or fails the test if there is none.
    public static Language Resolve(Language dynamicLanguage, LionWebVersions lionWebVersion)
    {
        var key = dynamicLanguage.Key;
        var version = dynamicLanguage.Version;

        if (!_table.TryGetValue((lionWebVersion, key, version), out var generated))
        {
            Assert.Fail($"No generated language registered in {nameof(GeneratedLanguages)} for key '{key}', version '{version}', LionWeb version {lionWebVersion.VersionString}");
            throw new InvalidOperationException();
        }

        return generated;
    }
}
