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

/// Resource folders below <c>resources/</c>: each LionWeb version's own folder, and the version-agnostic <see cref="All"/>.
public static class ResourceFolders
{
    private static readonly string _resourcesBase = Path.Combine(AppContext.BaseDirectory, "resources");

    /// Pseudo version folder with version-agnostic resources, see <see cref="ExternalDeltaTestsBase.Expand"/>.
    public static DirectoryInfo All => new(Path.Combine(_resourcesBase, "all"));

    /// The folder holding the resources of <paramref name="lionWebVersion"/>.
    public static DirectoryInfo Of(LionWebVersions lionWebVersion) => new(Path.Combine(_resourcesBase, lionWebVersion.VersionString));
}