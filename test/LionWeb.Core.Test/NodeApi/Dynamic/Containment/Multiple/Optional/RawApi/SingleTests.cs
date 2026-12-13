// Copyright 2025 TRUMPF Laser SE and other contributors
// 
// Licensed under the Apache License, Version 2.0 (the "License")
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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional.RawApi;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    #region add

    [TestMethod]
    public void Add()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("line");
        parent.AddContainmentsRaw(LinkTestConcept_containment_0_n, line);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
    }

    [TestMethod]
    public void Multiple_Add()
    {
        var parent = newLinkTestConcept("g");
        var line1 = newLinkTestConcept("line1");
        var line2 = newLinkTestConcept("line2");
        parent.AddContainmentsRaw(LinkTestConcept_containment_0_n, line1);
        parent.AddContainmentsRaw(LinkTestConcept_containment_0_n, line2);
        Assert.AreEqual(2, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Count());
        Assert.AreSame(parent, line1.GetParent());
        Assert.AreSame(parent, line2.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line1));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line2));
    }

    #endregion

    #region insert

    [TestMethod]
    public void Insert()
    {
        var parent = newLinkTestConcept("g");
        var line1 = newLinkTestConcept("line1");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line1);
        Assert.AreEqual(1, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Count());
        Assert.AreSame(parent, line1.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line1));
    }


    [TestMethod]
    public void Multiple_Insert()
    {
        var parent = newLinkTestConcept("g");
        var line1 = newLinkTestConcept("line1");
        var line2 = newLinkTestConcept("line2");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line1);
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 1, line2);
        Assert.AreEqual(2, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Count());
        Assert.AreSame(parent, line1.GetParent());
        Assert.AreSame(parent, line2.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line1));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line2));
    }

    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
    }

    [TestMethod]
    public void Insert_Empty_UnderBounds()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, -1, line));
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
    }

    [TestMethod]
    public void Insert_Empty_OverBounds()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 1, line));
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
    }

    [TestMethod]
    public void Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { line, circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 1, line);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { circle, line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { line, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 1, line);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { circleA, line, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 2, line);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB, line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    #endregion

    #region remove

    [TestMethod]
    public void Remove()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line);
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line);
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
    }

    [TestMethod]
    public void Multiple_Remove()
    {
        var parent = newLinkTestConcept("g");
        var line1 = newLinkTestConcept("line1");
        var line2 = newLinkTestConcept("line2");
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line1);
        parent.InsertContainmentsRaw(LinkTestConcept_containment_0_n, 0, line2);
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line1);
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line2);
        Assert.IsEmpty(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!));
        Assert.IsNull(line1.GetParent());
        Assert.IsNull(line2.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line1));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line2));
    }

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line));
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).Contains(line));
    }

    [TestMethod]
    public void Remove_NotContained()
    {
        var circle = newLinkTestConcept("myC");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { line });
        Assert.IsTrue(parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line));
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { line, circle });
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circle, line });
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { circleA, line, circleB });
        parent.RemoveContainmentsRaw(LinkTestConcept_containment_0_n, line);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    #endregion
}