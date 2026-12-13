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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Property;

[TestClass]
public class BooleanOptionalTests : DynamicTestLanguageTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.Get_Reflective"/>
    [TestMethod]
    public void Property()
    {
        var parent = newDataTypeTestConcept("od");
        var value = true;
        parent.Set(DataTypeTestConcept_booleanValue_0_1, value);
        Assert.AreEqual(true, parent.Get(DataTypeTestConcept_booleanValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.False_Reflective"/>
    [TestMethod]
    public void False_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = false;
        parent.Set(DataTypeTestConcept_booleanValue_0_1, value);
        Assert.AreEqual(false, parent.Get(DataTypeTestConcept_booleanValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.String_Reflective"/>
    [TestMethod]
    public void String_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = "10";
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(DataTypeTestConcept_booleanValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_booleanValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.Integer_Reflective"/>
    [TestMethod]
    public void Integer_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = 10;
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(DataTypeTestConcept_booleanValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_booleanValue_0_1));
    }

    [TestMethod]
    public void TryGet()
    {
        var parent = newDataTypeTestConcept("myId");
        parent.Set(DataTypeTestConcept_booleanValue_0_1, true);
        Assert.IsTrue(parent.TryGet(DataTypeTestConcept_booleanValue_0_1, out var o));
        Assert.AreEqual(true, o);
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Null()
    {
        var parent = newDataTypeTestConcept("od");
        object value = null;
        parent.Set(DataTypeTestConcept_booleanValue_0_1, (bool?)value);
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_booleanValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests_Shapes.Null_Get_Reflective"/>
    [TestMethod]
    public void Null_Get()
    {
        var parent = newDataTypeTestConcept("od");
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_booleanValue_0_1));
    }

    [TestMethod]
    public void Null_TryGet()
    {
        var parent = newDataTypeTestConcept("od");
        Assert.IsFalse(parent.TryGet(DataTypeTestConcept_booleanValue_0_1, out _));
    }

    #endregion
}
