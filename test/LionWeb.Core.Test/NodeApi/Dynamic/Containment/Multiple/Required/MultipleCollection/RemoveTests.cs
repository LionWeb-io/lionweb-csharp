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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.MultipleCollection;


[TestClass]
public class RemoveTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, values));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueA));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, values));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueA));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void Set()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode> { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, values));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueA));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode> { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, values));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueA));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void Empty()
    {
        var parent = newLinkTestConcept("cs");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, values));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueA));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(valueB));
    }

    [TestMethod]
    public void Only()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, values));
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void NonContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(LinkTestConcept_containment_1_n, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void HalfContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var values = new DynamicNode[] { valueA, circleA };
        parent.Remove(LinkTestConcept_containment_1_n, values);
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(circleA.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void First()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { valueA, valueB, circle });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(LinkTestConcept_containment_1_n, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Last()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circle, valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(LinkTestConcept_containment_1_n, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, valueA, valueB, circleB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(LinkTestConcept_containment_1_n, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Mixed()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { valueA, circleA, valueB, circleB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(LinkTestConcept_containment_1_n, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }
}