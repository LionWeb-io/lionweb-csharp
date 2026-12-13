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
public class IntegerRequiredTests : DynamicTestLanguageTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.Get_Reflective"/>
    [TestMethod]
    public void Property()
    {
        var parent = newDataTypeTestConcept("od");
        var value = 10;
        parent.Set(DataTypeTestConcept_integerValue_1, value);
        Assert.AreEqual(10, parent.Get(DataTypeTestConcept_integerValue_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.Long_Reflective"/>
    [TestMethod]
    public void Long_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = 10L;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_integerValue_1, value));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(DataTypeTestConcept_integerValue_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.String_Reflective"/>
    [TestMethod]
    public void String_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = "10";
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_integerValue_1, value));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(DataTypeTestConcept_integerValue_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.Boolean_Reflective"/>
    [TestMethod]
    public void Boolean_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = true;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_integerValue_1, value));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(DataTypeTestConcept_integerValue_1));
    }

    [TestMethod]
    public void TryGet()
    {
        var parent = newDataTypeTestConcept("myId");
        parent.Set(DataTypeTestConcept_integerValue_1, 10);
        Assert.IsTrue(parent.TryGet(DataTypeTestConcept_integerValue_1, out var o));
        Assert.AreEqual(10, o);
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Null_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        object value = null;
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(DataTypeTestConcept_integerValue_1, value));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(DataTypeTestConcept_integerValue_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.IntegerRequiredTests_Shapes.Null_Get_Reflective"/>
    [TestMethod]
    public void Null_Get()
    {
        var parent = newDataTypeTestConcept("od");
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(DataTypeTestConcept_integerValue_1));
    }

    [TestMethod]
    public void Null_TryGet()
    {
        var parent = newDataTypeTestConcept("od");
        Assert.IsFalse(parent.TryGet(DataTypeTestConcept_integerValue_1, out _));
    }

    #endregion
}
