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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Required.MultipleCollection;

using System.Collections;

[TestClass]
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Array()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Add(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleArray_Reflective"/>
    [TestMethod]
    public void Array_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleUntypedArray_Reflective"/>
    [TestMethod]
    public void UntypedArray_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new object[] { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleUntypedList_Reflective"/>
    [TestMethod]
    public void UntypedList_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new ArrayList() { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleListSubtype_Reflective"/>
    [TestMethod]
    public void ListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleListMatchingType_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleListSubtype_Reflective"/>
    [TestMethod]
    public void ListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void Set()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Add(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleSet_Reflective"/>
    [TestMethod]
    public void Set_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode>() { valueA, valueB };
        parent.Add(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleSingleEnumerable_Reflective"/>
    [TestMethod]
    public void SingleEnumerable_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode>() { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void ListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new List<DynamicNode>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void UntypedListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new ArrayList() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.MultipleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void UntypedArrayNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new object[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_reference_1_n, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Count() == 0);
    }

    [TestMethod]
    public void Result_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        var result = parent.Get(LinkTestConcept_reference_1_n);
        CollectionAssert.AreEqual(new List<INode>() { valueA, valueB }, (result as IEnumerable<INode>).ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.ResultUnmodifiable_Set"/>
    [TestMethod]
    public void ResultUnmodifiable_Set()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Set(LinkTestConcept_reference_1_n, values);
        var result = parent.Get(LinkTestConcept_reference_1_n);
        Assert.IsInstanceOfType<IReadOnlyList<INode>>(result);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleRequiredTests_Shapes.ResultUnmodifiable_Unset"/>
    [TestMethod]
    public void ResultUnmodifiable_Unset()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }
}