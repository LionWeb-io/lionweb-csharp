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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference;

using Core.Migration;
using M2;
using M3;
using System.Collections;

[TestClass]
public class VersionSpecificsTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.VersionSpecificsTests_Shapes.SingleArray_Reflective"/>
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void SingleArray_Reflective(Type versionIface)
    {
        var parent = newLinkTestConcept("g", versionIface);
        var value = newLinkTestConcept("s", versionIface);
        var values = new INode[] { value };
        parent.Set(LinkTestConcept_reference_0_n(versionIface), values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(LinkTestConcept_reference_0_n(versionIface)) as IEnumerable).Cast<INode>().Contains(value));
    }

    private static readonly Dictionary<LionWebVersions, DynamicLanguage> _languages = new();

    private static DynamicLanguage VersionedLang(Type versionIface)
    {
        var lionWebVersion = LionWebVersions.GetByInterface(versionIface);
        lock (_languages)
        {
            if (_languages.TryGetValue(lionWebVersion, out var result))
                return result;

            Language generated = lionWebVersion switch
            {
                IVersion2023_1 => Languages.Generated.V2023_1.TestLanguage.TestLanguageLanguage.Instance,
                IVersion2024_1 => Languages.Generated.V2024_1.TestLanguage.TestLanguageLanguage.Instance,
                IVersion2024_1_Compatible => Languages.Generated.V2024_1.TestLanguage.TestLanguageLanguage.Instance,
                var v => throw new UnsupportedVersionException(v)
            };
            result = new DynamicLanguageCloner(lionWebVersion).Clone(generated);
            _languages[lionWebVersion] = result;
            return result;
        }
    }

    private static Classifier VersionedLinkTestConcept(Type versionIface) =>
        VersionedLang(versionIface).ClassifierByKey(LinkTestConcept.Key);

    private INode newLinkTestConcept(string id, Type versionIface) =>
        VersionedLang(versionIface).GetFactory().CreateNode(id, VersionedLinkTestConcept(versionIface));

    private new Feature LinkTestConcept_reference_0_n(Type versionIface) =>
        VersionedLinkTestConcept(versionIface).FeatureByKey(DynamicTestLanguageTestsBase.LinkTestConcept_reference_0_n.Key);
}
