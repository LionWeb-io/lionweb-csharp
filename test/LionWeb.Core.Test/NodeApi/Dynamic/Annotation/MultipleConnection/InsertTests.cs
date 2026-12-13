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
public class InsertTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.ListMatchingType"/>
    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<INode> { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    [TestMethod]
    public void ListSubtype()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new List<DynamicAnnotationInstance> { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.Set"/>
    [TestMethod]
    public void Set()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new HashSet<INode> { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.SingleEnumerable"/>
    [TestMethod]
    public void SingleEnumerable()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new SingleEnumerable<INode> { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.Empty"/>
    [TestMethod]
    public void Empty()
    {
        var parent = newLinkTestConcept("g");
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.One_Before"/>
    [TestMethod]
    public void One_Before()
    {
        var doc = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([doc]);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB, doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.One_After"/>
    [TestMethod]
    public void One_After()
    {
        var ann = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([ann]);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.InsertAnnotations(1, values);
        Assert.AreSame(parent, ann.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { ann, valueA, valueB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.Two_Before"/>
    [TestMethod]
    public void Two_Before()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([docA, docB]);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.InsertAnnotations(0, values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { valueA, valueB, docA, docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.Two_Between"/>
    [TestMethod]
    public void Two_Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([docA, docB]);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.InsertAnnotations(1, values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, valueA, valueB, docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.MultipleCollection.InsertTests_Shapes.Two_After"/>
    [TestMethod]
    public void Two_After()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([docA, docB]);
        var valueA = newTestAnnotation("sA");
        var valueB = newTestAnnotation("sB");
        var values = new INode[] { valueA, valueB };
        parent.InsertAnnotations(2, values);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, valueA.GetParent());
        Assert.AreSame(parent, valueB.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, docB, valueA, valueB }, parent.GetAnnotations().ToList());
    }
}
