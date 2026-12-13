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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Single.Required.RawApi;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    #region Single

    [TestMethod]
    public void Single_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var reference = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(reference);
        parent.SetReferenceRaw(LinkTestConcept_reference_1, target);
        Assert.IsNull(reference.GetParent());
        Assert.AreSame(reference, parent.Get(LinkTestConcept_reference_1));
    }

    [TestMethod]
    public void Result_Reflective()
    {
        var reference = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1, reference);
        Assert.AreSame(reference, parent.Get(LinkTestConcept_reference_1));
    }

    [TestMethod]
    public void Single_TryGet()
    {
        var reference = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1, reference);
        Assert.IsTrue(parent.TryGetReferenceRaw(LinkTestConcept_reference_1, out var o));
        Assert.AreSame(reference, o.Target);
    }

    #region existing

    [TestMethod]
    public void Existing_Reflective()
    {
        var oldReference = newLinkTestConcept("old");
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1, oldReference);
        var reference = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(reference);
        parent.SetReferenceRaw(LinkTestConcept_reference_1, target);
        Assert.IsNull(oldReference.GetParent());
        Assert.IsNull(reference.GetParent());
        Assert.AreSame(reference, parent.Get(LinkTestConcept_reference_1));
        Assert.IsTrue(parent.TryGetReferenceRaw(LinkTestConcept_reference_1, out var o));
        Assert.AreSame(reference, o.Target);
    }

    #endregion

    #endregion

    #region Null

    [TestMethod]
    public void Null_Reflective()
    {
        var parent = newLinkTestConcept("g");
        parent.SetReferenceRaw(LinkTestConcept_reference_1, null);
        Assert.IsTrue(parent.TryGetReferenceRaw(LinkTestConcept_reference_1, out var result));
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Null_TryGet()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsTrue(parent.SetReferenceRaw(LinkTestConcept_reference_1, new ReferenceTarget("a", null, null)));
        Assert.IsTrue(parent.TryGetReferenceRaw(LinkTestConcept_reference_1, out var o));
        Assert.IsNotNull(o);
        Assert.IsNull(o.Target);
    }

    #endregion
}