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

using M3;

[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    #region string

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.String_Init"/>
    [TestMethod]
    public void String_Init()
    {
        var parent = newDataTypeTestConcept("od");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.String_Set_Reflective"/>
    [TestMethod]
    public void String_Set()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_stringValue_0_1, "hello");
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_stringValue_0_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.String_Unset_Reflective"/>
    [TestMethod]
    public void String_Unset()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_stringValue_0_1, "hello");
        parent.Set(DataTypeTestConcept_stringValue_0_1, null);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region integer

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Integer_Init"/>
    [TestMethod]
    public void Integer_Init()
    {
        var parent = newDataTypeTestConcept("od");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Integer_Set_Reflective"/>
    [TestMethod]
    public void Integer_Set_Positive()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_integerValue_1, 10);
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_integerValue_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void Integer_Set_Zero()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_integerValue_1, 0);
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_integerValue_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void Integer_Set_Negative()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_integerValue_1, -10);
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_integerValue_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region boolean

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Boolean_Init"/>
    [TestMethod]
    public void Boolean_Init()
    {
        var parent = newDataTypeTestConcept("od");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Boolean_Set_Reflective"/>
    [TestMethod]
    public void Boolean_Set_True()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_booleanValue_0_1, true);
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_booleanValue_0_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Boolean_Set_Reflective"/>
    [TestMethod]
    public void Boolean_Set_False()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_booleanValue_0_1, true);
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_booleanValue_0_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Boolean_Unset_Reflective"/>
    [TestMethod]
    public void Boolean_Unset()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_booleanValue_0_1, true);
        parent.Set(DataTypeTestConcept_booleanValue_0_1, null);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region enum

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Enum_Init"/>
    [TestMethod]
    public void Enum_Init()
    {
        var parent = newDataTypeTestConcept("od");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Enum_Set_Reflective"/>
    [TestMethod]
    public void Enum_Set()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_enumValue_0_1, TestEnumeration_literal2);
        CollectionAssert.AreEqual(new List<Feature> { DataTypeTestConcept_enumValue_0_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.Enum_Unset_Reflective"/>
    [TestMethod]
    public void Enum_Unset()
    {
        var parent = newDataTypeTestConcept("od");
        parent.Set(DataTypeTestConcept_enumValue_0_1, TestEnumeration_literal2);
        parent.Set(DataTypeTestConcept_enumValue_0_1, null);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    #endregion
}
