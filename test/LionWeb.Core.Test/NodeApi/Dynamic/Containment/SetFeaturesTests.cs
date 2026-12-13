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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment;

using System.Collections;
using M3;

[TestClass]
public class SetFeaturesTests : DynamicTestLanguageTestsBase
{
    #region single

    #region optional

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentSingleOptional_Init"/>
    [TestMethod]
    public void ContainmentSingleOptional_Init()
    {
        var parent = newTestPartition("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentSingleOptional_Set_Reflective"/>
    [TestMethod]
    public void ContainmentSingleOptional_Set()
    {
        var parent = newTestPartition("g");
        var doc = newDataTypeTestConcept("myId");
        parent.Set(TestPartition_data, doc);
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_data },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentSingleOptional_Unset_Reflective"/>
    [TestMethod]
    public void ContainmentSingleOptional_Unset()
    {
        var parent = newTestPartition("g");
        var doc = newDataTypeTestConcept("myId");
        parent.Set(TestPartition_data, doc);
        parent.Set(TestPartition_data, null);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region required

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentSingleRequired_Init"/>
    [TestMethod]
    public void ContainmentSingleRequired_Init()
    {
        var parent = newLinkTestConcept("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentSingleRequired_Set_Reflective"/>
    [TestMethod]
    public void ContainmentSingleRequired_Set()
    {
        var parent = newLinkTestConcept("g");
        var coord = newLinkTestConcept("myId");
        parent.Set(LinkTestConcept_containment_1, coord);
        CollectionAssert.AreEqual(new List<Feature> { LinkTestConcept_containment_1 },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #endregion

    #region multiple

    #region optional

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleOptional_Init"/>
    [TestMethod]
    public void ContainmentMultipleOptional_Init()
    {
        var parent = newTestPartition("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleOptional_Add()
    {
        var parent = newTestPartition("g");
        parent.Add(TestPartition_links, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleOptional_Insert()
    {
        var parent = newTestPartition("g");
        parent.Insert(TestPartition_links, 0, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleOptional_Set_Reflective"/>
    [TestMethod]
    public void ContainmentMultipleOptional_Set_Reflective()
    {
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { newLinkTestConcept("myId") });
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleOptional_Remove()
    {
        var parent = newTestPartition("g");
        var value = newLinkTestConcept("myId");
        parent.Add(TestPartition_links, [value]);
        parent.Remove(TestPartition_links, [value]);
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleOptional_RemovePart()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("myA");
        var valueB = newLinkTestConcept("myB");
        parent.Add(TestPartition_links, [valueA, valueB]);
        parent.Remove(TestPartition_links, [valueA]);
        CollectionAssert.AreEqual(new List<Feature>() { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleOptional_Reset_Reflective"/>
    [TestMethod]
    public void ContainmentMultipleOptional_Reset_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newLinkTestConcept("myId");
        parent.Add(TestPartition_links, [value]);
        parent.Set(TestPartition_links, new List<INode>());
        CollectionAssert.AreEqual(new List<Feature>(),
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleOptional_Overwrite_Reflective"/>
    [TestMethod]
    public void ContainmentMultipleOptional_Overwrite_Reflective()
    {
        var parent = newTestPartition("g");
        var value = newLinkTestConcept("myA");
        parent.Add(TestPartition_links, [value]);
        parent.Set(TestPartition_links, new List<INode> { newLinkTestConcept("myB") });
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #region required

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleRequired_Init"/>
    [TestMethod]
    public void ContainmentMultipleRequired_Init()
    {
        var parent = newTestPartition("g");
        CollectionAssert.AreEqual(new List<Feature>(), parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Add()
    {
        var parent = newTestPartition("g");
        parent.Add(TestPartition_links, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleRequired_Insert()
    {
        var parent = newTestPartition("g");
        parent.Insert(TestPartition_links, 0, [newLinkTestConcept("myId")]);
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleRequired_Set_Reflective"/>
    [TestMethod]
    public void ContainmentMultipleRequired_Set_Reflective()
    {
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { newLinkTestConcept("myId") });
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    [TestMethod]
    public void ContainmentMultipleRequired_RemovePart()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("myA");
        var valueB = newLinkTestConcept("myB");
        parent.Add(TestPartition_links, [valueA, valueB]);
        parent.Remove(TestPartition_links, [valueA]);
        CollectionAssert.AreEqual(new List<Feature>() { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }


    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.ContainmentMultipleRequired_Overwrite_Reflective"/>
    [TestMethod]
    public void ContainmentMultipleRequired_Overwrite_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("myA");
        parent.Add(TestPartition_links, [valueA]);
        var valueB = newLinkTestConcept("myB");
        parent.Set(TestPartition_links, new List<INode> { valueB });
        CollectionAssert.AreEqual(new List<Feature> { TestPartition_links },
            parent.CollectAllSetFeatures().ToList());
    }

    #endregion

    #endregion

    #region several

    /// <remarks>The Shapes test uses <c>CompositeShape.evilPart</c> (single), <c>disabledParts</c> (multiple) and <c>parts</c> (required multiple); here <c>LinkTestConcept.containment_0_1</c>, <c>containment_0_n</c> and <c>containment_1_n</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.SeveralContainments_DetachFromParent_OtherSingleAndMultiple"/>
    [TestMethod]
    public void SeveralContainments_DetachFromParent_OtherSingleAndMultiple()
    {
        var child = newLinkTestConcept("c");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_1, newLinkTestConcept("lA"));
        parent.Set(LinkTestConcept_containment_0_n, new List<IReadableNode> { newLinkTestConcept("LB") });
        parent.Set(LinkTestConcept_containment_1_n, new List<IReadableNode> { child });
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1_n, out var valueBefore));
        Assert.IsInstanceOfType<IEnumerable>(valueBefore);
        Assert.HasCount(1, ((IEnumerable)valueBefore).Cast<object>());
        child.DetachFromParent();
        Assert.IsNull(child.GetParent());
        Assert.IsFalse(parent.TryGet(LinkTestConcept_containment_1_n, out var valueAfter));
        Assert.IsNull(valueAfter);
    }

    /// <remarks>The Shapes test uses <c>CompositeShape.evilPart</c> (single), <c>disabledParts</c> (multiple) and <c>parts</c> (required multiple); here <c>LinkTestConcept.containment_0_1</c>, <c>containment_0_n</c> and <c>containment_1_n</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.SeveralContainments_DetachFromParent_OtherSingle"/>
    [TestMethod]
    public void SeveralContainments_DetachFromParent_OtherSingle()
    {
        var child0 = newLinkTestConcept("c0");
        var child1 = newLinkTestConcept("c1");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_1, newLinkTestConcept("lA"));
        parent.Set(LinkTestConcept_containment_1_n, new List<IReadableNode> { child0, child1 });
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1_n, out var valueBefore));
        Assert.IsInstanceOfType<IEnumerable>(valueBefore);
        Assert.HasCount(2, ((IEnumerable)valueBefore).Cast<object>());
        child0.DetachFromParent();
        Assert.IsNull(child0.GetParent());
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1_n, out var valueAfter));
        Assert.IsInstanceOfType<IEnumerable>(valueAfter);
        var objectsAfter = ((IEnumerable)valueAfter).Cast<object>().ToList();
        Assert.HasCount(1, objectsAfter);
        Assert.AreSame(child1, objectsAfter.First());
    }

    /// <remarks>The Shapes test uses <c>CompositeShape.evilPart</c> (single), <c>disabledParts</c> (multiple) and <c>parts</c> (required multiple); here <c>LinkTestConcept.containment_0_1</c>, <c>containment_0_n</c> and <c>containment_1_n</c>.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.SetFeaturesTests_Shapes.SeveralContainments_DetachFromParent_OtherMultiple"/>
    [TestMethod]
    public void SeveralContainments_DetachFromParent_OtherMultiple()
    {
        var child0 = newLinkTestConcept("c0");
        var child1 = newLinkTestConcept("c1");
        var parent = newLinkTestConcept("id");
        parent.Set(LinkTestConcept_containment_0_n, new List<IReadableNode> { newLinkTestConcept("LB") });
        parent.Set(LinkTestConcept_containment_1_n, new List<IReadableNode> { child0, child1 });
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1_n, out var valueBefore));
        Assert.IsInstanceOfType<IEnumerable>(valueBefore);
        Assert.HasCount(2, ((IEnumerable)valueBefore).Cast<object>());
        child1.DetachFromParent();
        Assert.IsNull(child1.GetParent());
        Assert.IsTrue(parent.TryGet(LinkTestConcept_containment_1_n, out var valueAfter));
        Assert.IsInstanceOfType<IEnumerable>(valueAfter);
        var objectsAfter = ((IEnumerable)valueAfter).Cast<object>().ToList();
        Assert.HasCount(1, objectsAfter);
        Assert.AreSame(child0, objectsAfter.First());
    }

    #endregion
}
