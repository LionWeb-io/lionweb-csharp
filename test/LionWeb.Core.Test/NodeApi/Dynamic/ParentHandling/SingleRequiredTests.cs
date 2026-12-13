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

namespace LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling;

[TestClass]
public class SingleRequiredTests : DynamicTestLanguageTestsBase
{
    #region SameInOtherInstance

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_SameInOtherInstance_Reflective"/>
    [TestMethod]
    public void SameInOtherInstance()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_containment_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_SameInOtherInstance_detach_Reflective"/>
    [TestMethod]
    public void SameInOtherInstance_detach()
    {
        var child = newLinkTestConcept("myId");
        var orphan = newLinkTestConcept("o");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newLinkTestConcept("tgt");
        target.Set(LinkTestConcept_containment_1, orphan);

        target.Set(LinkTestConcept_containment_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion

    #region other

    /// <remarks>The generated counterpart in NodeApi/Generated is a copy-paste duplicate of SameInOtherInstance; this version tests the intended "other containment in other instance" scenario. Additionally: The Shapes test moves the child between two required single containments of different instances. <c>LinkTestConcept</c> has only one required single containment (<c>containment_1</c>), so the target is the optional <c>containment_0_1</c>. As the source is the required containment, the expected outcome is the same (source becomes unset).</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_Other_Reflective"/>
    [TestMethod]
    public void Other()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_0_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
    }

    /// <remarks>The generated counterpart in NodeApi/Generated is a copy-paste duplicate of SameInOtherInstance; this version tests the intended "other containment in other instance" scenario. Additionally: The Shapes test moves the child between two required single containments of different instances. <c>LinkTestConcept</c> has only one required single containment (<c>containment_1</c>), so the target is the optional <c>containment_0_1</c>. As the source is the required containment, the expected outcome is the same (source becomes unset, orphan is detached).</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_Other_detach_Reflective"/>
    [TestMethod]
    public void Other_detach()
    {
        var child = newLinkTestConcept("myId");
        var orphan = newLinkTestConcept("o");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_1, child);
        var target = newLinkTestConcept("tgt");
        target.Set(LinkTestConcept_containment_0_1, orphan);

        target.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_0_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => source.Get(LinkTestConcept_containment_1));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion

    #region SameInSameInstance

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_SameInSameInstance_Reflective"/>
    [TestMethod]
    public void SameInSameInstance()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1, child);

        parent.Set(LinkTestConcept_containment_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_containment_1));
    }

    #endregion

    #region OtherInSameInstance

    /// <remarks>The Shapes test moves the child between two required single containments of the same instance. <c>LinkTestConcept</c> has only one required single containment (<c>containment_1</c>), so the child moves to the optional <c>containment_0_1</c>. As the source is the required containment, the expected outcome is the same (source becomes unset).</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_OtherInSameInstance_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1, child);

        parent.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_containment_0_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
    }

    /// <remarks>The Shapes test moves the child between two required single containments of the same instance. <c>LinkTestConcept</c> has only one required single containment (<c>containment_1</c>), so the child moves to the optional <c>containment_0_1</c>. As the source is the required containment, the expected outcome is the same (source becomes unset, orphan is detached).</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Required_OtherInSameInstance_detach_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance_detach()
    {
        var child = newLinkTestConcept("myId");
        var orphan = newLinkTestConcept("o");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1, child);
        parent.Set(LinkTestConcept_containment_0_1, orphan);

        parent.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_containment_0_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion
}
