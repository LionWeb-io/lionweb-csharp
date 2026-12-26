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

/// Regression tests for builtIns canonicalization in migration lookups.
/// Inside the migration pipeline, all builtIns references point to the <see cref="LionWebVersions.BuiltIns"/>
/// singleton of the migrator's LionWebVersion: <see cref="DynamicLanguageCloner"/> resolves builtIns references
/// to it, and <see cref="MigrationDeserializerHandler"/> fabricates with it. Lookups for builtIns identities must
/// return that same canonical object to preserve the one-object-per-(key+version)-identity invariant --
/// otherwise <see cref="MigrationHelperBase.IsInstanceOf"/> against builtIns interfaces threw
/// <see cref="UnknownLookupException"/> (no known builtIns language) or yielded false negatives
/// (dynamic clone != referenced singleton).
[TestClass]
public class MigrationBuiltInsLookupTests : MigrationTestsBase
{
    private static readonly LionWebVersions _lv = LionWebVersions.v2024_1_Compatible;

    [TestMethod]
    public async Task Lookup_BuiltInsInterface_NoBuiltInsRegistered_ReturnsCanonicalSingleton()
    {
        // Pre-fix: LookupAsDestination threw UnknownLookupException (builtIns identity not resolvable).
        var (migrator, migration) = CreateMigrator(_lv, [TestLanguageLanguage.Instance], _lv.BuiltIns.INamed);

        await migrator.MigrateAsync(await Serialize(new LinkTestConcept("circle") { Name = "c" }), Stream.Null);

        Assert.AreSame(_lv.BuiltIns.INamed, migration.LookedUpAsDestination);
        Assert.AreSame(_lv.BuiltIns.INamed, migration.LookedUpAsOrigin);
        Assert.AreSame(_lv.BuiltIns.INamed, migration.LookedUpAsOriginOrDestination);
    }

    [TestMethod]
    public async Task IsInstanceOf_BuiltInsInterface_NoBuiltInsRegistered_True()
    {
        // Pre-fix: threw UnknownLookupException.
        var (migrator, migration) = CreateMigrator(_lv, [TestLanguageLanguage.Instance], _lv.BuiltIns.INamed);

        await migrator.MigrateAsync(await Serialize(new LinkTestConcept("circle") { Name = "c" }), Stream.Null);

        Assert.IsTrue(migration.IsInstanceOfLink);
    }

    [TestMethod]
    public async Task IsInstanceOf_BuiltInsInterface_NoBuiltInsRegistered_V2023_1_True()
    {
        // Pre-fix: threw UnknownLookupException (v2023_1 pipeline configuration).
        var lv = LionWebVersions.v2023_1;
        var (migrator, migration) = CreateMigrator(lv, [TestLanguageLanguage.Instance], lv.BuiltIns.INamed);

        await migrator.MigrateAsync(await Serialize(new LinkTestConcept("circle") { Name = "c" }), Stream.Null);

        Assert.AreSame(lv.BuiltIns.INamed, migration.LookedUpAsDestination);
        Assert.IsTrue(migration.IsInstanceOfLink);
    }

    [TestMethod]
    public async Task Lookup_And_IsInstanceOf_BuiltInsInterface_BuiltInsRegistered_CanonicalAndTrue()
    {
        // Pre-fix: lookup returned the non-canonical dynamic clone and IsInstanceOf was a false negative.
        var lv = LionWebVersions.v2023_1;
        var (migrator, migration) = CreateMigrator(lv, [TestLanguageLanguage.Instance, lv.BuiltIns], lv.BuiltIns.INamed);

        await migrator.MigrateAsync(await Serialize(new LinkTestConcept("circle") { Name = "c" }), Stream.Null);

        Assert.AreSame(lv.BuiltIns.INamed, migration.LookedUpAsDestination);
        Assert.IsTrue(migration.IsInstanceOfLink);
    }

    [TestMethod]
    public async Task IsInstanceOf_BuiltInsInterface_CrossVersionRequest_CanonicalizesToPipelineSingleton()
    {
        // The generated TestLanguage is v2023_1-based, so its concepts' Implements lists reference the
        // v2023_1 builtIns singleton, while this pipeline runs v2024_1_Compatible. A lookup requested with
        // the v2023_1 builtIns object must canonicalize to the pipeline's singleton (same key, pipeline version).
        var (migrator, migration) = CreateMigrator(_lv, [TestLanguageLanguage.Instance],
            LionWebVersions.v2023_1.BuiltIns.INamed);

        await migrator.MigrateAsync(await Serialize(new LinkTestConcept("circle") { Name = "c" }), Stream.Null);

        Assert.AreSame(_lv.BuiltIns.INamed, migration.LookedUpAsDestination);
        Assert.IsTrue(migration.IsInstanceOfLink);
    }

