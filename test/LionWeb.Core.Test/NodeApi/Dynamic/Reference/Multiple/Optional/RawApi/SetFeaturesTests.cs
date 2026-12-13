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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.RawApi;

using System.Collections;

[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ReferenceMultipleOptional_Add()
    {
        var parent = newLinkTestConcept("g");
        var other = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(other);
        Assert.IsTrue(parent.AddReferencesRaw(LinkTestConcept_reference_0_n, target));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        CollectionAssert.AreEqual(new List<ReferenceTarget> { target }, (ICollection?)result);
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Insert()
    {
        var parent = newLinkTestConcept("g");
        var other = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(other);
        Assert.IsTrue(parent.InsertReferencesRaw(LinkTestConcept_reference_0_n, 0,
            target));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        CollectionAssert.AreEqual(new List<ReferenceTarget> { target }, (ICollection?)result);
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Set_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var other = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(other);
        Assert.IsFalse(parent.SetReferenceRaw(LinkTestConcept_reference_0_n, target));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Remove()
    {
        var parent = newLinkTestConcept("g");
        var other = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(other);
        Assert.IsTrue(parent.AddReferencesRaw(LinkTestConcept_reference_0_n, target));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n,
            target));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Remove_OtherTarget()
    {
        var parent = newLinkTestConcept("g");
        var other = newLinkTestConcept("myId");
        var target = ReferenceTarget.FromNode(other);
        Assert.IsTrue(parent.AddReferencesRaw(LinkTestConcept_reference_0_n, target));
        Assert.IsTrue(parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n,
            ReferenceTarget.FromNode(other)));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void ReferenceMultipleOptional_RemovePart()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("myA");
        var valueB = newLinkTestConcept("myB");
        parent.AddReferencesRaw(LinkTestConcept_reference_0_n,
            ReferenceTarget.FromNode(valueA));
        parent.AddReferencesRaw(LinkTestConcept_reference_0_n,
            ReferenceTarget.FromNode(valueB));
        parent.RemoveReferencesRaw(LinkTestConcept_reference_0_n,
            ReferenceTarget.FromNode(valueA));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        CollectionAssert.AreEqual(new List<ReferenceTarget> { ReferenceTarget.FromNode(valueB) },
            (ICollection?)result);
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Reset_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("myId");
        Assert.IsFalse(parent.SetReferenceRaw(LinkTestConcept_reference_0_n,
            ReferenceTarget.FromNode(value)));
        Assert.IsTrue(parent.TryGetReferencesRaw(LinkTestConcept_reference_0_n,
            out var result));
        Assert.IsEmpty(result);
    }
}