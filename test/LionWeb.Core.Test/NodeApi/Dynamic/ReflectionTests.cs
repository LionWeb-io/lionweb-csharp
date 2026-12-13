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

namespace LionWeb.Core.Test.NodeApi.Dynamic;

using Core.Utilities;
using M2;
using M3;

[TestClass]
public class ReflectionTests : DynamicTestLanguageTestsBase
{
    private static readonly IBuiltInsLanguage _builtIns = LionWebVersions.Current.BuiltIns;

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ReflectionTests_Shapes.GetClassifier"/>
    [TestMethod]
    public void GetClassifier()
    {
        var node = newLinkTestConcept("id");
        Assert.AreEqual(LinkTestConcept, node.GetClassifier(), new LanguageEntityIdentityComparer());
    }

    #region inherited

    #region property

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ReflectionTests_Shapes.SetGetInheritedProperty"/>
    [TestMethod]
    public void GetInheritedProperty()
    {
        var node = newLinkTestConcept("id");
        node.Set(_builtIns.INamed_name, "hi");
        Assert.AreEqual("hi", node.Get(_builtIns.INamed_name));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ReflectionTests_Shapes.GetInheritedProperty_Unset"/>
    [TestMethod]
    public void GetInheritedProperty_Unset()
    {
        var node = newLinkTestConcept("id");
        Assert.ThrowsExactly<UnsetFeatureException>(() => node.Get(_builtIns.INamed_name));
    }

    #endregion

    #region containment

    [TestMethod]
    public void GetInheritedContainment()
    {
        var child = newLinkTestConcept("c");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_1, child);
        Assert.AreSame(child, parent.Get(LinkTestConcept_containment_0_1));
    }

    [TestMethod]
    public void GetInheritedContainment_Unset()
    {
        var parent = newLinkTestConcept("id");
        Assert.AreSame(null, parent.Get(LinkTestConcept_containment_0_1));
    }

    [TestMethod]
    public void InheritedContainment_DetachChild()
    {
        var child = newLinkTestConcept("c");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_1, child);
        child.DetachFromParent();
        Assert.IsNull(child.GetParent());
        Assert.IsNull(parent.Get(LinkTestConcept_containment_0_1));
    }

    [TestMethod]
    public void InheritedContainment_GetContainmentOf()
    {
        var child = newLinkTestConcept("c");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_1, child);
        Assert.AreEqual(LinkTestConcept_containment_0_1, parent.GetContainmentOf(child));
    }

    [TestMethod]
    public void InheritedContainment_CollectAllSetFeatures()
    {
        var child = newLinkTestConcept("c");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_1, child);
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_containment_0_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #endregion
}
