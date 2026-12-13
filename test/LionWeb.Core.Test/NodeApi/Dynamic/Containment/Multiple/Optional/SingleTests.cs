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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional;


[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Add()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        parent.Add(TestPartition_links, [line]);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.Single_Reflective"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(TestPartition_links, line));
        Assert.AreSame(null, line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Constructor()
    {
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { line });
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void TryGet()
    {
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { line });
        Assert.IsTrue(parent.TryGet(TestPartition_links, out var o));
        Assert.AreSame(line, ((IEnumerable<IReadableNode>)o).FirstOrDefault());
    }

    #region Insert

    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 0, [line]);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Insert_Empty_UnderBounds()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(TestPartition_links, -1, [line]));
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Insert_Empty_OverBounds()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(TestPartition_links, 1, [line]));
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 0, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { line, circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 1, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circle, line }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 0, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { line, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 1, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, line, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 2, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB, line }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_MoveForward()
    {
        var childA = newLinkTestConcept("childA");
        var childB = newLinkTestConcept("childB");
        var childC = newLinkTestConcept("childC");

        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode>
        {
            childA,
            childB,
            childC
        });
        parent.Insert(LinkTestConcept_containment_0_n, 2, [childA]);

        Assert.AreEqual(parent, childA.GetParent());
        Assert.AreEqual(parent, childB.GetParent());
        Assert.AreEqual(parent, childC.GetParent());

        CollectionAssert.AreEqual(new List<DynamicNode> { childB, childC, childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_MoveBackward()
    {
        var childA = newLinkTestConcept("childA");
        var childB = newLinkTestConcept("childB");
        var childC = newLinkTestConcept("childC");

        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode>
        {
            childA,
            childB,
            childC
        });
        parent.Insert(LinkTestConcept_containment_0_n, 1, [childC]);

        Assert.AreEqual(parent, childA.GetParent());
        Assert.AreEqual(parent, childB.GetParent());
        Assert.AreEqual(parent, childC.GetParent());

        CollectionAssert.AreEqual(new List<DynamicNode> { childA, childC, childB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        parent.Remove(TestPartition_links, [line]);
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Remove_NotContained()
    {
        var circle = newLinkTestConcept("myC");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Remove(TestPartition_links, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { line });
        parent.Remove(TestPartition_links, [line]);
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { line, circle });
        parent.Remove(TestPartition_links, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle, line });
        parent.Remove(TestPartition_links, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, line, circleB });
        parent.Remove(TestPartition_links, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    #endregion
}