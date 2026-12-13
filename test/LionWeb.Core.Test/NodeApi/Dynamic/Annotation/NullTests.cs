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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Annotation;


[TestClass]
public class NullTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.NullTests_Shapes.Null"/>
    [TestMethod]
    public void Null()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.AddAnnotations(null));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.NullTests_Shapes.Reflective"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(null, null));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.NullTests_Shapes.Insert_Empty"/>
    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.InsertAnnotations(0, null));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.NullTests_Shapes.Insert_Empty_OutOfBounds"/>
    [TestMethod]
    public void Insert_Empty_OutOfBounds()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.InsertAnnotations(1, null));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.NullTests_Shapes.Remove_Empty"/>
    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.RemoveAnnotations(null));
    }
}
