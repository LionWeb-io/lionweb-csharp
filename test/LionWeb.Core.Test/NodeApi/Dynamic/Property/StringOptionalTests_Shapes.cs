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
public class StringOptionalTests_Shapes : DynamicNodeTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Property"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newDocumentation("od");
        var value = "Hi";
        parent.Set(Documentation_text, value);
        Assert.AreEqual("Hi", parent.Get(Documentation_text));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Property"/>
    [TestMethod]
    public void Get_Reflective()
    {
        var parent = newDocumentation("od");
        parent.Set(Documentation_text, "Hi");
        Assert.AreEqual("Hi", parent.Get(Documentation_text));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Bye_Reflective"/>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Reflective"/>
    [TestMethod]
    public void Bye_Reflective()
    {
        var parent = newDocumentation("od");
        var value = "Bye";
        parent.Set(Documentation_text, value);
        Assert.AreEqual("Bye", parent.Get(Documentation_text));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Boolean_Reflective"/>
    [TestMethod]
    public void Boolean_Reflective()
    {
        var parent = newDocumentation("od");
        var value = true;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(Documentation_text, value));
        Assert.AreEqual(null, parent.Get(Documentation_text));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Integer_Reflective"/>
    [TestMethod]
    public void Integer_Reflective()
    {
        var parent = newDocumentation("od");
        var value = 10;
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(Documentation_text, value));
        Assert.AreEqual(null, parent.Get(Documentation_text));
    }

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Null"/>
    [TestMethod]
    public void Null_Reflective()
    {
        var parent = newDocumentation("od");
        object value = null;
        parent.Set(Documentation_text, null);
        Assert.AreEqual(null, parent.Get(Documentation_text));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Property.StringOptionalTests.Null_Get"/>
    [TestMethod]
    public void Null_Get_Reflective()
    {
        var parent = newDocumentation("od");
        Assert.AreEqual(null, parent.Get(Documentation_text));
    }

    #endregion
}