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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Optional;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.Single_Reflective"/>
    [TestMethod]
    public void Single()
    {
        var parent = newTestPartition("g");
        var doc = newDataTypeTestConcept("myId");
        parent.Set(TestPartition_data, doc);
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(doc, parent.Get(TestPartition_data));
    }

    [TestMethod]
    public void TryGet()
    {
        var doc = newDataTypeTestConcept("myId");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_data, doc);
        Assert.IsTrue(parent.TryGet(TestPartition_data, out var o));
        // `o` should NOT have a warning
        INode documentation = (INode)o;
        Assert.AreSame(doc, documentation);
    }

    #region existing

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Containment.SingleOptionalTests_Shapes.Existing_Reflective"/>
    [TestMethod]
    public void Existing()
    {
        var oldDoc = newDataTypeTestConcept("old");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_data, oldDoc);
        var doc = newDataTypeTestConcept("myId");
        parent.Set(TestPartition_data, doc);
        Assert.IsNull(oldDoc.GetParent());
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(doc, parent.Get(TestPartition_data));
    }

    #endregion
}
