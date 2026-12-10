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

/// A folder below <c>resources/</c>: one per LionWeb version, plus the version-agnostic <see cref="All"/>.
public enum ResourceFolder
{
    /// Resources of LionWeb 2023.1.
    V2023_1,

    /// Resources of LionWeb 2024.1.
    V2024_1,

    /// Resources of LionWeb 2026.1.
    V2026_1,

    /// Version-agnostic resources, see <see cref="ExternalDeltaTestsBase.Expand"/>.
    All
}

/// Maps <see cref="ResourceFolder"/> to LionWeb versions and directories.
public static class ResourceFolders
{
    private static readonly string _resourcesBase = Path.Combine(AppContext.BaseDirectory, "resources");

    /// The folder holding the resources of <paramref name="lionWebVersion"/>.
    public static ResourceFolder Of(LionWebVersions lionWebVersion) =>
        Enum.GetValues<ResourceFolder>()
            .Where(f => f != ResourceFolder.All)
            .Single(f => f.Version() == lionWebVersion);

    /// The LionWeb version of <paramref name="folder"/>; <see cref="ResourceFolder.All"/> has none.
    public static LionWebVersions Version(this ResourceFolder folder) => folder switch
    {
        ResourceFolder.V2023_1 => LionWebVersions.v2023_1,
        ResourceFolder.V2024_1 => LionWebVersions.v2024_1,
        ResourceFolder.V2026_1 => LionWebVersions.v2026_1,
        _ => throw new ArgumentOutOfRangeException(nameof(folder), folder, "Has no LionWeb version")
    };

    /// The directory of <paramref name="folder"/>.
    public static DirectoryInfo Directory(this ResourceFolder folder) =>
        new(Path.Combine(_resourcesBase, folder == ResourceFolder.All ? "all" : folder.Version().VersionString));
}
