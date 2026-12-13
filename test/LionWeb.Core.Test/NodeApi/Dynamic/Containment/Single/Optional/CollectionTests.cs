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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Optional;

using System.Collections;

[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.EmptyArray_Reflective"/>
    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.EmptyUntypedList_Reflective"/>
    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new ArrayList();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.EmptyListMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.EmptySet_Reflective"/>
    [TestMethod]
    public void EmptySet_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new HashSet<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.EmptyListNonMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new List<string>();
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    #endregion

    #region NullCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.NullArray_Reflective"/>
    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.NullUntypedList_Reflective"/>
    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new ArrayList() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.NullListMatchingType_Reflective"/>
    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.NullListNonMatchingType_Reflective"/>
    [TestMethod]
    public void NullListNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new List<string>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.NullSet_Reflective"/>
    [TestMethod]
    public void NullSet_Reflective()
    {
        var parent = newTestPartition("g");
        var values = new HashSet<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
    }

    #endregion

    #region SingleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleArray_Reflective"/>
    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newDataTypeTestConcept("s");
        var values = new DynamicNode[] { value };

        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
        Assert.IsNull(parent.Get(TestPartition_data));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleUntypedArray_Reflective"/>
    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newDataTypeTestConcept("s");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
        Assert.IsNull(parent.Get(TestPartition_data));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleUntypedList_Reflective"/>
    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newDataTypeTestConcept("s");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
        Assert.IsNull(parent.Get(TestPartition_data));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleListMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newDataTypeTestConcept("s");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
        Assert.IsNull(parent.Get(TestPartition_data));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleSet_Reflective"/>
    [TestMethod]
    public void SingleSet_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newDataTypeTestConcept("s");
        var values = new HashSet<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(TestPartition_data, values));
        Assert.IsNull(parent.Get(TestPartition_data));
        Assert.IsNull(value.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newLinkTestConcept("c");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newLinkTestConcept("c");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_data, values));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.SingleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newLinkTestConcept("c");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_data, values));
    }

    #endregion
}