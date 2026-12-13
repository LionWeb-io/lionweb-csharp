// Copyright 2024 TRUMPF Laser SE and other contributors
// 
// Licensed under the Apache License, Version 2.0 (the "License");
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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Property;

using Core.Migration;
using M2;
using M3;
using V2023_1 = Languages.Generated.V2023_1.TestLanguage;
using V2024_1 = Languages.Generated.V2024_1.TestLanguage;

[TestClass]
public class VersionSpecificsTests
{
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void String(Type versionIface)
    {
        var parent = newDataTypeTestConcept("od", versionIface);
        var value = "Hi";
        parent.Set(DataTypeTestConcept_stringValue_0_1(versionIface), value);
        Assert.AreEqual("Hi", parent.Get(DataTypeTestConcept_stringValue_0_1(versionIface)));
    }

    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Integer(Type versionIface)
    {
        var parent = newDataTypeTestConcept("od", versionIface);
        var value = 10;
        parent.Set(DataTypeTestConcept_integerValue_1(versionIface), value);
        Assert.AreEqual(10, parent.Get(DataTypeTestConcept_integerValue_1(versionIface)));
    }

    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Boolean(Type versionIface)
    {
        var parent = newDataTypeTestConcept("od", versionIface);
        var value = true;
        parent.Set(DataTypeTestConcept_booleanValue_0_1(versionIface), value);
        Assert.AreEqual(true, parent.Get(DataTypeTestConcept_booleanValue_0_1(versionIface)));
    }

    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Enum(Type versionIface)
    {
        var parent = newDataTypeTestConcept("od", versionIface);
        var value = TestEnumeration_literal1(versionIface);
        parent.Set(DataTypeTestConcept_enumValue_0_1(versionIface), value);
        Assert.AreEqual(TestEnumeration_literal1(versionIface), parent.Get(DataTypeTestConcept_enumValue_0_1(versionIface)));
    }

    private static readonly Dictionary<LionWebVersions, DynamicLanguage> _languages = new();

    /// Dynamic clone of the generated <c>TestLanguage</c> matching <paramref name="versionIface"/>.
    private static DynamicLanguage Lang(Type versionIface)
    {
        var lionWebVersion = LionWebVersions.GetByInterface(versionIface);
        lock (_languages)
        {
            if (_languages.TryGetValue(lionWebVersion, out var result))
                return result;

            Language generated = lionWebVersion switch
            {
                IVersion2023_1 => V2023_1.TestLanguageLanguage.Instance,
                IVersion2024_1 => V2024_1.TestLanguageLanguage.Instance,
                IVersion2024_1_Compatible => V2024_1.TestLanguageLanguage.Instance,
                var v => throw new UnsupportedVersionException(v)
            };

            result = new DynamicLanguageCloner(lionWebVersion).Clone(generated);
            _languages[lionWebVersion] = result;
            return result;
        }
    }

    private static Classifier DataTypeTestConcept(Type versionIface) =>
        Lang(versionIface).ClassifierByKey(V2024_1.TestLanguageLanguage.Instance.DataTypeTestConcept.Key);

    private static Feature DataTypeTestConceptFeature(Type versionIface, string key) =>
        DataTypeTestConcept(versionIface).FeatureByKey(key);

    private INode newDataTypeTestConcept(string id, Type versionIface) =>
        Lang(versionIface).GetFactory().CreateNode(id, DataTypeTestConcept(versionIface));

    private Feature DataTypeTestConcept_stringValue_0_1(Type versionIface) =>
        DataTypeTestConceptFeature(versionIface, V2024_1.TestLanguageLanguage.Instance.DataTypeTestConcept_stringValue_0_1.Key);

    private Feature DataTypeTestConcept_booleanValue_0_1(Type versionIface) =>
        DataTypeTestConceptFeature(versionIface, V2024_1.TestLanguageLanguage.Instance.DataTypeTestConcept_booleanValue_0_1.Key);

    private Feature DataTypeTestConcept_integerValue_1(Type versionIface) =>
        DataTypeTestConceptFeature(versionIface, V2024_1.TestLanguageLanguage.Instance.DataTypeTestConcept_integerValue_1.Key);

    private Feature DataTypeTestConcept_enumValue_0_1(Type versionIface) =>
        DataTypeTestConceptFeature(versionIface, V2024_1.TestLanguageLanguage.Instance.DataTypeTestConcept_enumValue_0_1.Key);

    private object? TestEnumeration_literal1(Type versionIface)
    {
        var enumeration = Lang(versionIface).Enumerations()
            .Single(e => e.Key == V2024_1.TestLanguageLanguage.Instance.TestEnumeration.Key);
        var literal = enumeration.Literals
            .Single(l => l.Key == V2024_1.TestLanguageLanguage.Instance.TestEnumeration_literal1.Key);
        return Lang(versionIface).GetFactory().GetEnumerationLiteral(literal);
    }
}
