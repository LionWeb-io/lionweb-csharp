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

using System.Collections;

[TestClass]
public class MultipleOptionalTests_Shapes : DynamicNodeTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.SingleTests.Reflective"/>
    [TestMethod]
    public void Single_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var line = newLine("myId");
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(ReferenceGeometry_shapes, line));
        Assert.IsNull(line.GetParent());
        Assert.IsFalse((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(line));
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.NullTests.Reflective"/>
    [TestMethod]
    public void Null_Reflective()
    {
        var parent = newReferenceGeometry("g");
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(ReferenceGeometry_shapes, null));
    }

    #endregion

    #region EmptyCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyArray_Reflective"/>
    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new DynamicNode[0];
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyUntypedList_Reflective"/>
    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new ArrayList();
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyListSubtype_Reflective"/>
    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new List<DynamicNode>();
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyListSubtype_Reflective"/>
    [TestMethod]
    public void EmptyListSubtype_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new List<DynamicNode>();
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptySet_Reflective"/>
    [TestMethod]
    public void EmptySet_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new HashSet<DynamicNode>();
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyListNonMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new List<string>();
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.EmptyList_Reset_Reflective"/>
    [TestMethod]
    public void EmptyList_Reset_Reflective()
    {
        var parent = newReferenceGeometry("g");
        parent.Set(ReferenceGeometry_shapes, new List<DynamicNode> { newLine("myId") });
        var values = new List<DynamicNode>();
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    #endregion

    #region NullCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullArray_Reflective"/>
    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullUntypedList_Reflective"/>
    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new ArrayList() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullListSubtype_Reflective"/>
    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullListSubtype_Reflective"/>
    [TestMethod]
    public void NullListSubtype_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullListNonMatchingType_Reflective"/>
    [TestMethod]
    public void NullListNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new List<string>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.NullSet_Reflective"/>
    [TestMethod]
    public void NullSet_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var values = new HashSet<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    #endregion

    #region SingleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleArray_Reflective"/>
    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newLine("s");
        var values = new DynamicNode[] { value };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleUntypedArray_Reflective"/>
    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newLine("s");
        var values = new object[] { value };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleUntypedList_Reflective"/>
    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newLine("s");
        var values = new ArrayList() { value };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleListSubtype_Reflective"/>
    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newLine("s");
        var values = new List<DynamicNode>() { value };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleListSubtype_Reflective"/>
    [TestMethod]
    public void SingleListSubtype_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newLine("s");
        var values = new List<DynamicNode>() { value };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleSet_Reflective"/>
    [TestMethod]
    public void SingleSet_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newLine("s");
        var values = new HashSet<DynamicNode>() { value };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newCoord("c");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newCoord("c");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.CollectionTests.SingleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var value = newCoord("c");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    #endregion

    #region MultipleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.Array_Reflective"/>
    [TestMethod]
    public void MultipleArray_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.UntypedArray_Reflective"/>
    [TestMethod]
    public void MultipleUntypedArray_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new object[] { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.UntypedList_Reflective"/>
    [TestMethod]
    public void MultipleUntypedList_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new ArrayList() { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ListSubtype_Reflective"/>
    [TestMethod]
    public void MultipleListMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ListSubtype_Reflective"/>
    [TestMethod]
    public void MultipleListSubtype_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.Set_Reflective"/>
    [TestMethod]
    public void MultipleSet_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.SingleEnumerable_Reflective"/>
    [TestMethod]
    public void MultipleSingleEnumerable_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new SingleEnumerable<DynamicNode>() { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ListNonMatchingType_Reflective"/>
    [TestMethod]
    public void MultipleListNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newCoord("cA");
        var valueB = newCoord("cB");
        var values = new List<DynamicNode>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.UntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void MultipleUntypedListNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newCoord("cA");
        var valueB = newCoord("cB");
        var values = new ArrayList() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.UntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void MultipleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newCoord("cA");
        var valueB = newCoord("cB");
        var values = new object[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(ReferenceGeometry_shapes, values));
        Assert.IsTrue((parent.Get(ReferenceGeometry_shapes) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ResultUnmodifiable_Set"/>
    [TestMethod]
    public void ResultUnmodifiable_Set()
    {
        var parent = newReferenceGeometry("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(ReferenceGeometry_shapes, values);
        var result = parent.Get(ReferenceGeometry_shapes);
        Assert.IsInstanceOfType<IReadOnlyList<INode>>(result);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.MultipleCollection.MultipleCollectionTests.ResultUnmodifiable_Unset"/>
    [TestMethod]
    public void ResultUnmodifiable_Unset()
    {
        var parent = newReferenceGeometry("g");
        var result = parent.Get(ReferenceGeometry_shapes);
        Assert.IsInstanceOfType<IReadOnlyList<INode>>(result);
    }

    #endregion
}