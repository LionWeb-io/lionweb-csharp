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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment;

using Core.Migration;
using M2;
using M3;
using Generated2023 = Languages.Generated.V2023_1.TestLanguage;
using Generated2024 = Languages.Generated.V2024_1.TestLanguage;

[TestClass]
public class VersionSpecificsTests
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.VersionSpecificsTests_Shapes.Single_Add"/>
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Single_Add(Type versionIface)
    {
        var parent = newLinkTestConcept("g", versionIface);
        var bom = newAnnotation("myId", versionIface);
        parent.AddAnnotations([bom]);
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.VersionSpecificsTests_Shapes.Single_Insert_Empty"/>
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Single_Insert_Empty(Type versionIface)
    {
        var parent = newLinkTestConcept("g", versionIface);
        var bom = newAnnotation("myId", versionIface);
        parent.InsertAnnotations(0, [bom]);
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.VersionSpecificsTests_Shapes.Single_Insert_One_Before"/>
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Single_Insert_One_Before(Type versionIface)
    {
        var doc = newDataTypeTestConcept("cId", versionIface);
        var parent = newLinkTestConcept("g", versionIface);
        parent.AddAnnotations([doc]);
        var bom = newAnnotation("myId", versionIface);
        parent.InsertAnnotations(0, [bom]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
        CollectionAssert.AreEqual(new List<INode> { bom, doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.VersionSpecificsTests_Shapes.Single_Remove_Only"/>
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void Single_Remove_Only(Type versionIface)
    {
        var bom = newAnnotation("myId", versionIface);
        var parent = newLinkTestConcept("g", versionIface);
        parent.AddAnnotations([bom]);
        parent.RemoveAnnotations([bom]);
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.VersionSpecificsTests_Shapes.SingleArray_Reflective"/>
    [TestMethod]
    [DataRow(typeof(IVersion2023_1))]
    [DataRow(typeof(IVersion2024_1))]
    [DataRow(typeof(IVersion2024_1_Compatible))]
    public void SingleArray_Reflective(Type versionIface)
    {
        var parent = newTestPartition("g", versionIface);
        var value = newLinkTestConcept("s", versionIface);
        var values = new INode[] { value };
        parent.Set(TestPartition_links(versionIface), values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(TestPartition_links(versionIface)) as IEnumerable<IReadableNode>).Contains(value));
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
                IVersion2023_1 => Generated2023.TestLanguageLanguage.Instance,
                IVersion2024_1 => Generated2024.TestLanguageLanguage.Instance,
                IVersion2024_1_Compatible => Generated2024.TestLanguageLanguage.Instance,
                var v => throw new UnsupportedVersionException(v)
            };
            result = new DynamicLanguageCloner(lionWebVersion).Clone(generated);
            _languages[lionWebVersion] = result;
            return result;
        }
    }

    private static Classifier GetClassifier(Type versionIface, string key) =>
        Lang(versionIface).ClassifierByKey(key);

    private static INode Create(string id, Type versionIface, string classifierKey) =>
        Lang(versionIface).GetFactory().CreateNode(id, GetClassifier(versionIface, classifierKey));

    private INode newLinkTestConcept(string id, Type versionIface) =>
        Create(id, versionIface, Generated2024.TestLanguageLanguage.Instance.LinkTestConcept.Key);

    private INode newAnnotation(string id, Type versionIface) =>
        Create(id, versionIface, Generated2024.TestLanguageLanguage.Instance.TestAnnotation.Key);

    private INode newDataTypeTestConcept(string id, Type versionIface) =>
        Create(id, versionIface, Generated2024.TestLanguageLanguage.Instance.TestAnnotation.Key);

    private INode newTestPartition(string id, Type versionIface) =>
        Create(id, versionIface, Generated2024.TestLanguageLanguage.Instance.TestPartition.Key);

    private Feature TestPartition_links(Type versionIface) =>
        GetClassifier(versionIface, Generated2024.TestLanguageLanguage.Instance.TestPartition.Key)
            .FeatureByKey(Generated2024.TestLanguageLanguage.Instance.TestPartition_links.Key);
}
