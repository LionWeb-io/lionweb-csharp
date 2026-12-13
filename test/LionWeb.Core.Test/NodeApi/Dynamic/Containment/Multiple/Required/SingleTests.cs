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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required;


[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Add()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        parent.Add(LinkTestConcept_containment_1_n, [line]);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleRequiredTests_Shapes.Single_Reflective"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(LinkTestConcept_containment_1_n, line));
        Assert.AreSame(null, line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Constructor()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { line });
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void TryGet()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { line });
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1_n, out var o));
        Assert.AreSame(line, ((IEnumerable<IReadableNode>)o!).FirstOrDefault());
    }

    #region Insert

    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_containment_1_n, 0, [line]);
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Insert_Empty_UnderBounds()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_containment_1_n, -1, [line]));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Insert_Empty_OverBounds()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_containment_1_n, 1, [line]));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_containment_1_n, 0, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { line, circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_containment_1_n, 1, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circle, line }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_containment_1_n, 0, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { line, circleA, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_containment_1_n, 1, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, line, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_containment_1_n, 2, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, line.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB, line }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, [line]));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Remove_NotContained()
    {
        var circle = newLinkTestConcept("myC");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Remove(LinkTestConcept_containment_1_n, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { line });
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_containment_1_n, [line]));
        Assert.AreSame(parent, line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { line }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { line, circle });
        parent.Remove(LinkTestConcept_containment_1_n, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circle, line });
        parent.Remove(LinkTestConcept_containment_1_n, [line]);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, line, circleB });
        parent.Remove(LinkTestConcept_containment_1_n, [line]);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    #endregion
}