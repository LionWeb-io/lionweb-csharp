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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference;

using M3;

[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    #region single

    #region optional

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceSingleOptional_Init"/>
    [TestMethod]
    public void ReferenceSingleOptional_Init()
    {
        var parent = newLinkTestConcept("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceSingleOptional_Set_Reflective"/>
    [TestMethod]
    public void ReferenceSingleOptional_Set()
    {
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_1, newLinkTestConcept("myId"));
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_0_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceSingleOptional_Unset_Reflective"/>
    [TestMethod]
    public void ReferenceSingleOptional_Unset()
    {
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_1, newLinkTestConcept("myId"));
        parent.Set(LinkTestConcept_reference_0_1, null);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region required

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceSingleRequired_Init"/>
    [TestMethod]
    public void ReferenceSingleRequired_Init()
    {
        var parent = newLinkTestConcept("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceSingleRequired_Set_Reflective"/>
    [TestMethod]
    public void ReferenceSingleRequired_Set()
    {
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1, newLinkTestConcept("myId"));
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #endregion

    #region multiple

    #region optional

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleOptional_Init"/>
    [TestMethod]
    public void ReferenceMultipleOptional_Init()
    {
        var parent = newLinkTestConcept("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Add()
    {
        var parent = newLinkTestConcept("g");
        parent.Add(LinkTestConcept_reference_0_n, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_0_n },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Insert()
    {
        var parent = newLinkTestConcept("g");
        parent.Insert(LinkTestConcept_reference_0_n, 0, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_0_n },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleOptional_Set_Reflective"/>
    [TestMethod]
    public void ReferenceMultipleOptional_Set_Reflective()
    {
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_0_n, new List<DynamicNode> { newLinkTestConcept("myId") });
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_0_n },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleOptional_Remove()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("myId");
        parent.Add(LinkTestConcept_reference_0_n, [value]);
        parent.Remove(LinkTestConcept_reference_0_n, [value]);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleOptional_RemovePart()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("myA");
        var valueB = newLinkTestConcept("myB");
        parent.Add(LinkTestConcept_reference_0_n, [valueA, valueB]);
        parent.Remove(LinkTestConcept_reference_0_n, [valueA]);
        CollectionAssert.AreEqual(new List<Feature>() { LinkTestConcept_reference_0_n },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleOptional_Reset_Reflective"/>
    [TestMethod]
    public void ReferenceMultipleOptional_Reset_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("myId");
        parent.Add(LinkTestConcept_reference_0_n, [value]);
        parent.Set(LinkTestConcept_reference_0_n, new List<DynamicNode>());
        CollectionAssert.AreEqual(new List<Feature>(),
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleOptional_Overwrite_Reflective"/>
    [TestMethod]
    public void ReferenceMultipleOptional_Overwrite_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newLinkTestConcept("myA");
        parent.Add(LinkTestConcept_reference_0_n, [value]);
        parent.Set(LinkTestConcept_reference_0_n, new List<DynamicNode> { newLinkTestConcept("myB") });
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_0_n },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region required

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleRequired_Init"/>
    [TestMethod]
    public void ReferenceMultipleRequired_Init()
    {
        var parent = newLinkTestConcept("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleRequired_Add()
    {
        var parent = newLinkTestConcept("g");
        parent.Add(LinkTestConcept_reference_1_n, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_1_n },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleRequired_Insert()
    {
        var parent = newLinkTestConcept("g");
        parent.Insert(LinkTestConcept_reference_1_n, 0, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_1_n },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleRequired_Set_Reflective"/>
    [TestMethod]
    public void ReferenceMultipleRequired_Set_Reflective()
    {
        var parent = newLinkTestConcept("g");
        parent.Set(LinkTestConcept_reference_1_n, new List<DynamicNode> { newLinkTestConcept("myId") });
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_1_n },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ReferenceMultipleRequired_RemovePart()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("myA");
        var valueB = newLinkTestConcept("myB");
        parent.Add(LinkTestConcept_reference_1_n, [valueA, valueB]);
        parent.Remove(LinkTestConcept_reference_1_n, [valueA]);
        CollectionAssert.AreEqual(new List<Feature>() { LinkTestConcept_reference_1_n },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ReferenceMultipleRequired_Overwrite_Reflective"/>
    [TestMethod]
    public void ReferenceMultipleRequired_Overwrite_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newLinkTestConcept("myA");
        parent.Add(LinkTestConcept_reference_1_n, [valueA]);
        var valueB = newLinkTestConcept("myB");
        parent.Set(LinkTestConcept_reference_1_n, new List<DynamicNode> { valueB });
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_reference_1_n },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #endregion
}