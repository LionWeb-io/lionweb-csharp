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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required.RawApi;

using System.Collections;

[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new DynamicNode[0];
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new ArrayList();
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new List<INode>();
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    #endregion

    #region NullCollection

    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new DynamicNode[] { null };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new ArrayList() { null };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new List<INode>() { null };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    #endregion

    #region SingleCollection

    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };

        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new object[] { value };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new ArrayList() { value };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new List<INode>() { value };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("c");
        var values = new ArrayList() { value };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("c");
        var values = new object[] { value };
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
    }

    #endregion
}