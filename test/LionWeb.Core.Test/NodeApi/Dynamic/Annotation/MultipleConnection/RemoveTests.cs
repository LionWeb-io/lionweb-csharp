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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleConnection;


[TestClass]
public class RemoveTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.ListMatchingType"/>
    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<INode>() { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<DynamicAnnotationInstance>() { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.Set"/>
    [TestMethod]
    public void Set()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new HashSet<INode>() { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.SingleEnumerable"/>
    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new SingleEnumerable<INode>() { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.Empty"/>
    [TestMethod]
    public void Empty()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(valueA));
        Assert.IsFalse(parent.GetAnnotations().Contains(valueB));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.NonContained"/>
    [TestMethod]
    public void NonContained()
    {
        var docA = newTestAnnotation("cA");
        var docB = newTestAnnotation("cB");
        var parent = newLinkTestConcept("cs");
        parent.AddAnnotations([docA, docB]);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.HalfContained"/>
    [TestMethod]
    public void HalfContained()
    {
        var docA = newTestAnnotation("cA");
        var docB = newTestAnnotation("cB");
        var parent = newLinkTestConcept("cs");
        parent.AddAnnotations([docA, docB]);
        var valueA = newTestAnnotation("sA");
        var values = new INode[] { valueA, docA };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(docA.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.Only"/>
    [TestMethod]
    public void Only()
    {
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([valueA, valueB]);
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.First"/>
    [TestMethod]
    public void First()
    {
        var doc = newTestAnnotation("cId");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([valueA, valueB, doc]);
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.Last"/>
    [TestMethod]
    public void Last()
    {
        var doc = newTestAnnotation("cId");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([doc, valueA, valueB]);
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.Between"/>
    [TestMethod]
    public void Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([docA, valueA, valueB, docB]);
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.RemoveTests_Shapes.Mixed"/>
    [TestMethod]
    public void Mixed()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([valueA, docA, valueB, docB]);
        var values = new INode[] { valueA, valueB };
        parent.RemoveAnnotations(values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(valueA.GetParent());
        Assert.IsNull(valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, docB }, parent.GetAnnotations().ToList());
    }
}
