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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required;

using System.Collections;

[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.EmptyArray_Reflective"/>
    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.EmptyUntypedList_Reflective"/>
    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new ArrayList();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.EmptyListMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.EmptySet_Reflective"/>
    [TestMethod]
    public void EmptySet_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new HashSet<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.EmptyListNonMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new List<string>();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    #endregion

    #region NullCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.NullArray_Reflective"/>
    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.NullUntypedList_Reflective"/>
    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new ArrayList() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.NullListMatchingType_Reflective"/>
    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.NullListNonMatchingType_Reflective"/>
    [TestMethod]
    public void NullListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new List<string>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.NullSet_Reflective"/>
    [TestMethod]
    public void NullSet_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var values = new HashSet<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
    }

    #endregion

    #region SingleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleArray_Reflective"/>
    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };

        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleUntypedArray_Reflective"/>
    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleUntypedList_Reflective"/>
    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleListMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleSet_Reflective"/>
    [TestMethod]
    public void SingleSet_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("s");
        var values = new HashSet<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newDataTypeTestConcept("c");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("c");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.SingleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var value = newLinkTestConcept("c");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
    }

    #endregion

}