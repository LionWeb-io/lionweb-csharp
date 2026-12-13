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


[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Add"/>
    [TestMethod]
    public void Add()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        parent.AddAnnotations([annotation]);
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Reflective"/>
    [TestMethod]
    public void Reflective()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(null, annotation));
        Assert.AreSame(null, annotation.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(annotation));
    }

    #region Insert

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_Empty"/>
    [TestMethod]
    public void Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        parent.InsertAnnotations(0, [annotation]);
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_Empty_UnderBounds"/>
    [TestMethod]
    public void Insert_Empty_UnderBounds()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.InsertAnnotations(-1, [annotation]));
        Assert.IsNull(annotation.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(annotation));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_Empty_OverBounds"/>
    [TestMethod]
    public void Insert_Empty_OverBounds()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.InsertAnnotations(1, [annotation]));
        Assert.IsNull(annotation.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(annotation));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_One_Before"/>
    [TestMethod]
    public void Insert_One_Before()
    {
        var existing = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");
        parent.InsertAnnotations(0, [annotation]);
        Assert.AreSame(parent, existing.GetParent());
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
        CollectionAssert.AreEqual(new List<INode> { annotation, existing }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_One_After"/>
    [TestMethod]
    public void Insert_One_After()
    {
        var existing = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");
        parent.InsertAnnotations(1, [annotation]);
        Assert.AreSame(parent, existing.GetParent());
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
        CollectionAssert.AreEqual(new List<INode> { existing, annotation }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_Two_Before"/>
    [TestMethod]
    public void Insert_Two_Before()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");
        parent.InsertAnnotations(0, [annotation]);
        Assert.AreSame(parent, existingA.GetParent());
        Assert.AreSame(parent, existingB.GetParent());
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
        CollectionAssert.AreEqual(new List<INode> { annotation, existingA, existingB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_Two_Between"/>
    [TestMethod]
    public void Insert_Two_Between()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");
        parent.InsertAnnotations(1, [annotation]);
        Assert.AreSame(parent, existingA.GetParent());
        Assert.AreSame(parent, existingB.GetParent());
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
        CollectionAssert.AreEqual(new List<INode> { existingA, annotation, existingB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Insert_Two_After"/>
    [TestMethod]
    public void Insert_Two_After()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");
        parent.InsertAnnotations(2, [annotation]);
        Assert.AreSame(parent, existingA.GetParent());
        Assert.AreSame(parent, existingB.GetParent());
        Assert.AreSame(parent, annotation.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(annotation));
        CollectionAssert.AreEqual(new List<INode> { existingA, existingB, annotation }, parent.GetAnnotations().ToList());
    }

    #endregion

    #region Remove

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Remove_Empty"/>
    [TestMethod]
    public void Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var annotation = newTestAnnotation("myId");
        parent.RemoveAnnotations([annotation]);
        Assert.IsNull(annotation.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(annotation));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Remove_NotContained"/>
    [TestMethod]
    public void Remove_NotContained()
    {
        var existing = newTestAnnotation("myC");
        var parent = newLinkTestConcept("cs");
        parent.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");
        parent.RemoveAnnotations([annotation]);
        Assert.AreSame(parent, existing.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existing }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Remove_Only"/>
    [TestMethod]
    public void Remove_Only()
    {
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([annotation]);
        parent.RemoveAnnotations([annotation]);
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Remove_First"/>
    [TestMethod]
    public void Remove_First()
    {
        var existing = newTestAnnotation("cId");
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([annotation, existing]);
        parent.RemoveAnnotations([annotation]);
        Assert.AreSame(parent, existing.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existing }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Remove_Last"/>
    [TestMethod]
    public void Remove_Last()
    {
        var existing = newTestAnnotation("cId");
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existing, annotation]);
        parent.RemoveAnnotations([annotation]);
        Assert.AreSame(parent, existing.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existing }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.Annotation.SingleTests_Shapes.Remove_Between"/>
    [TestMethod]
    public void Remove_Between()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var annotation = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.AddAnnotations([existingA, annotation, existingB]);
        parent.RemoveAnnotations([annotation]);
        Assert.AreSame(parent, existingA.GetParent());
        Assert.AreSame(parent, existingB.GetParent());
        Assert.IsNull(annotation.GetParent());
        CollectionAssert.AreEqual(new List<INode> { existingA, existingB }, parent.GetAnnotations().ToList());
    }

    #endregion
}
