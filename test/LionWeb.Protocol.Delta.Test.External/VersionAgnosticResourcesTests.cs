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
using System.Text.Json.Nodes;

/// <summary>
/// Ensures the version-agnostic resources in <c>resources/all</c>, expanded for a LionWeb version,
/// are equivalent to the corresponding resources in that version's own folder, if there are any.
/// </summary>
[TestClass]
public class VersionAgnosticResourcesTests : ExternalDeltaTestsBase
{
    [TestMethod]
    public void ExpandedAllEqualsVersionFolders()
    {
        var allDir = ResourceFolder.All.Directory();
        var allFiles = allDir.EnumerateFiles("*.json", SearchOption.AllDirectories).ToList();
        Assert.IsNotEmpty(allFiles, "No files in resources/all");

        List<string> problems = [];
        foreach (var version in LionWebVersions.AllPureVersions)
        {
            foreach (var file in allFiles)
            {
                var relative = Path.GetRelativePath(allDir.FullName, file.FullName);
                var versionFile = Path.Combine(ResourceFolders.Of(version).Directory().FullName, relative);
                var label = $"{version.VersionString}/{relative}";

                // Files only present in all/ are version-agnostic scenarios without a version-specific counterpart.
                if (!File.Exists(versionFile))
                    continue;

                var expanded = JsonNode.Parse(Expand(File.ReadAllText(file.FullName), version));
                var expected = JsonNode.Parse(File.ReadAllText(versionFile));
                if (!JsonNode.DeepEquals(expanded, expected))
                    problems.Add($"{label}: differs");
            }
        }

        Assert.IsEmpty(problems, "Version-agnostic resources differ:\n" + string.Join("\n", problems));
    }
}
