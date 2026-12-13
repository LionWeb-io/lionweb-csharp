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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Annotation.RawApi;

[TestClass]
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    #region Insert

    [TestMethod]
    public void Multiple_Insert_ListMatchingType()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(0, values[0]);
        parent.InsertAnnotationsRaw(1, values[1]);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(0, values[0]);
        parent.InsertAnnotationsRaw(1, values[1]);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Insert_One_Before()
    {
        var ann = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(ann);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(0, values[0]);
        parent.InsertAnnotationsRaw(1, values[1]);
        Assert.AreSame(parent, ann.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { valueA, valueB, ann }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Insert_One_After()
    {
        var ann = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(ann);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(1, values[0]);
        parent.InsertAnnotationsRaw(2, values[1]);
        Assert.AreSame(parent, ann.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { ann, valueA, valueB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Insert_Two_Before()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(docB);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(0, values[0]);
        parent.InsertAnnotationsRaw(1, values[1]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { valueA, valueB, docA, docB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Insert_Two_Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(docB);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(1, values[0]);
        parent.InsertAnnotationsRaw(2, values[1]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { docA, valueA, valueB, docB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Insert_Two_After()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(docB);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.InsertAnnotationsRaw(2, values[0]);
        parent.InsertAnnotationsRaw(3, values[1]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { docA, docB, valueA, valueB }, parent.GetAnnotations().ToList());
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Multiple_Remove_Set()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode>() { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    [TestMethod]
    public void Multiple_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    [TestMethod]
    public void Multiple_Remove_NonContained()
    {
        var docA = newTestAnnotation("cA");
        var docB = newTestAnnotation("cB");
        var parent = newLinkTestConcept("cs");
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(docB);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Remove_HalfContained()
    {
        var docA = newTestAnnotation("cA");
        var docB = newTestAnnotation("cB");
        var parent = newLinkTestConcept("cs");
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(docB);
        var valueA = newTestAnnotation("sA");
        var values = new List<IWritableNode> { valueA, docA };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(docA.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { docB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Remove_Only()
    {
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(valueA);
        parent.AddAnnotationsRaw(valueB);
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Remove_First()
    {
        var doc = newTestAnnotation("cId");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(valueA);
        parent.AddAnnotationsRaw(valueB);
        parent.AddAnnotationsRaw(doc);
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { doc }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Remove_Last()
    {
        var doc = newTestAnnotation("cId");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(doc);
        parent.AddAnnotationsRaw(valueA);
        parent.AddAnnotationsRaw(valueB);
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { doc }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Remove_Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(valueA);
        parent.AddAnnotationsRaw(valueB);
        parent.AddAnnotationsRaw(docB);
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void Multiple_Remove_Mixed()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotationsRaw(valueA);
        parent.AddAnnotationsRaw(docA);
        parent.AddAnnotationsRaw(valueB);
        parent.AddAnnotationsRaw(docB);
        var values = new List<IWritableNode> { valueA, valueB };
        parent.RemoveAnnotationsRaw(values[0]);
        parent.RemoveAnnotationsRaw(values[1]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<IWritableNode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    #endregion

    [TestMethod]
    public void MultipleListMatchingType()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<IWritableNode>() { valueA, valueB };
        Assert.IsTrue(parent.AddAnnotationsRaw(values[0]));
        Assert.IsTrue(parent.AddAnnotationsRaw(values[1]));
        Assert.AreSame(parent, valueA.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(valueA));
        Assert.AreSame(parent, valueB.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(valueB));
    }

    [TestMethod]
    public void SingleList_NotAnnotating()
    {
        var parent = newTestPartition("g");
        var value = newRestrictedTestAnnotation("sA");
        var values = new List<IWritableNode>() { value };
        Assert.IsFalse(parent.AddAnnotationsRaw(values[0]));
        Assert.IsNull(value.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(value));
    }

    [TestMethod]
    public void SingleList_NotAnnotating_Insert()
    {
        var parent = newTestPartition("g");
        var value = newRestrictedTestAnnotation("sA");
        var values = new List<IWritableNode>() { value };
        Assert.IsFalse(parent.InsertAnnotationsRaw(0, values[0]));
        Assert.IsNull(value.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(value));
    }

    [TestMethod]
    public void SingleList_NotAnnotating_Remove()
    {
        var parent = newTestPartition("g");
        var value = newRestrictedTestAnnotation("sA");
        var values = new List<IWritableNode>() { value };
        Assert.IsFalse(parent.RemoveAnnotationsRaw(values[0]));
        Assert.IsNull(value.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(value));
    }
}