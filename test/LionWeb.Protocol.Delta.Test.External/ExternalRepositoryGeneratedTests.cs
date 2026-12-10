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
/// Same scenarios as <see cref="ExternalRepositoryTests"/>, but with generated instead of dynamic languages.
/// </summary>
[TestClass]
public class ExternalRepositoryGeneratedTests : ExternalRepositoryTests
{
    protected override List<Language> ResolveLanguages(DirectoryInfo folder, LionWebVersions lionWebVersion) =>
        base.ResolveLanguages(folder, lionWebVersion)
            .Select(l => GeneratedLanguages.Resolve(l, lionWebVersion))
            .ToList();
}