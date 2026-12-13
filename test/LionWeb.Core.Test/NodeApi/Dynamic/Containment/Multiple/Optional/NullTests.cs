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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional;


[TestClass]
public class NullTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Null()
    {
        var parent = newTestPartition("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(TestPartition_links, null));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.MultipleOptionalTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newTestPartition("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(TestPartition_links, null));
    }

    [TestMethod]
    public void Constructor()
    {
        Assert.ThrowsExactly<InvalidValueException>(() => newTestPartition("g").Set(TestPartition_links, new List<INode> { null }));
    }

    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newTestPartition("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(TestPartition_links, 0, null));
    }

    [TestMethod]
    public void Insert_Empty_OutOfBounds()
    {
        var parent = newTestPartition("g");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(TestPartition_links, 1, null));
    }

    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newTestPartition("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(TestPartition_links, null));
    }

    [TestMethod]
    public void TryGet()
    {
        var parent = newTestPartition("g");
        Assert.IsFalse(parent.TryGet(TestPartition_links, out _));
    }
}