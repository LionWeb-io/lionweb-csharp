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
public class BooleanOptionalTests_Shapes : DynamicNodeTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.Property"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newDocumentation("od");
        var value = true;
        parent.Set(Documentation_technical, value);
        Assert.AreEqual(true, parent.Get(Documentation_technical));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.Property"/>
    [TestMethod]
    public void Get_Reflective()
    {
        var parent = newDocumentation("od");
        parent.Set(Documentation_technical, true);
        Assert.AreEqual(true, parent.Get(Documentation_technical));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.False_Reflective"/>
    [TestMethod]
    public void False_Reflective()
    {
        var parent = newDocumentation("od");
        var value = false;
        parent.Set(Documentation_technical, value);
        Assert.AreEqual(false, parent.Get(Documentation_technical));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.String_Reflective"/>
    [TestMethod]
    public void String_Reflective()
    {
        var parent = newDocumentation("od");
        var value = "10";
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(Documentation_technical, value));
        Assert.AreEqual(null, parent.Get(Documentation_technical));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.Integer_Reflective"/>
    [TestMethod]
    public void Integer_Reflective()
    {
        var parent = newDocumentation("od");
        var value = 10;
        Assert.ThrowsExactly<InvalidValueException>(() =>
            parent.Set(Documentation_technical, value));
        Assert.AreEqual(null, parent.Get(Documentation_technical));
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.Null"/>
    [TestMethod]
    public void Null_Reflective()
    {
        var parent = newDocumentation("od");
        object value = null;
        parent.Set(Documentation_technical, null);
        Assert.AreEqual(null, parent.Get(Documentation_technical));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.BooleanOptionalTests.Null_Get"/>
    [TestMethod]
    public void Null_Get_Reflective()
    {
        var parent = newDocumentation("od");
        Assert.AreEqual(null, parent.Get(Documentation_technical));
    }

    #endregion
}