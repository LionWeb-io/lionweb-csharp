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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required.RawApi;

[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ContainmentSingleRequired_Init()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_1, out var result));
        Assert.IsNull(result);
    }

    [TestMethod]
    public void ContainmentSingleRequired_Set_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var coord = newLinkTestConcept("myId");
        Assert.IsTrue(parent.SetContainmentRaw(LinkTestConcept_containment_1, coord));
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_1, out var result));
        Assert.AreSame(coord, result);
    }

    [TestMethod]
    public void ContainmentSingleRequired_Unset_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var doc = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_containment_1, doc);
        Assert.IsTrue(parent.SetContainmentRaw(LinkTestConcept_containment_1, null));
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_1, out var result));
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Existing_Reflective()
    {
        var oldCoord = newLinkTestConcept("old");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_1, oldCoord);
        var coord = newLinkTestConcept("myId");
        Assert.IsTrue(parent.SetContainmentRaw(LinkTestConcept_containment_1, coord));
        Assert.IsNull(oldCoord.GetParent());
        Assert.AreSame(parent, coord.GetParent());
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_1, out var result));
        Assert.AreSame(coord, result);
    }
}