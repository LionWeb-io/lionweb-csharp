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


[TestClass]
public class InsertTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Empty()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB, circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 1, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle, valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 1, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, valueA, valueB, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 2, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB, valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }
}