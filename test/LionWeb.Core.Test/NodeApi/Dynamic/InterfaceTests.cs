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

namespace LionWeb.Core.Test.NodeApi.Dynamic;

using M2;
using M3;

[TestClass]
public class InterfaceTests : DynamicTestLanguageTestsBase
{
    private static readonly IBuiltInsLanguage _builtIns = LionWebVersions.Current.BuiltIns;

    [TestMethod]
    public void GetClassifier()
    {
        INode node = newLinkTestConcept("c");
        Assert.AreSame(LinkTestConcept, node.GetClassifier());
    }

    [TestMethod]
    public void GetProperty_Reflective()
    {
        INode node = newLinkTestConcept("c");
        node.Set(_builtIns.INamed_name, "abc");
        Assert.AreEqual("abc", node.Get(_builtIns.INamed_name));
    }

    [TestMethod]
    public void GetContainment_Reflective()
    {
        INode child = newLinkTestConcept("coord");
        INode node = newLinkTestConcept("c");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        CollectionAssert.AreEqual(new List<INode> { child },
            ((IEnumerable<IReadableNode>)node.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void AddContainment()
    {
        INode child = newLinkTestConcept("coord");
        INode prevParent = newLinkTestConcept("l");
        prevParent.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        INode node = newLinkTestConcept("c");
        node.Add(LinkTestConcept_containment_0_n, [child]);
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)node.Get(LinkTestConcept_containment_0_n)!).ToList());
        Assert.IsFalse(((IEnumerable<IReadableNode>)prevParent.Get(LinkTestConcept_containment_0_n)!).Any());
        Assert.AreSame(node, child.GetParent());
    }

    [TestMethod]
    public void InsertContainment()
    {
        INode child = newLinkTestConcept("coord");
        INode prevParent = newLinkTestConcept("l");
        prevParent.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        INode node = newLinkTestConcept("c");
        node.Insert(LinkTestConcept_containment_0_n, 0, [child]);
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)node.Get(LinkTestConcept_containment_0_n)!).ToList());
        Assert.IsFalse(((IEnumerable<IReadableNode>)prevParent.Get(LinkTestConcept_containment_0_n)!).Any());
        Assert.AreSame(node, child.GetParent());
    }

    [TestMethod]
    public void RemoveContainment()
    {
        INode child = newLinkTestConcept("coord");
        INode node = newLinkTestConcept("c");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        node.Remove(LinkTestConcept_containment_0_n, [child]);
        Assert.IsFalse(((IEnumerable<IReadableNode>)node.Get(LinkTestConcept_containment_0_n)!).Any());
        Assert.IsNull(child.GetParent());
    }

    [TestMethod]
    public void SetContainment_Reflective()
    {
        INode child = newLinkTestConcept("coord");
        INode prevParent = newLinkTestConcept("l");
        prevParent.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        INode node = newLinkTestConcept("c");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)node.Get(LinkTestConcept_containment_0_n)!).ToList());
        Assert.IsFalse(((IEnumerable<IReadableNode>)prevParent.Get(LinkTestConcept_containment_0_n)!).Any());
        Assert.AreSame((INode)node, child.GetParent());
    }

    [TestMethod]
    public void CollectAllSetFeatures()
    {
        INode child = newLinkTestConcept("coord");
        INode node = newLinkTestConcept("c");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        node.Set(_builtIns.INamed_name, "abc");
        CollectionAssert.AreEquivalent(
            new List<Feature>
            {
                _builtIns.INamed_name,
                LinkTestConcept_containment_0_n,
            }, node.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void GetContainmentOf()
    {
        INode child = newLinkTestConcept("coord");
        INode node = newLinkTestConcept("c");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        Assert.AreSame(LinkTestConcept_containment_0_n, node.GetContainmentOf(child));
    }
}
