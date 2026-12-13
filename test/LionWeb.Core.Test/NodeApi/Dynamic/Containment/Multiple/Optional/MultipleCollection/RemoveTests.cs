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
public class RemoveTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Empty()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void NonContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void HalfContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var values = new DynamicNode[] { valueA, circleA };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(circleA.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Only()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void First()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, valueB, circle });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Last()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle, valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, valueA, valueB, circleB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Mixed()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, circleA, valueB, circleB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }
}