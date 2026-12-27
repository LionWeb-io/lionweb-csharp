// Copyright 2025 TRUMPF Laser SE and other contributors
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
using Languages.Generated.V2023_1.Shapes.M2;
using Languages.Generated.V2023_1.TestLanguage;
using M3;

[TestClass]
public class MigrationInstanceOfTests : MigrationTestsBase
{
    #region IsInstanceOf

    [TestMethod]
    public async Task IsInstanceOf_Direct()
    {
        var input = new Circle("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, []);
        var migration = new IsInstanceOfMigration(ShapesLanguage.Instance.Circle);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);
        Assert.IsTrue(migrated);
    }

    [TestMethod]
    public async Task IsInstanceOf_Incompatible()
    {
        var input = new Circle("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [ShapesLanguage.Instance]);
        var migration = new IsInstanceOfMigration(ShapesLanguage.Instance.Line);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);
        Assert.IsFalse(migrated);
    }

    [TestMethod]
    public async Task IsInstanceOf_Supertype()
    {
        var input = new Circle("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [ShapesLanguage.Instance]);
        var migration = new IsInstanceOfMigration(ShapesLanguage.Instance.IShape);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);
        Assert.IsTrue(migrated);
    }

    [TestMethod]
    public async Task IsInstanceOf_Supertype_NoLanguage()
    {
        var input = new Circle("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, []);
        var migration = new IsInstanceOfMigration(ShapesLanguage.Instance.IShape);

        migrator.RegisterMigration(migration);
        await Assert.ThrowsExactlyAsync<UnknownLookupException>(() =>
            migrator.MigrateAsync(inputStream, Stream.Null));
    }

    private class IsInstanceOfMigration(Classifier classifier) : MigrationBase<ShapesLanguage>(
        LanguageIdentity.FromLanguage(ShapesLanguage.Instance), ShapesLanguage.Instance)
    {
        public bool Migrated { get; private set; } = false;

        public override bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            !Migrated && base.IsApplicable(languageIdentities);

        protected override MigrationResult MigrateInternal(List<LenientNode> inputRootNodes)
        {
            Migrated = true;
            return new(IsInstanceOf(inputRootNodes.First(), classifier), inputRootNodes);
        }
    }

    #endregion

    #region AllInstancesOf

    [TestMethod]
    public async Task AllInstancesOf_Root()
    {
        var input = new Circle("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, []);
        var migration = new AllInstancesOfMigration(ShapesLanguage.Instance.Circle);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);
        Assert.IsTrue(migrated);
    }

    [TestMethod]
    public async Task AllInstancesOf_Child()
    {
        var input = new Circle("circle") { Center = new Coord("c") };
        MemoryStream inputStream = await Serialize([input, input.Center]);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, []);
        var migration = new AllInstancesOfMigration(ShapesLanguage.Instance.Coord);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);
        Assert.IsTrue(migrated);
    }

    [TestMethod]
    public async Task AllInstancesOf_None()
    {
        var input = new Circle("circle") { Center = new Coord("c") };
        MemoryStream inputStream = await Serialize([input, input.Center]);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [ShapesLanguage.Instance]);
        var migration = new AllInstancesOfMigration(ShapesLanguage.Instance.Line);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);
        Assert.IsFalse(migrated);
    }

    private class AllInstancesOfMigration(Classifier classifier) : MigrationBase<ShapesLanguage>(
        LanguageIdentity.FromLanguage(ShapesLanguage.Instance), ShapesLanguage.Instance)
    {
        public bool Migrated { get; private set; } = false;

        public override bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            !Migrated && base.IsApplicable(languageIdentities);

        protected override MigrationResult MigrateInternal(List<LenientNode> inputRootNodes)
        {
            Migrated = true;
            return new(AllInstancesOf(inputRootNodes, classifier).Any(), inputRootNodes);
        }
    }

    #endregion

    #region IsInstanceOf cache

    [TestMethod]
    public async Task IsInstanceOf_RepeatedCalls_Consistent()
    {
        var input = new LinkTestConcept("circle");
        MemoryStream inputStream = await Serialize(input);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [TestLanguageLanguage.Instance]);
        // LinkTestConcept implements builtIns INamed (TestLanguage has no custom interfaces); the generated
        // TestLanguage is v2023_1-based, so this is a cross-version request that lookups canonicalize to the
        // pipeline's builtIns singleton.
        var migration = new RepeatedIsInstanceOfMigration(LionWebVersions.v2023_1.BuiltIns.INamed);

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);

        Assert.IsTrue(migrated);
        Assert.AreEqual(3, migration.Results.Count);
        Assert.IsTrue(migration.Results.All(r => r));
    }

    private class RepeatedIsInstanceOfMigration(Classifier classifier) : MigrationBase<TestLanguageLanguage>(
        LanguageIdentity.FromLanguage(TestLanguageLanguage.Instance), TestLanguageLanguage.Instance)
    {
        public List<bool> Results { get; } = [];
        public bool Migrated { get; private set; }

        public override bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            !Migrated && base.IsApplicable(languageIdentities);

        protected override MigrationResult MigrateInternal(List<LenientNode> inputRootNodes)
        {
            Migrated = true;
            var node = inputRootNodes.First();
            for (var i = 0; i < 3; i++)
                Results.Add(IsInstanceOf(node, classifier));

            return new(true, inputRootNodes);
        }
    }

    #endregion

    #region AllInstancesOf by key

    [TestMethod]
    public async Task AllInstancesOfByKey_RootAndChild()
    {
        var circle = new LinkTestConcept("circle") { Name = "c" };
        var input = new TestPartition("partition") { Name = "p", Links = [circle] };
        MemoryStream inputStream = await Serialize([input, circle]);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [TestLanguageLanguage.Instance]);
        var migration = new AllInstancesOfByKeyMigration(
            new HashSet<string> { TestLanguageLanguage.Instance.TestPartition.Key, TestLanguageLanguage.Instance.LinkTestConcept.Key });

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);

        Assert.IsTrue(migrated);
        Assert.AreEqual(2, migration.Found.Count);
        CollectionAssert.AreEquivalent(
            new[] { TestLanguageLanguage.Instance.TestPartition.Key, TestLanguageLanguage.Instance.LinkTestConcept.Key },
            migration.Found.Select(n => n.GetClassifier().Key).ToArray());
    }

    [TestMethod]
    public async Task AllInstancesOfByKey_None()
    {
        var circle = new LinkTestConcept("circle") { Name = "c" };
        var input = new TestPartition("partition") { Name = "p", Links = [circle] };
        MemoryStream inputStream = await Serialize([input, circle]);

        var migrator = new ModelMigrator(LionWebVersions.v2024_1_Compatible, [TestLanguageLanguage.Instance]);
        var migration = new AllInstancesOfByKeyMigration(new HashSet<string> { TestLanguageLanguage.Instance.TestAnnotation.Key });

        migrator.RegisterMigration(migration);
        var migrated = await migrator.MigrateAsync(inputStream, Stream.Null);

        Assert.IsFalse(migrated);
        Assert.AreEqual(0, migration.Found.Count);
    }

    private class AllInstancesOfByKeyMigration(IReadOnlySet<string> classifierKeys) : MigrationBase<TestLanguageLanguage>(
        LanguageIdentity.FromLanguage(TestLanguageLanguage.Instance), TestLanguageLanguage.Instance)
    {
        public List<LenientNode> Found { get; } = [];
        public bool Migrated { get; private set; }

        public override bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            !Migrated && base.IsApplicable(languageIdentities);

        protected override MigrationResult MigrateInternal(List<LenientNode> inputRootNodes)
        {
            Migrated = true;
            Found.AddRange(AllInstancesOf(inputRootNodes, classifierKeys));
            return new(Found.Count > 0, inputRootNodes);
        }
    }

    #endregion
}