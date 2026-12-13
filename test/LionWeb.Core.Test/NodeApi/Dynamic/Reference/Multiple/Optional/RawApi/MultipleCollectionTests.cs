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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.RawApi;


[TestClass]
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    #region Insert

    [TestMethod]
    public void Insert_ListMatchingType()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 0, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 1, values[1]));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 0, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 1, values[1]));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circle });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 0, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 1, values[1]));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB, circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circle });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 1, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 2, values[1]));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle, valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 0, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 1, values[1]));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { valueA, valueB, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 1, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 2, values[1]));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, valueA, valueB, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 2, values[0]));
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 3, values[1]));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB, valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(valueB));
    }

    [TestMethod]
    public void Remove_NonContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_HalfContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newLinkTestConcept("cs");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(circleA) };
        Assert.IsFalse(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(circleA.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Only()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { valueA, valueB });
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { valueA, valueB, circle });
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circle, valueA, valueB });
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, valueA, valueB, circleB });
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    [TestMethod]
    public void Remove_Mixed()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<INode> { valueA, circleA, valueB, circleB });
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(circleA.GetParent());
        Assert.IsNull(circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<DynamicNode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).ToList());
    }

    #endregion

    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<ReferenceTarget> { ReferenceTarget.FromNode(valueA), ReferenceTarget.FromNode(valueB) };
        Assert.IsTrue(parent.AddReferencesRaw(LinkTestConcept_reference_0_n, values[0]));
        Assert.IsTrue(parent.AddReferencesRaw(LinkTestConcept_reference_0_n, values[1]));
        Assert.IsNull(valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(valueA));
        Assert.IsNull(valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_0_n)!).Contains(valueB));
    }
}