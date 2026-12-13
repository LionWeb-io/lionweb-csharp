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

namespace LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.Multiple.Optional;

[TestClass]
public class SomeEntriesTests : DynamicTestLanguageTestsBase
{
    #region SameInOtherInstance

    [TestMethod]
    public void Partial_Add()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { childA, childB });
        var target = newTestPartition("tgt");

        target.Add(TestPartition_links, [childA]);

        Assert.AreSame(target, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Partial_Insert()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { childA, childB });
        var target = newTestPartition("tgt");

        target.Insert(TestPartition_links, 0, [childA]);

        Assert.AreSame(target, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleOptionalTests_Shapes.Partial_SameInOtherInstance_Reflective"/>
    [TestMethod]
    public void Partial_Reflective()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { childA, childB });
        var target = newTestPartition("tgt");

        target.Set(TestPartition_links, new List<INode> { childA });

        Assert.AreSame(target, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).ToList());
    }

    #endregion

    #region Other

    [TestMethod]
    public void Partial_Other_Add()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { childA, childB });
        var target = newLinkTestConcept("tgt");

        target.Add(LinkTestConcept_containment_1_n, [childA]);

        Assert.AreSame(target, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)target.Get(LinkTestConcept_containment_1_n)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).ToList());
    }

    [TestMethod]
    public void Partial_Other_Insert()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { childA, childB });
        var target = newLinkTestConcept("tgt");

        target.Insert(LinkTestConcept_containment_1_n, 0, [childA]);

        Assert.AreSame(target, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)target.Get(LinkTestConcept_containment_1_n)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleOptionalTests_Shapes.Partial_Other_Reflective"/>
    [TestMethod]
    public void Partial_Other_Reflective()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { childA, childB });
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_containment_1_n, new List<INode> { childA });

        Assert.AreSame(target, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)target.Get(LinkTestConcept_containment_1_n)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).ToList());
    }

    #endregion

    #region OtherInSameInstance

    [TestMethod]
    public void Partial_OtherInSameInstance_Add()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Add(LinkTestConcept_containment_1_n, [childA]);

        Assert.AreSame(parent, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Partial_OtherInSameInstance_Insert()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Insert(LinkTestConcept_containment_1_n, 0, [childA]);

        Assert.AreSame(parent, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    /// <remarks>The Shapes test moves one child between two optional multiple containments of the same instance. <c>LinkTestConcept</c> has only <c>containment_0_n</c> (optional) and <c>containment_1_n</c> (required), so the child moves from the optional to the required one. As the source is the optional containment, the expected outcome is the same.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleOptionalTests_Shapes.Partial_OtherInSameInstance_Reflective"/>
    [TestMethod]
    public void Partial_OtherInSameInstance_Reflective()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { childA });

        Assert.AreSame(parent, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
        CollectionAssert.AreEqual(new List<INode> { childB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    #endregion

    #region SameInSameInstance

    [TestMethod]
    public void Partial_SameInSameInstance_Add()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Add(LinkTestConcept_containment_0_n, [childA]);

        Assert.AreSame(parent, childA.GetParent());
        // changed order
        CollectionAssert.AreEqual(new List<INode> { childB, childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Partial_SameInSameInstance_Insert_Start()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Insert(LinkTestConcept_containment_0_n, 0, [childA]);

        Assert.AreSame(parent, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA, childB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Partial_SameInSameInstance_Insert_Middle()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Insert(LinkTestConcept_containment_0_n, 1, [childA]);

        Assert.AreSame(parent, childA.GetParent());
        // changed order
        CollectionAssert.AreEqual(new List<INode> { childB, childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    [TestMethod]
    public void Partial_SameInSameInstance_Insert_End()
    {
        var childA = newLinkTestConcept("a");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_containment_0_n, 2, [childA]));

        Assert.AreSame(parent, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA, childB }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    /// <remarks>The Shapes test starts with the list <c>[childA, childA]</c> (<c>childB</c> is unused, probably a copy-paste slip); this test starts with <c>[childA, childB]</c> like the generated counterpart. Both end with <c>[childA]</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleOptionalTests_Shapes.Partial_SameInSameInstance_Reflective"/>
    [TestMethod]
    public void Partial_SameInSameInstance_Reflective()
    {
        var childA = newLinkTestConcept("myId");
        var childB = newLinkTestConcept("b");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA, childB });

        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { childA });

        Assert.AreSame(parent, childA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { childA }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
    }

    #endregion
}
