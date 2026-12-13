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
public class FromSingleTests : DynamicTestLanguageTestsBase
{
    #region Other

    [TestMethod]
    public void Other_Add()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newTestPartition("tgt");

        target.Add(TestPartition_links, [child]);

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
    }

    [TestMethod]
    public void Other_Insert()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newTestPartition("tgt");

        target.Insert(TestPartition_links, 0, [child]);

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_FromSingle_Other_Reflective"/>
    [TestMethod]
    public void Other_Reflective()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newTestPartition("tgt");

        target.Set(TestPartition_links, new List<INode> { child });

        Assert.AreSame(target, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)target.Get(TestPartition_links)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
    }

    #endregion

    #region OtherInSameInstance

    [TestMethod]
    public void OtherInSameInstance_Add()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1, child);

        parent.Add(LinkTestConcept_containment_1_n, [child]);

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
    }

    [TestMethod]
    public void OtherInSameInstance_Insert()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1, child);

        parent.Insert(LinkTestConcept_containment_1_n, 0, [child]);

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_FromSingle_OtherInSameInstance_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance_Reflective()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1, child);

        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        Assert.AreSame(parent, child.GetParent());
        CollectionAssert.AreEqual(new List<INode> { child }, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_containment_1_n)!).ToList());
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
    }

    #endregion
}
