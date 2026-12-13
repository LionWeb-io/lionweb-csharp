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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Required.RawApi;

[TestClass]
public class RawApiTests : DynamicTestLanguageTestsBase
{
    #region Single

    [TestMethod]
    public void Reference_Single_Add()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.AddReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    #region Insert

    [TestMethod]
    public void Single_Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 0,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
    }

    [TestMethod]
    public void Single_Insert_Empty_UnderBounds()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, -1,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void Single_Insert_Empty_OverBounds()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 1,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void Single_Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 0,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { line, circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 1,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { circle, line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 0,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { line, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 1,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { circleA, line, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, circleB });
        var line = newLinkTestConcept("myId");
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 2,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Contains(line));
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB, line }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Single_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void Single_Remove_NotContained()
    {
        var circle = newLinkTestConcept("myC");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle });
        var line = newLinkTestConcept("myId");
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { line });
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(line.GetParent());
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_1_n, out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void Single_Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { line, circle });
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circle, line });
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    [TestMethod]
    public void Single_Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { circleA, line, circleB });
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n,
            ReferenceTarget.FromNode(line)));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).ToList());
    }

    #endregion

    #endregion

    #region Null

    [TestMethod]
    public void Null()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsFalse(parent.AddReferencesRaw(LinkTestConcept_reference_1_n, null));
    }

    [TestMethod]
    public void Null_Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsFalse(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 0, null));
    }

    [TestMethod]
    public void Null_Insert_Empty_OutOfBounds()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsFalse(parent.InsertReferencesRaw(LinkTestConcept_reference_1_n, 1, null));
    }

    [TestMethod]
    public void Null_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_1_n, null));
    }

    #endregion
}