    [TestMethod]
    public async Task IsInstanceOf_NodeNotImplementingINamed_RemainsFalse()
    {
        // Negative control: DataTypeTestConcept implements no interface, so IsInstanceOf against INamed must
        // stay false -- before and after the fix. (BuiltIns registered so the pre-fix code path doesn't throw.)
        var lv = LionWebVersions.v2023_1;
        var (migrator, migration) = CreateMigrator(lv, [TestLanguageLanguage.Instance, lv.BuiltIns], lv.BuiltIns.INamed);

        var circle = new LinkTestConcept("circle") { Name = "c" };
        var data = new DataTypeTestConcept("data");
        await migrator.MigrateAsync(await Serialize([circle, data]), Stream.Null);

        Assert.IsTrue(migration.IsInstanceOfLink);
        Assert.IsFalse(migration.IsInstanceOfData);
    }

    [TestMethod]
    public async Task IsInstanceOf_ConceptClassifier_Control()
    {
        // Control: concept-classifier IsInstanceOf worked before the fix and must keep working.
        var (migrator, migration) = CreateMigrator(_lv, [TestLanguageLanguage.Instance],
            TestLanguageLanguage.Instance.LinkTestConcept);

        var circle = new LinkTestConcept("circle") { Name = "c" };
        var data = new DataTypeTestConcept("data");
        await migrator.MigrateAsync(await Serialize([circle, data]), Stream.Null);

        Assert.IsTrue(migration.IsInstanceOfLink);
        Assert.IsFalse(migration.IsInstanceOfData);
    }

    private (ModelMigrator migrator, LookupProbeMigration migration) CreateMigrator(
        LionWebVersions lionWebVersion, Language[] languages, Classifier classifier)
    {
        var destination = DynamicClone(lionWebVersion, TestLanguageLanguage.Instance);
        destination.Version = "v2";
        var migrator = new ModelMigrator(lionWebVersion, languages);
        var migration = new LookupProbeMigration(
            LanguageIdentity.FromLanguage(TestLanguageLanguage.Instance), destination, classifier);
        migrator.RegisterMigration(migration);
        return (migrator, migration);
    }

    private class LookupProbeMigration(
        LanguageIdentity originLanguage,
        Language destinationLanguage,
        Classifier classifier) : MigrationHelperBase(originLanguage, destinationLanguage), IMigration
    {
        public Classifier? LookedUpAsDestination { get; private set; }
        public Classifier? LookedUpAsOrigin { get; private set; }
        public Classifier? LookedUpAsOriginOrDestination { get; private set; }
        public bool? IsInstanceOfLink { get; private set; }
        public bool? IsInstanceOfData { get; private set; }
        public bool Migrated { get; private set; }

        public override int Priority
        {
            get => IMigration.DefaultPriority;
            init => throw new NotImplementedException();
        }

        public override void Initialize(ILanguageRegistry languageRegistry) =>
            LanguageRegistry = languageRegistry;

        public override bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
            !Migrated && languageIdentities.Contains(OriginLanguageIdentity);

        public override MigrationResult Migrate(List<LenientNode> inputRootNodes)
        {
            Migrated = true;
            LookedUpAsDestination = LookupAsDestination(classifier);
            LookedUpAsOrigin = LookupAsOrigin(classifier);
            LookedUpAsOriginOrDestination = LookupAsOriginOrDestination(classifier);

            var link = inputRootNodes.Descendants()
                .First(n => n.GetClassifier().Key == TestLanguageLanguage.Instance.LinkTestConcept.Key);
            IsInstanceOfLink = IsInstanceOf(link, classifier);

            var data = inputRootNodes.Descendants()
                .FirstOrDefault(n => n.GetClassifier().Key == TestLanguageLanguage.Instance.DataTypeTestConcept.Key);
            if (data != null)
                IsInstanceOfData = IsInstanceOf(data, classifier);

            return new MigrationResult(true, inputRootNodes);
        }
    }
}