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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Annotation;

using System.Collections;

[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.EmptyArray"/>
    [TestMethod]
    public void EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.AddAnnotations(values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.EmptyArray_Reflective"/>
    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.Set(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.Insert_EmptyArray"/>
    [TestMethod]
    public void Insert_EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.InsertAnnotations(0, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.Remove_EmptyArray"/>
    [TestMethod]
    public void Remove_EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.RemoveAnnotations(values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.EmptyUntypedList_Reflective"/>
    [TestMethod]
    public void EmptyUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new ArrayList();
        parent.Set(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.EmptyListMatchingType_Reflective"/>
    [TestMethod]
    public void EmptyListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new List<INode>();
        parent.Set(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    [TestMethod]
    public void EmptyListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new List<DynamicNode>();
        parent.Set(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.EmptySet_Reflective"/>
    [TestMethod]
    public void EmptySet_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new HashSet<INode>();
        parent.Set(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    [TestMethod]
    public void EmptyListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new List<string>();
        parent.Set(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    #endregion

    #region NullCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.NullArray"/>
    [TestMethod]
    public void NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.AddAnnotations(values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.NullArray_Reflective"/>
    [TestMethod]
    public void NullArray_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.Insert_NullArray"/>
    [TestMethod]
    public void Insert_NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.InsertAnnotations(0, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.Remove_NullArray"/>
    [TestMethod]
    public void Remove_NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.RemoveAnnotations(values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.NullUntypedList_Reflective"/>
    [TestMethod]
    public void NullUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new ArrayList() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.NullListMatchingType_Reflective"/>
    [TestMethod]
    public void NullListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new List<INode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    [TestMethod]
    public void NullListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new List<DynamicNode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    [TestMethod]
    public void NullListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new List<string>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.NullSet_Reflective"/>
    [TestMethod]
    public void NullSet_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var values = new HashSet<INode>() { null };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    #endregion

    #region SingleCollection

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray"/>
    [TestMethod]
    public void SingleArray()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new INode[] { value };
        parent.AddAnnotations(values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Reflective"/>
    [TestMethod]
    public void SingleArray_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new INode[] { value };
        parent.Set(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Existing_Reflective"/>
    [TestMethod]
    public void SingleArray_Existing_Reflective()
    {
        var doc = newTestAnnotation("cc");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([]);
        var value = newTestAnnotation("s");
        var values = new INode[] { value };
        parent.Set(null, values);
        Assert.IsNull(doc.GetParent());
        Assert.AreSame(parent, value.GetParent());
        CollectionAssert.AreEqual(new List<INode> { value }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.Insert_SingleArray"/>
    [TestMethod]
    public void Insert_SingleArray()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new INode[] { value };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    #region Remove

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Remove_Empty"/>
    [TestMethod]
    public void SingleArray_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var bom = newTestAnnotation("myId");
        var values = new INode[] { bom };
        parent.RemoveAnnotations(values);
        Assert.IsNull(bom.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Remove_Only"/>
    [TestMethod]
    public void SingleArray_Remove_Only()
    {
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([bom]);
        var values = new INode[] { bom };
        parent.RemoveAnnotations(values);
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Remove_First"/>
    [TestMethod]
    public void SingleArray_Remove_First()
    {
        var doc = newTestAnnotation("cId");
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([bom, doc]);
        var values = new INode[] { bom };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Remove_Last"/>
    [TestMethod]
    public void SingleArray_Remove_Last()
    {
        var doc = newTestAnnotation("cId");
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([doc, bom]);
        var values = new INode[] { bom };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleArray_Remove_Between"/>
    [TestMethod]
    public void SingleArray_Remove_Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([docA, bom, docB]);
        var values = new INode[] { bom };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    #endregion

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleUntypedArray_Reflective"/>
    [TestMethod]
    public void SingleUntypedArray_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new object[] { value };
        parent.Set(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleUntypedList_Reflective"/>
    [TestMethod]
    public void SingleUntypedList_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new ArrayList() { value };
        parent.Set(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleListMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new List<INode>() { value };
        parent.Set(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    [TestMethod]
    public void SingleListSubtype_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new List<DynamicAnnotationInstance>() { value };
        parent.Set(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleSet_Reflective"/>
    [TestMethod]
    public void SingleSet_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new HashSet<INode>() { value };
        parent.Set(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newDataTypeTestConcept("c");
        var values = new List<DynamicNode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleUntypedListNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedListNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newDataTypeTestConcept("c");
        var values = new ArrayList() { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.CollectionTests_Shapes.SingleUntypedArrayNonMatchingType_Reflective"/>
    [TestMethod]
    public void SingleUntypedArrayNonMatchingType_Reflective()
    {
        var parent = newLinkTestConcept("g");
        var value = newDataTypeTestConcept("c");
        var values = new object[] { value };
        Assert.ThrowsExactly<InvalidValueException>(
            () => parent.Set(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    #endregion
}
