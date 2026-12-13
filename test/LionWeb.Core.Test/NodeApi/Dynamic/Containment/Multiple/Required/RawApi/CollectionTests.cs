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
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region NullCollection

    [TestMethod]
    public void NullList()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<IWritableNode> { null };
        Assert.IsFalse(parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Count == 0);
    }

    [TestMethod]
    public void Insert_NullList()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<IWritableNode> { null };
        Assert.IsFalse(parent.InsertContainmentsRaw(LinkTestConcept_containment_1_n, 0, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Count == 0);
    }

    [TestMethod]
    public void Remove_NullList()
    {
        var parent = newLinkTestConcept("cs");
        var values = new List<IWritableNode> { null };
        Assert.IsFalse(parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Count == 0);
    }

    #endregion

    #region SingleCollection

    [TestMethod]
    public void SingleList()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new List<IWritableNode> { value };
        Assert.IsTrue(parent.AddContainmentsRaw(LinkTestConcept_containment_1_n, value));
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(value));
    }

    [TestMethod]
    public void Insert_SingleList()
    {
        var parent = newLinkTestConcept("cs");
        var value = newLinkTestConcept("s");
        var values = new List<IWritableNode> { value };
        Assert.IsTrue(parent.InsertContainmentsRaw(LinkTestConcept_containment_1_n, 0, value));
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(value));
    }

    #region Remove

    [TestMethod]
    public void SingleList_Remove_Empty()
    {
        var parent = newLinkTestConcept("cs");
        var line = newLinkTestConcept("myId");
        var values = new List<IWritableNode> { line };
        Assert.IsFalse(parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, line));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void SingleList_Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { line });
        var values = new List<IWritableNode> { line };
        Assert.IsTrue(parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, line));
        Assert.IsNull(line.GetParent());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Contains(line));
    }

    [TestMethod]
    public void SingleList_Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { line, circle });
        var values = new List<IWritableNode> { line };
        Assert.IsTrue(parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, line));
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void SingleList_Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circle, line });
        var values = new List<IWritableNode> { line };
        Assert.IsTrue(parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, line));
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { circle }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void SingleList_Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { circleA, line, circleB });
        var values = new List<IWritableNode> { line };
        Assert.IsTrue(parent.RemoveContainmentsRaw(LinkTestConcept_containment_1_n, line));
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { circleA, circleB }, ((IReadOnlyList<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    #endregion

    #endregion
}