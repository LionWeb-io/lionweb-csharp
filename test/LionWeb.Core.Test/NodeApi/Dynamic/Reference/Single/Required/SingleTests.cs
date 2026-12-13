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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Single.Required;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    #region Single

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.SingleRequiredTests_Shapes.Single_Reflective"/>
    [TestMethod]
    public void Single()
    {
        var parent = newLinkTestConcept("od");
        var reference = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_reference_1, reference);
        Assert.IsNull(reference.GetParent());
        Assert.AreSame(reference, parent.Get(LinkTestConcept_reference_1));
    }

    [TestMethod]
    public void Single_TryGet()
    {
        var reference = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("od");
        parent.Set(LinkTestConcept_reference_1, reference);
        Assert.IsTrue(parent.TryGet(LinkTestConcept_reference_1, out var o));
        Assert.AreSame(reference, o);
    }

    #region existing

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.SingleRequiredTests_Shapes.Existing_Reflective"/>
    [TestMethod]
    public void Existing()
    {
        var oldReference = newLinkTestConcept("old");
        var parent = newLinkTestConcept("od");
        parent.Set(LinkTestConcept_reference_1, oldReference);
        var reference = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_reference_1, reference);
        Assert.IsNull(oldReference.GetParent());
        Assert.IsNull(reference.GetParent());
        Assert.AreSame(reference, parent.Get(LinkTestConcept_reference_1));
    }

    #endregion

    #endregion

    #region Null

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Reference.SingleRequiredTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Null()
    {
        var parent = newLinkTestConcept("od");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(LinkTestConcept_reference_1, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_reference_1));
    }

    [TestMethod]
    public void Null_TryGet()
    {
        var parent = newLinkTestConcept("od");
        Assert.IsFalse(parent.TryGet(LinkTestConcept_reference_1, out _));
    }

    #endregion
}