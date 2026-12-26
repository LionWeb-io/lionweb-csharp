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
using System.Text;

[TestClass]
public class MigrationHelperBaseTests : MigrationTestsBase
{
    [TestMethod]
    public async Task StandaloneMigration_UsesToolkitWithoutRetag()
    {
        var circle = new LinkTestConcept("circle") { Name = "c" };
        var input = new TestPartition("partition") { Name = "p", Links = [circle] };
        MemoryStream inputStream = await Serialize([input, circle]);

        var destination = DynamicClone(LionWebVersions.v2023_1, TestLanguageLanguage.Instance);
        destination.Version = "v2";

        var migrator = new ModelMigrator(LionWebVersions.v2023_1, [TestLanguageLanguage.Instance]);
        var migration = new StandaloneToolkitMigration(
            LanguageIdentity.FromLanguage(TestLanguageLanguage.Instance), destination);
        migrator.RegisterMigration(migration);

        var outputStream = new MemoryStream();
        var migrated = await migrator.MigrateAsync(inputStream, outputStream);

        Assert.IsTrue(migrated);
        Assert.IsTrue(migration.Migrated);
        Assert.IsTrue(migration.IsShape);
        Assert.AreEqual(1, migration.KeyBasedCircleCount);
        Assert.IsTrue(migration.TryGetChildSucceeded);
        Assert.IsTrue(migration.TryGetPropertySucceeded);

        // A plain IMigration must not register the destination language or retag nodes:
        // MigrationBase<TDestinationLanguage> would do both via RegisterDestinationLanguage/retag.
        Assert.IsFalse(migrator.KnownLanguages.Any(l => l.Version == "v2"));

        var json = Encoding.UTF8.GetString(outputStream.ToArray());
        StringAssert.Contains(json, $"\"version\":\"{TestLanguageLanguage.Instance.Version}\"");
        Assert.IsFalse(json.Contains("\"version\":\"v2\""));

        var result = await Deserialize(outputStream, TestLanguageLanguage.Instance);
        var partition = result.OfType<TestPartition>().First();
        Assert.AreEqual("p", partition.Name);
        var migratedCircle = partition.Links.First();
        Assert.AreEqual("c", migratedCircle.Name);
        var migratedCoord = migratedCircle.Containment_0_1;
        Assert.IsNotNull(migratedCoord);
        Assert.AreEqual("migratedCoord", migratedCoord.GetId());
        var data = partition.Data;
        Assert.IsNotNull(data);
        Assert.AreEqual(1, data.IntegerValue_1);
        Assert.AreEqual("two", data.StringValue_1);
        Assert.IsTrue(data.BooleanValue_1);
    }

    /// Plain <see cref="IMigration"/> that uses <see cref="MigrationHelperBase"/>'s toolkit standalone,
    /// without <see cref="MigrationBase{TDestinationLanguage}"/>'s language retagging and
    /// destination language registration.
    private class StandaloneToolkitMigration(LanguageIdentity originLanguage, Language destinationLanguage)
        : MigrationHelperBase(originLanguage, destinationLanguage), IMigration
    {
        public bool Migrated { get; private set; }
        public bool IsShape { get; private set; }
        public int KeyBasedCircleCount { get; private set; }
        public bool TryGetChildSucceeded { get; private set; }
        public bool TryGetPropertySucceeded { get; private set; }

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
            ResetInstanceOfCache();

            var linkClassifier = LookupAsDestination<Classifier>(TestLanguageLanguage.Instance.LinkTestConcept);
            var circle = AllInstancesOf(inputRootNodes, linkClassifier).First();

            // LinkTestConcept implements builtIns INamed (TestLanguage has no custom interfaces).
            IsShape = IsInstanceOf(circle, LookupAsDestination<Classifier>(LionWebVersions.v2023_1.BuiltIns.INamed));
            KeyBasedCircleCount = AllInstancesOf(inputRootNodes, new HashSet<string> { linkClassifier.Key }).Count();

            var coord = CreateNode(LookupAsDestination<Classifier>(TestLanguageLanguage.Instance.LinkTestConcept),
                "migratedCoord");
            SetChild(circle, TestLanguageLanguage.Instance.LinkTestConcept_containment_0_1, coord);

            TryGetChildSucceeded = TryGetChild(circle, TestLanguageLanguage.Instance.LinkTestConcept_containment_0_1,
                out var child) && ReferenceEquals(child, coord);

            // LinkTestConcept has no properties, so the property assertions live on a DataTypeTestConcept node,
            // attached via TestPartition_data (the only containment accepting DataTypeTestConcept).
            var data = CreateNode(LookupAsDestination<Classifier>(TestLanguageLanguage.Instance.DataTypeTestConcept),
                "migratedData");
            SetProperty(data, TestLanguageLanguage.Instance.DataTypeTestConcept_integerValue_1, 1);
            SetProperty(data, TestLanguageLanguage.Instance.DataTypeTestConcept_stringValue_1, "two");
            SetProperty(data, TestLanguageLanguage.Instance.DataTypeTestConcept_booleanValue_1, true);

            TryGetPropertySucceeded = TryGetProperty(data, TestLanguageLanguage.Instance.DataTypeTestConcept_integerValue_1,
                out var i) && Equals(i, 1);

            var partition = AllInstancesOf(inputRootNodes,
                LookupAsDestination<Classifier>(TestLanguageLanguage.Instance.TestPartition)).First();
            SetChild(partition, TestLanguageLanguage.Instance.TestPartition_data, data);

            return new MigrationResult(true, inputRootNodes);
        }
    }
}