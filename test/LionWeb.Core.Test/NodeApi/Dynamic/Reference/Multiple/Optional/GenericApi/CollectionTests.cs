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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.GenericApi;


[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    [TestMethod]
    public void EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new DynamicNode[0];
        parent.Add(LinkTestConcept_reference_0_n, values);
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Count() == 0);
    }

    [TestMethod]
    public void Insert_EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new DynamicNode[0];
        parent.Insert(LinkTestConcept_reference_0_n, 0, values);
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Count() == 0);
    }

    [TestMethod]
    public void Remove_EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new DynamicNode[0];
        parent.Remove(LinkTestConcept_reference_0_n, values);
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Count() == 0);
    }

    #endregion

    #region NullCollection

    [TestMethod]
    public void NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(LinkTestConcept_reference_0_n, values));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Count() == 0);
    }

    [TestMethod]
    public void Insert_NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(LinkTestConcept_reference_0_n, 0, values));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Count() == 0);
    }

    [TestMethod]
    public void Remove_NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new DynamicNode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_0_n, values));
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Count() == 0);
    }

    #endregion

    #region SingleCollection

    [TestMethod]
    public void SingleArray()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };
        parent.Add(LinkTestConcept_reference_0_n, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(value));
    }

    [TestMethod]
    public void Insert_SingleArray()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("s");
        var values = new DynamicNode[] { value };
        parent.Insert(LinkTestConcept_reference_0_n, 0, values);
        Assert.IsNull(value.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(value));
    }

    #region Remove

    [TestMethod]
    public void SingleArray_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var line = newLinkTestConcept("myId");
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_0_n, values);
        Assert.IsNull(line.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(line));
    }

    [TestMethod]
    public void SingleArray_Remove_Only()
    {
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { line });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_0_n, values);
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { line, circle });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_0_n, values);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circle, line });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_0_n, values);
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var line = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, line, circleB });
        var values = new DynamicNode[] { line };
        parent.Remove(LinkTestConcept_reference_0_n, values);
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(line.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    #endregion

    #endregion
}