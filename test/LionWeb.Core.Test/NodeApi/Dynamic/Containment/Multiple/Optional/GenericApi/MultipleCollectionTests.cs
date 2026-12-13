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
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Array()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    #region Insert

    [TestMethod]
    public void Insert_ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_ListSubtype()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_SingleEnumerable()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode> { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    /// <remarks>The Shapes test works on the M3 feature <c>Language.entities</c> (optional multiple containment); its essence is generic <c>Insert</c> of several nodes into an empty optional multiple containment, here <c>TestPartition.links</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.InsertEntities"/>
    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_One_Before()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB, circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_One_After()
    {
        var circle = newLinkTestConcept("cId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 1, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle, valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Before()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 0, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB, circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 1, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, valueA, valueB, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Insert_Two_After()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Insert(TestPartition_links, 2, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB, valueA, valueB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Remove_ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Remove_ListSubtype()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Remove_Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Remove_SingleEnumerable()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode>() { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.IsFalse(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void Remove_NonContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_HalfContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { circleA, circleB });
        var valueA = newLinkTestConcept("sA");
        var values = new DynamicNode[] { valueA, circleA };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(circleA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    /// <remarks>The Shapes test works on the M3 feature <c>Language.entities</c> (optional multiple containment); its essence is generic <c>Remove</c> of all entries, here on <c>TestPartition.links</c>. The Shapes test fills the feature with <c>Insert</c>, this one with <c>Set</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.RemoveEntities"/>
    [TestMethod]
    public void Remove_Only()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_First()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, valueB, circle });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circle, valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circle.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circle }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { circleA, valueA, valueB, circleB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Remove_Mixed()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, circleA, valueB, circleB });
        var values = new DynamicNode[] { valueA, valueB };
        parent.Remove(TestPartition_links, values);
        Assert.AreSame(parent, circleA.GetParent());
        Assert.AreSame(parent, circleB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { circleA, circleB }, ((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).ToList());
    }

    #endregion


    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }



    [TestMethod]
    public void Set()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new HashSet<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }


    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new SingleEnumerable<DynamicNode> { valueA, valueB };
        parent.Add(TestPartition_links, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(((IEnumerable<IReadableNode>)parent.Get(TestPartition_links)!).Contains(valueB));
    }
}