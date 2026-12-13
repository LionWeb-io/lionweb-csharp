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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Required;

using System.Collections;

[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    [TestMethod]
    public void EmptyArray()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyArray_Reflective"/>
    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    [TestMethod]
    public void Insert_EmptyArray()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(LinkTestConcept_reference_1_n, 0, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    [TestMethod]
    public void Remove_EmptyArray()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyUntypedList_Reflective"/>
    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new ArrayList();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyListSubtype_Reflective"/>
    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyListSubtype_Reflective"/>
    [TestMethod]
    public void EmptyListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptySet_Reflective"/>
    [TestMethod]
    public void EmptySet_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new HashSet<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyListNonMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<string>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.EmptyList_Reset_Reflective"/>
    [TestMethod]
    public void EmptyList_Reset_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("myId");
        parent.Add(LinkTestConcept_reference_1_n, [value]);
        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        CollectionAssert.AreEqual(new List<DynamicNode> { value }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    #endregion

    #region NullCollection

    [TestMethod]
    public void NullArray()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullArray_Reflective"/>
    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    [TestMethod]
    public void Insert_NullArray()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(LinkTestConcept_reference_1_n, 0, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    [TestMethod]
    public void Remove_NullArray()
    {
        var parent = newLinkTestConcept("cs");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullUntypedList_Reflective"/>
    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new ArrayList() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullListSubtype_Reflective"/>
    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullListSubtype_Reflective"/>
    [TestMethod]
    public void NullListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullListNonMatchingType_Reflective"/>
    [TestMethod]
    public void NullListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<string>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.NullSet_Reflective"/>
    [TestMethod]
    public void NullSet_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var values = new HashSet<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    #endregion

    #region SingleCollection

    [TestMethod]
    public void SingleArray()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };
        parent.Add(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleArray_Reflective"/>
    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleArray_Existing_Reflective"/>
    [TestMethod]
    public void SingleArray_Existing_Reflective()
    {
        var circle = newLinkTestConcept("cc");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(value.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { value }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Insert_SingleArray()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };
        parent.Insert(LinkTestConcept_reference_1_n, 0, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    #region Remove

    [TestMethod]
    public void SingleArray_Remove_Empty()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        var values = new DynamicNode[] { line };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, values));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    [TestMethod]
    public void SingleArray_Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { line });
        var values = new DynamicNode[] { line };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, values));
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { line, circle });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle, line });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, line, circleB });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    #endregion

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleUntypedArray_Reflective"/>
    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new object[] { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleUntypedList_Reflective"/>
    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new ArrayList() { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleListSubtype_Reflective"/>
    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new List<DynamicNode>() { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleListSubtype_Reflective"/>
    [TestMethod]
    public void SingleListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new List<DynamicNode>() { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleSet_Reflective"/>
    [TestMethod]
    public void SingleSet_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new HashSet<DynamicNode>() { value };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newDataTypeTestConcept("c");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newDataTypeTestConcept("c");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.SingleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var value = newDataTypeTestConcept("c");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    #endregion
}