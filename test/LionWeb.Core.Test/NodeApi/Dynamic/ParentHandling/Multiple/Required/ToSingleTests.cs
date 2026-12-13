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
public class ToSingleTests : DynamicTestLanguageTestsBase
{
    #region Other

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_ToSingle_Other_Reflective"/>
    [TestMethod]
    public void Other()
    {
        var child = newLinkTestConcept("myId");
        var source = newTestPartition("src");
        source.Set(TestPartition_links, new List<INode> { child });
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_containment_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_1));
        Assert.AreEqual(0, ((IEnumerable<IReadableNode>)source.Get(TestPartition_links)!).Count());
    }

    #endregion

    #region OtherInSameInstance

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.MultipleRequiredTests_Shapes.MultipleRequired_ToSingle_OtherInSameInstance_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_1_n, new List<INode> { child });

        parent.Set(LinkTestConcept_containment_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_containment_1));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1_n));
    }

    #endregion
}
