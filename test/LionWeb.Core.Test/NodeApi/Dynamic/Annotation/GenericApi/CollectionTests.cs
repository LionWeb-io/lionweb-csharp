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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Annotation.GenericApi;


[TestClass]
public class CollectionTests : DynamicTestLanguageTestsBase
{
    #region EmptyCollection

    [TestMethod]
    public void EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.Add(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }


    [TestMethod]
    public void Insert_EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.Insert(null, 0, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    [TestMethod]
    public void Remove_EmptyArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[0];
        parent.Remove(null, values);
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    #endregion

    #region NullCollection

    [TestMethod]
    public void NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }


    [TestMethod]
    public void Insert_NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(null, 0, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    [TestMethod]
    public void Remove_NullArray()
    {
        var parent = newLinkTestConcept("g");
        var values = new INode[] { null };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(null, values));
        Assert.IsTrue(parent.GetAnnotations().Count == 0);
    }

    #endregion

    #region SingleCollection

    [TestMethod]
    public void SingleArray()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new INode[] { value };
        parent.Add(null, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    [TestMethod]
    public void Insert_SingleArray()
    {
        var parent = newLinkTestConcept("g");
        var value = newTestAnnotation("s");
        var values = new INode[] { value };
        parent.Insert(null, 0, values);
        Assert.AreSame(parent, value.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(value));
    }

    #region Remove

    [TestMethod]
    public void SingleArray_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        var values = new INode[] { annotation };
        parent.Remove(null, values);
        Assert.IsNull(annotation.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(annotation));
    }

    [TestMethod]
    public void SingleArray_Remove_Only()
    {
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [annotation]);
        var values = new INode[] { annotation };
        parent.Remove(null, values);
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_First()
    {
        var existing = newTestAnnotation("cId");
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [annotation, existing]);
        var values = new INode[] { annotation };
        parent.Remove(null, values);
        Assert.AreSame(parent, existing.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existing }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_Last()
    {
        var existing = newTestAnnotation("cId");
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [existing, annotation]);
        var values = new INode[] { annotation };
        parent.Remove(null, values);
        Assert.AreSame(parent, existing.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existing }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void SingleArray_Remove_Between()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [existingA, annotation, existingB]);
        var values = new INode[] { annotation };
        parent.Remove(null, values);
        Assert.AreSame(parent, existingA.GetParent());
        Assert.AreSame(parent, existingB.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existingA, existingB }, parent.GetAnnotations().ToList());
    }

    #endregion

    #endregion

    [TestMethod]
    public void SingleList_NotAnnotating()
    {
        var parent = newTestPartition("g");
        var value = newRestrictedTestAnnotation("sA");
        var values = new List<INode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Add(null, values));
        Assert.IsNull(value.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(value));
    }

    [TestMethod]
    public void SingleList_NotAnnotating_Insert()
    {
        var parent = newTestPartition("g");
        var value = newRestrictedTestAnnotation("sA");
        var values = new List<INode>() { value };
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Insert(null, 0, values));
        Assert.IsNull(value.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(value));
    }

    [TestMethod]
    public void SingleList_NotAnnotating_Remove()
    {
        var parent = newTestPartition("g");
        var value = newRestrictedTestAnnotation("sA");
        var values = new List<INode>() { value };
        parent.Remove(null, values);
        Assert.IsNull(value.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(value));
    }
}
