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
public class EnumOptionalTests : DynamicTestLanguageTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Get_Reflective"/>
    [TestMethod]
    public void Property()
    {
        var parent = newDataTypeTestConcept("od");
        var value = TestEnumeration_literal1;
        parent.Set(DataTypeTestConcept_enumValue_0_1, value);
        Assert.AreEqual(TestEnumeration_literal1, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Gas_Reflective"/>
    [TestMethod]
    public void Gas_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = TestEnumeration_literal2;
        parent.Set(DataTypeTestConcept_enumValue_0_1, value);
        Assert.AreEqual(TestEnumeration_literal2, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Boolean_Reflective"/>
    [TestMethod]
    public void Boolean_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = true;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_enumValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    private enum OtherEnum
    {
        a,
        literal1,
        literal2
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.OtherEnum_Reflective"/>
    [TestMethod]
    public void OtherEnum_Reflective()
    {

        var parent = newDataTypeTestConcept("od");
        var value = OtherEnum.a;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_enumValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.SimilarEnum_Reflective"/>
    [TestMethod]
    public void SimilarEnum_Reflective()
    {

        var parent = newDataTypeTestConcept("od");
        var value = OtherEnum.literal1;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_enumValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.VerySimilarEnum_Reflective"/>
    [TestMethod]
    public void VerySimilarEnum_Reflective()
    {

        var parent = newDataTypeTestConcept("od");
        var value = OtherEnum.literal2;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_enumValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Integer_Reflective"/>
    [TestMethod]
    public void Integer_Reflective()
    {
        var parent = newDataTypeTestConcept("od");
        var value = 10;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(DataTypeTestConcept_enumValue_0_1, value));
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    [TestMethod]
    public void TryGet()
    {
        var parent = newDataTypeTestConcept("myId");
        parent.Set(DataTypeTestConcept_enumValue_0_1, TestEnumeration_literal1);
        Assert.IsTrue(parent.TryGet(DataTypeTestConcept_enumValue_0_1, out var o));
        Assert.AreEqual(TestEnumeration_literal1, o);
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Null()
    {
        var parent = newDataTypeTestConcept("od");
        object value = null;
        parent.Set(DataTypeTestConcept_enumValue_0_1, (Enum?)value);
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.EnumOptionalTests_Shapes.Null_Get_Reflective"/>
    [TestMethod]
    public void Null_Get()
    {
        var parent = newDataTypeTestConcept("od");
        Assert.AreEqual(null, parent.Get(DataTypeTestConcept_enumValue_0_1));
    }

    [TestMethod]
    public void Null_TryGet()
    {
        var parent = newDataTypeTestConcept("od");
        Assert.IsFalse(parent.TryGet(DataTypeTestConcept_enumValue_0_1, out _));
    }

    #endregion
}
