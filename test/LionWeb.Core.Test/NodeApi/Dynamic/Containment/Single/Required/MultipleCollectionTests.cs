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
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleArray_Reflective"/>
    [TestMethod]
    public void Array_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleUntypedArray_Reflective"/>
    [TestMethod]
    public void UntypedArray_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new object[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleUntypedList_Reflective"/>
    [TestMethod]
    public void UntypedList_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new ArrayList() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleListMatchingType_Reflective"/>
    [TestMethod]
    public void ListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleSet_Reflective"/>
    [TestMethod]
    public void Set_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void ListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new List<DynamicNode>() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void UntypedListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new ArrayList() { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.MultipleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void UntypedArrayNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("od");
        var valueA = newDataTypeTestConcept("cA");
        var valueB = newDataTypeTestConcept("cB");
        var values = new object[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(LinkTestConcept_containment_1, values));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
    }
}