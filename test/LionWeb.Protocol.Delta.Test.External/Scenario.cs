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

/// One scenario: directory <paramref name="Name"/> in the <paramref name="Role"/> subfolder of <paramref name="Folder"/>.
public sealed record Scenario(DirectoryInfo Folder, ScenarioRole Role, string Name)
{
    /// The directory of this scenario.
    private readonly DirectoryInfo _directory = new(Path.Combine(Folder.FullName, RoleFolder(Role), Name));

    /// Lists all files of this scenario, grouped by step number.
    public List<IGrouping<string, FileInfo>> Steps() =>
        _directory
            .EnumerateFiles("*.json")
            .GroupBy(f => f.Name[..2])
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

    /// Lists all scenarios of <paramref name="role"/> in <paramref name="folder"/>, ordered by name.
    public static List<Scenario> List(DirectoryInfo folder, ScenarioRole role)
    {
        var roleDir = new DirectoryInfo(Path.Combine(folder.FullName, RoleFolder(role)));
        if (!roleDir.Exists)
            return [];

        return roleDir.EnumerateDirectories()
            .Select(d => new Scenario(folder, role, d.Name))
            .OrderBy(s => s.Name, StringComparer.Ordinal)
            .ToList();
    }

    /// Resource folder name of <paramref name="role"/>.
    private static string RoleFolder(ScenarioRole role) => role switch
    {
        ScenarioRole.Client => "client",
        ScenarioRole.Repository => "repository",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };

    /// <inheritdoc />
    public override string ToString() => Name;
}