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

using System.Collections;

[TestClass]
public class MultipleRequiredTests_Shapes : DynamicNodeTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.SingleTests.Reflective"/>
    [TestMethod]
    public void Single_Reflective()
    {
        var parent = newCompositeShape("cs");
        var line = newLine("myId");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(CompositeShape_parts, line));
        Assert.AreSame(null, line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(line));
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.NullTests.Reflective"/>
    [TestMethod]
    public void Null_Reflective()
    {
        var parent = newCompositeShape("cs");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(CompositeShape_parts, null));
    }

    #endregion

    #region EmptyCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptyArray_Reflective"/>
    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(
            () => (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptyUntypedList_Reflective"/>
    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new ArrayList();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(
            () => (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptyListMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(
            () => (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptyListSubtype_Reflective"/>
    [TestMethod]
    public void EmptyListSubtype_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new List<INode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(
            () => (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptySet_Reflective"/>
    [TestMethod]
    public void EmptySet_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new HashSet<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(
            () => (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptyListNonMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new List<string>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(
            () => (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.EmptyList_Reset_Reflective"/>
    [TestMethod]
    public void EmptyList_Reset_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newCircle("myId");
        parent.Set(CompositeShape_parts, new List<DynamicNode> { value });
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        CollectionAssert.AreEqual(new List<DynamicNode> { value },
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).ToList());
    }

    #endregion

    #region NullCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.NullArray_Reflective"/>
    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.NullUntypedList_Reflective"/>
    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new ArrayList() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.NullListMatchingType_Reflective"/>
    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.NullListSubtype_Reflective"/>
    [TestMethod]
    public void NullListSubtype_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new List<INode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.NullListNonMatchingType_Reflective"/>
    [TestMethod]
    public void NullListNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new List<string>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.NullSet_Reflective"/>
    [TestMethod]
    public void NullSet_Reflective()
    {
        var parent = newCompositeShape("cs");
        var values = new HashSet<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    #endregion

    #region SingleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleArray_Reflective"/>
    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newLine("s");
        var values = new DynamicNode[] { value };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleArray_Existing_Reflective"/>
    [TestMethod]
    public void SingleArray_Existing_Reflective()
    {
        var circle = newCircle("cc");
        var parent = newCompositeShape("g");
        parent.Set(CompositeShape_parts, new DynamicNode[] { circle });
        var value = newLine("s");
        var values = new DynamicNode[] { value };
        parent.Set(CompositeShape_parts, values);
        Assert.IsNull(circle.GetParent());
        Assert.AreSame(parent, value.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { value },
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleUntypedArray_Reflective"/>
    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newLine("s");
        var values = new object[] { value };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleUntypedList_Reflective"/>
    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newLine("s");
        var values = new ArrayList() { value };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleListMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newLine("s");
        var values = new List<DynamicNode>() { value };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleListSubtype_Reflective"/>
    [TestMethod]
    public void SingleListSubtype_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newLine("s");
        var values = new List<INode>() { value };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleSet_Reflective"/>
    [TestMethod]
    public void SingleSet_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newLine("s");
        var values = new HashSet<DynamicNode>() { value };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = "c";
        var values = new List<string>() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newCoord("c");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.CollectionTests.SingleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var value = newCoord("c");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    #endregion

    #region MultipleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.Array_Reflective"/>
    [TestMethod]
    public void MultipleArray_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.UntypedArray_Reflective"/>
    [TestMethod]
    public void MultipleUntypedArray_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new object[] { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.UntypedList_Reflective"/>
    [TestMethod]
    public void MultipleUntypedList_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new ArrayList() { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.ListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.ListSubtype_Reflective"/>
    [TestMethod]
    public void MultipleListMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.ListSubtype_Reflective"/>
    [TestMethod]
    public void MultipleListSubtype_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new List<INode>() { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.Set_Reflective"/>
    [TestMethod]
    public void MultipleSet_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.SingleEnumerable_Reflective"/>
    [TestMethod]
    public void MultipleSingleEnumerable_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new SingleEnumerable<DynamicNode>() { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue((parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.ListNonMatchingType_Reflective"/>
    [TestMethod]
    public void MultipleListNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = "cA";
        var valueB = "cB";
        var values = new List<string>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.UntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void MultipleUntypedListNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newCoord("cA");
        var valueB = newCoord("cB");
        var values = new ArrayList() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.UntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void MultipleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newCompositeShape("cs");
        var valueA = newCoord("cA");
        var valueB = newCoord("cB");
        var values = new object[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(CompositeShape_parts, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() =>
            (parent.Get(CompositeShape_parts) as IEnumerable<IReadableNode>).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.ResultUnmodifiable_Set"/>
    [TestMethod]
    public void ResultUnmodifiable_Set()
    {
        var parent = newCompositeShape("g");
        var valueA = newLine("sA");
        var valueB = newLine("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(CompositeShape_parts, values);
        var result = parent.Get(CompositeShape_parts);
        Assert.IsInstanceOfType<IReadOnlyList<INode>>(result);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection.CollectionTests.ResultUnmodifiable_Unset"/>
    [TestMethod]
    public void ResultUnmodifiable_Unset()
    {
        var parent = newCompositeShape("g");
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(CompositeShape_parts));
    }

    #endregion
}