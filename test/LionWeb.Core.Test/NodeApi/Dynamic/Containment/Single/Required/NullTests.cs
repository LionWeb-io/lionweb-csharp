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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required;

[TestClass]
public class NullTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleRequiredTests_Shapes.Null_Reflective"/>
    [TestMethod]
    public void Null()
    {
        var parent = newLinkTestConcept("od");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(LinkTestConcept_containment_1, null));
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_containment_1));
    }

    [TestMethod]
    public void TryGet()
    {
        var parent = newLinkTestConcept("od");
        Assert.IsFalse(parent.TryGet(LinkTestConcept_containment_1, out _));
    }
}
