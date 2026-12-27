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

namespace LionWeb.Core.Test.Migration;

using Core.Migration;
using Languages.Generated.V2023_1.TestLanguage;
using M3;

[TestClass]
public class MigrationRetagTests : MigrationTestsBase
{
    [TestMethod]
    public async Task Migrate_Default_RetagsAndForcesChanged()
    {
        var input = new LinkTestConcept("circle");
        MemoryStream inputStream = await Serialize(input);

        var targetLang = DynamicClone(LionWebVersions.v2024_1_Compatible, TestLanguageLanguage.Instance);
        targetLang.Version = "v2";

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, []);
        var migration = new NoopMigration(targetLang);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);

        Assert.IsTrue(migrated);
        var knownLanguages = migrator.KnownLanguages.ToList();
        Assert.AreEqual(1, knownLanguages.Count);
        Assert.AreEqual("v2", knownLanguages[0].Version);
    }

    [TestMethod]
    public async Task Migrate_NoRetag_LeavesOriginLanguageUntouched()
    {
        var input = new LinkTestConcept("circle");
        MemoryStream inputStream = await Serialize(input);

        var targetLang = DynamicClone(LionWebVersions.v2024_1_Compatible, TestLanguageLanguage.Instance);
        targetLang.Version = "v2";

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, []);
        var migration = new NoopMigration(targetLang, false);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);

        Assert.IsFalse(migrated);
        var knownLanguages = migrator.KnownLanguages.ToList();
        Assert.AreEqual(1, knownLanguages.Count);
        Assert.AreEqual(TestLanguageLanguage.Instance.Version, knownLanguages[0].Version);
    }

    private class NoopMigration(Language destination, bool retagsOriginLanguage = true) : MigrationBase<Language>(
        LanguageIdentity.FromLanguage(TestLanguageLanguage.Instance), destination)
    {
        protected override bool RetagsOriginLanguage => retagsOriginLanguage;

        protected override MigrationResult MigrateInternal(List<LenientNode> inputRootNodes) =>
            new(false, inputRootNodes);
    }
}
