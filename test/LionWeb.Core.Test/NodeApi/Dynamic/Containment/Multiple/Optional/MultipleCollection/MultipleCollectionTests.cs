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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional.MultipleCollection;

using System.Collections;

[TestClass]
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Array()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleArray_Reflective"/>
    [TestMethod]
    public void Array_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleListSubtype_Reflective"/>
    [TestMethod]
    public void Array_Constructor()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleUntypedArray_Reflective"/>
    [TestMethod]
    public void UntypedArray_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new object[] { valueA, valueB };
        parent.Set(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleUntypedList_Reflective"/>
    [TestMethod]
    public void UntypedList_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new ArrayList() { valueA, valueB };
        parent.Set(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleSet_Reflective"/>
    [TestMethod]
    public void Set_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Set(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode> { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleSingleEnumerable_Reflective"/>
    [TestMethod]
    public void SingleEnumerable_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode> { valueA, valueB };
        parent.Set(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void ListNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new List<DynamicNode>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_links, values));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void UntypedListNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new ArrayList() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_links, values));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.MultipleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void UntypedArrayNonMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new object[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(TestPartition_links, values));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Count() == 0);
    }

    [TestMethod]
    public void Result_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(TestPartition_links, values);
        var result = parent.Get(TestPartition_links);
        CollectionAssert.AreEqual(new List<INode>() { valueA, valueB }, (result as IEnumerable<INode>).ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.ResultUnmodifiable_Set"/>
    [TestMethod]
    public void ResultUnmodifiable_Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(TestPartition_links, values);
        var result = parent.Get(TestPartition_links);
        Assert.IsInstanceOfType<IReadOnlyList<INode>>(result);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.ResultUnmodifiable_Unset"/>
    [TestMethod]
    public void ResultUnmodifiable_Unset()
    {
        var parent = newTestPartition("g");
        var result = parent.Get(TestPartition_links);
        Assert.IsInstanceOfType<IReadOnlyList<INode>>(result);
    }
}