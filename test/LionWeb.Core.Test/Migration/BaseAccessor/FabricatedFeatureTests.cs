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

namespace LionWeb.Core.Test.Migration.BaseAccessor;

using Core.Migration;
using Languages.Generated.V2023_1.TestLanguage;
using M2;
using M3;

[TestClass]
public class FabricatedFeatureTests : MigrationTestsBase
{
    [TestMethod]
    public async Task SetChild_FabricatedContainment_SameKeyAsExistingProperty()
    {
        var input = new DataTypeTestConcept("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [TestLanguageLanguage.Instance]);
        var migration = new FabricatedContainmentMigration();

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);

        Assert.IsTrue(migrated);
        Assert.IsTrue(migration.Migrated);
    }

    private class FabricatedContainmentMigration() : MigrationBase<TestLanguageLanguage>(
        LanguageIdentity.FromLanguage(TestLanguageLanguage.Instance), TestLanguageLanguage.Instance)
    {
        public bool Migrated { get; private set; }

        public override bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            !Migrated && base.IsApplicable(languageIdentities);

        protected override MigrationResult MigrateInternal(List<LenientNode> inputRootNodes)
        {
            var node = inputRootNodes.First();
            var language = (DynamicLanguage)node.GetClassifier().GetLanguage();
            var dataTypeTestConcept = language.FindByKey<DynamicConcept>(TestLanguageLanguage.Instance.DataTypeTestConcept.Key);
            var linkTestConcept = language.FindByKey<DynamicConcept>(TestLanguageLanguage.Instance.LinkTestConcept.Key);

            // Fabricate a containment reusing the key of the existing DataTypeTestConcept_stringValue_1 property:
            // lookups must match by key and kind, or the property shadows the containment.
            var fabricated = dataTypeTestConcept
                .Containment("fab", TestLanguageLanguage.Instance.DataTypeTestConcept_stringValue_1.Key, "fab")
                .IsOptional()
                .OfType(linkTestConcept);
            var child = CreateNode(linkTestConcept, "child");

            SetChild(node, fabricated, child);
            Migrated = TryGetChild(node, fabricated, out var readBack) && ReferenceEquals(readBack, child);

            return new(true, inputRootNodes);
        }
    }
}
