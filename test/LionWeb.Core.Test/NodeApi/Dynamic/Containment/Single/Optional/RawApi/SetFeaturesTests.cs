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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Optional.RawApi;

[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ContainmentSingleOptional_Init()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_0_1, out var result));
        Assert.IsNull(result);
    }

    [TestMethod]
    public void ContainmentSingleOptional_Set_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var doc = newLinkTestConcept("myId");
        Assert.IsTrue(parent.SetContainmentRaw(LinkTestConcept_containment_0_1, doc));
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_0_1, out var result));
        Assert.AreSame(doc, result);
    }

    [TestMethod]
    public void ContainmentSingleOptional_Unset_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var doc = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_containment_0_1, doc);
        Assert.IsTrue(parent.SetContainmentRaw(LinkTestConcept_containment_0_1, null));
        Assert.IsTrue(parent.TryGetContainmentRaw(LinkTestConcept_containment_0_1, out var result));
        Assert.IsNull(result);
    }
    
    [TestMethod]
    public void Existing_Reflective()
    {
        var oldDoc = newLinkTestConcept("old");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_containment_0_1, oldDoc);
        var doc = newLinkTestConcept("myId");
        Assert.IsTrue(parent.SetContainmentRaw(LinkTestConcept_containment_0_1, doc));
        Assert.IsNull(oldDoc.GetParent());
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(doc, parent.Get(LinkTestConcept_containment_0_1));
    }
}