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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional.GenericApi;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    #region add

    /// <remarks>The Shapes test works on the M3 feature <c>Language.entities</c> (optional multiple containment); its essence is generic <c>Add</c> on an optional multiple containment, here <c>TestPartition.links</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.AddEntities"/>
    [TestMethod]
    public void Add()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("line");
        parent.Add(TestPartition_links, [line]);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Multiple_Add()
    {
        var parent = newTestPartition("g");
        var line1 = newLinkTestConcept("line1");
        var line2 = newLinkTestConcept("line2");
        parent.Add(TestPartition_links, [line1, line2]);
        Assert.AreEqual(2, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Count());
        Assert.AreSame(parent, line1.GetParent());
        Assert.AreSame(parent, line2.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line1));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line2));
    }

    #endregion

    #region insert

    [TestMethod]
    public void Insert()
    {
        var parent = newTestPartition("g");
        var line1 = newLinkTestConcept("line1");
        parent.Insert(TestPartition_links, 0, [line1]);
        Assert.AreEqual(1, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Count());
        Assert.AreSame(parent, line1.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line1));
    }


    [TestMethod]
    public void Multiple_Insert()
    {
        var parent = newTestPartition("g");
        var line1 = newLinkTestConcept("line1");
        var line2 = newLinkTestConcept("line2");
        parent.Insert(TestPartition_links, 0, [line1, line2]);
        Assert.AreEqual(2, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Count());
        Assert.AreSame(parent, line1.GetParent());
        Assert.AreSame(parent, line2.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line1));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line2));
    }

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
        CollectionAssert.AreEqual(new List<INode> { line, circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { circle, line }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { line, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { circleA, line, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB, line }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    #endregion

    #region remove

    [TestMethod]
    public void Remove()
    {
        var parent = newTestPartition("g");
        var line = newLinkTestConcept("myId");
        parent.Insert(TestPartition_links, 0, [line]);
        parent.Remove(TestPartition_links, [line]);
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line));
    }

    [TestMethod]
    public void Multiple_Remove()
    {
        var parent = newTestPartition("g");
        var line1 = newLinkTestConcept("line1");
        var line2 = newLinkTestConcept("line2");
        parent.Insert(TestPartition_links, 0, [line1]);
        parent.Insert(TestPartition_links, 0, [line2]);
        parent.Remove(TestPartition_links, [line1, line2]);
        Assert.IsEmpty(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!));
        Assert.IsNull(line1.GetParent());
        Assert.IsNull(line2.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line1));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(line2));
    }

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
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { line });
        parent.Remove(TestPartition_links, [line]);
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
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
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    #endregion
}