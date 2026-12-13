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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional;


[TestClass]
public class NullTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Null()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(LinkTestConcept_reference_0_n, null));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.MultipleOptionalTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(LinkTestConcept_reference_0_n, null));
    }

    [TestMethod]
    public void Constructor()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(LinkTestConcept_reference_0_n, new List<INode> { null }));
    }

    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(LinkTestConcept_reference_0_n, 0, null));
    }

    [TestMethod]
    public void Insert_Empty_OutOfBounds()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(LinkTestConcept_reference_0_n, 1, null));
    }

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_0_n, null));
    }

    [TestMethod]
    public void TryGet()
    {
        var parent = newLinkTestConcept("g");
        Assert.IsFalse(parent.TryGet(LinkTestConcept_reference_0_n, out _));
    }
}