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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.Single_Reflective"/>
    [TestMethod]
    public void Single()
    {
        var parent = newLinkTestConcept("od");
        var coord = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_containment_1, coord);
        Assert.AreSame(parent, coord.GetParent());
        Assert.AreSame(coord, parent.Get(LinkTestConcept_containment_1));
    }

    [TestMethod]
    public void TryGet()
    {
        var coord = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("od");
        parent.Set(LinkTestConcept_containment_1, coord);
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1, out var o));
        Assert.AreSame(coord, o);
    }

    #region existing

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.Existing_Reflective"/>
    [TestMethod]
    public void Existing()
    {
        var oldCoord = newLinkTestConcept("old");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_1, oldCoord);
        var coord = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_containment_1, coord);
        Assert.IsNull(oldCoord.GetParent());
        Assert.AreSame(parent, coord.GetParent());
        Assert.AreSame(coord, parent.Get(LinkTestConcept_containment_1));
    }

    #endregion
}
