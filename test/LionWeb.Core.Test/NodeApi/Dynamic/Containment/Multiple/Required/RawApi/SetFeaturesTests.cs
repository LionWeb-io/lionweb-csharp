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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.RawApi;


[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ContainmentMultipleRequired_Init()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Add()
    {
        var parent = newLinkTestConcept("g");
        var child = newLinkTestConcept("myId");
        parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, child);
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        CollectionAssert.AreEqual(new List<INode> { child }, result.ToList());
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Insert()
    {
        var parent = newLinkTestConcept("g");
        var child = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_1_n, 0, child);
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        CollectionAssert.AreEqual(new List<INode> { child }, result.ToList());
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Set_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var child = newLinkTestConcept("myId");
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1_n, child));
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Remove()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("myId");
        parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, value);
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, value);
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void ContainmentMultipleRequired_RemovePart()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("myA");
        var valueB = newLinkTestConcept("myB");
        parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, valueA);
        parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, valueB);
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, valueA);
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        CollectionAssert.AreEqual(new List<INode> { valueB }, result.ToList());
    }


    [TestMethod]
    public void ContainmentMultipleRequired_Reset_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("myId");
        Assert.IsTrue(parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, value));
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1_n, null));
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        CollectionAssert.AreEqual(new List<INode> { value }, result.ToList());
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Overwrite_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("myA");
        Assert.IsTrue(parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, valueA));
        var valueB = newLinkTestConcept("myB");
        Assert.IsFalse(parent.SetContainmentRaw(LinkTestConcept_containment_1_n, valueB));
        Assert.IsTrue(parent.TryGetContainmentsRaw(LinkTestConcept_containment_1_n, out var result));
        CollectionAssert.AreEqual(new List<INode> { valueA }, result.ToList());
    }
}