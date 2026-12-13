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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Required.GenericApi;

[TestClass]
public class GenericApiTests : DynamicTestLanguageTestsBase
{
    #region Single

    [TestMethod]
    public void Single_Add()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        parent.Add(LinkTestConcept_reference_1_n, [line]);
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    #region Insert

    [TestMethod]
    public void Single_Insert_Empty()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_reference_1_n, 0, [line]);
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Single_Insert_Empty_UnderBounds()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_reference_1_n, -1, [line]));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Single_Insert_Empty_OverBounds()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_reference_1_n, 1, [line]));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Single_Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_reference_1_n, 0, [line]);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { line, circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_reference_1_n, 1, [line]);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circle, line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_reference_1_n, 0, [line]);
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { line, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_reference_1_n, 1, [line]);
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, line, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        parent.Insert(LinkTestConcept_reference_1_n, 2, [line]);
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB, line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Single_Remove_Empty()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, [line]));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Single_Remove_NotContained()
    {
        var circle = newLinkTestConcept("myC");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        parent.Remove(LinkTestConcept_reference_1_n, [line]);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { line });
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, [line]));
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { line, circle });
        parent.Remove(LinkTestConcept_reference_1_n, [line]);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle, line });
        parent.Remove(LinkTestConcept_reference_1_n, [line]);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, line, circleB });
        parent.Remove(LinkTestConcept_reference_1_n, [line]);
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    #endregion

    #endregion

    #region Null

    [TestMethod]
    public void Null()
    {
        var parent = newLinkTestConcept("cs");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(LinkTestConcept_reference_1_n, null));
    }

    [TestMethod]
    public void Null_Insert_Empty()
    {
        var parent = newLinkTestConcept("cs");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(LinkTestConcept_reference_1_n, 0, null));
    }

    [TestMethod]
    public void Null_Insert_Empty_OutOfBounds()
    {
        var parent = newLinkTestConcept("cs");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_reference_1_n, 1, [null]));
    }

    [TestMethod]
    public void Null_Remove_Empty()
    {
        var parent = newLinkTestConcept("cs");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, null));
    }

    #endregion
}