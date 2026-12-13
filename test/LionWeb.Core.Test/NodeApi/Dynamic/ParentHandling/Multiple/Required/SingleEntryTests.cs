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

namespace LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.Multiple.Required;

[TestClass]
public class SingleEntryTests : DynamicTestLanguageTestsBase
{
    #region SameInOtherInstance

    [TestMethod]
    public void SameInOtherInstance_Add()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var target = newLinkTestConcept("tgt");

        target.Add(LinkTestConcept_containment_1_n, [child]);

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(LinkTestConcept_containment_1_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)source.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    [TestMethod]
    public void SameInOtherInstance_Insert()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var target = newLinkTestConcept("tgt");

        target.Insert(LinkTestConcept_containment_1_n, 0, [child]);

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(LinkTestConcept_containment_1_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)source.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_Single_SameInOtherInstance_Reflective"/>
    [TestMethod]
    public void SameInOtherInstance_Reflective()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(LinkTestConcept_containment_1_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)source.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    #endregion

    #region Other

    [TestMethod]
    public void Other_Add()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var target = newTestPartition("tgt");

        target.Add(TestPartition_links, [child]);

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)source.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    [TestMethod]
    public void Other_Insert()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var target = newTestPartition("tgt");

        target.Insert(TestPartition_links, 0, [child]);

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)source.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_Single_Other_Reflective"/>
    [TestMethod]
    public void Other_Reflective()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var target = newTestPartition("tgt");

        target.Set(TestPartition_links, new List<INode> { child });

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)source.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    #endregion

    #region OtherInSameInstance

    [TestMethod]
    public void OtherInSameInstance_Add()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Add(LinkTestConcept_containment_0_n, [child]);

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    [TestMethod]
    public void OtherInSameInstance_Insert()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Insert(LinkTestConcept_containment_0_n, 0, [child]);

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    /// <remarks>The Shapes test moves the child between two required multiple containments of the same instance. <c>LinkTestConcept</c> has only one required multiple containment (<c>containment_1_n</c>), so the child moves to the optional <c>containment_0_n</c>. As the source is the required containment, the expected outcome is the same (source becomes unset).</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_Single_OtherInSameInstance_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance_Reflective()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { child });

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_0_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).Count());
    }

    #endregion

    #region SameInSameInstance

    [TestMethod]
    public void SameInSameInstance_Add()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Add(LinkTestConcept_containment_1_n, [child]);

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void SameInSameInstance_Insert_Start()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Insert(LinkTestConcept_containment_1_n, 0, [child]);

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    [TestMethod]
    public void SameInSameInstance_Insert_End()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_containment_1_n, 1, [child]));

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_Single_SameInSameInstance_Reflective"/>
    [TestMethod]
    public void SameInSameInstance_Reflective()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
    }

    #endregion
}
