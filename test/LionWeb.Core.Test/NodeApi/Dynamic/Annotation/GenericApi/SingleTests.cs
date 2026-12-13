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
public class SingleTests : DynamicTestLanguageTestsBase
{
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Add"/>
    [TestMethod]
    public void Single_Add()
    {
        var parent = newLinkTestConcept("g");
        var bom = newTestAnnotation("myId");
        parent.Add(null, [bom]);
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
    }

    #region Insert

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_Empty"/>
    [TestMethod]
    public void Single_Insert_Empty()
    {
        var parent = newLinkTestConcept("g");
        var bom = newTestAnnotation("myId");
        parent.Insert(null, 0, [bom]);
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_Empty_UnderBounds"/>
    [TestMethod]
    public void Single_Insert_Empty_UnderBounds()
    {
        var parent = newLinkTestConcept("g");
        var bom = newTestAnnotation("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(null, -1, [bom]));
        Assert.IsNull(bom.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_Empty_OverBounds"/>
    [TestMethod]
    public void Single_Insert_Empty_OverBounds()
    {
        var parent = newLinkTestConcept("g");
        var bom = newTestAnnotation("myId");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => parent.Insert(null, 1, [bom]));
        Assert.IsNull(bom.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_One_Before"/>
    [TestMethod]
    public void Single_Insert_One_Before()
    {
        var doc = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [doc]);
        var bom = newTestAnnotation("myId");
        parent.Insert(null, 0, [bom]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
        CollectionAssert.AreEqual(new List<INode> { bom, doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_One_After"/>
    [TestMethod]
    public void Single_Insert_One_After()
    {
        var doc = newTestAnnotation("cId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [doc]);
        var bom = newTestAnnotation("myId");
        parent.Insert(null, 1, [bom]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
        CollectionAssert.AreEqual(new List<INode> { doc, bom }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_Two_Before"/>
    [TestMethod]
    public void Single_Insert_Two_Before()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [docA, docB]);
        var bom = newTestAnnotation("myId");
        parent.Insert(null, 0, [bom]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
        CollectionAssert.AreEqual(new List<INode> { bom, docA, docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_Two_Between"/>
    [TestMethod]
    public void Single_Insert_Two_Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [docA, docB]);
        var bom = newTestAnnotation("myId");
        parent.Insert(null, 1, [bom]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
        CollectionAssert.AreEqual(new List<INode> { docA, bom, docB }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Insert_Two_After"/>
    [TestMethod]
    public void Single_Insert_Two_After()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [docA, docB]);
        var bom = newTestAnnotation("myId");
        parent.Insert(null, 2, [bom]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.AreSame(parent, bom.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(bom));
        CollectionAssert.AreEqual(new List<INode> { docA, docB, bom }, parent.GetAnnotations().ToList());
    }

    #endregion

    #region Remove

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Remove_Empty"/>
    [TestMethod]
    public void Single_Remove_Empty()
    {
        var parent = newLinkTestConcept("g");
        var bom = newTestAnnotation("myId");
        parent.Remove(null, [bom]);
        Assert.IsNull(bom.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(bom));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Remove_NotContained"/>
    [TestMethod]
    public void Single_Remove_NotContained()
    {
        var doc = newTestAnnotation("myC");
        var parent = newLinkTestConcept("cs");
        parent.Add(null, [doc]);
        var bom = newTestAnnotation("myId");
        parent.Remove(null, [bom]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Remove_Only"/>
    [TestMethod]
    public void Single_Remove_Only()
    {
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [bom]);
        parent.Remove(null, [bom]);
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Remove_First"/>
    [TestMethod]
    public void Single_Remove_First()
    {
        var doc = newTestAnnotation("cId");
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [bom, doc]);
        parent.Remove(null, [bom]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Remove_Last"/>
    [TestMethod]
    public void Single_Remove_Last()
    {
        var doc = newTestAnnotation("cId");
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [doc, bom]);
        parent.Remove(null, [bom]);
        Assert.AreSame(parent, doc.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { doc }, parent.GetAnnotations().ToList());
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.GenericAddInsertRemoveApiTests_Shapes.Single_Remove_Between"/>
    [TestMethod]
    public void Single_Remove_Between()
    {
        var docA = newTestAnnotation("cIdA");
        var docB = newTestAnnotation("cIdB");
        var bom = newTestAnnotation("myId");
        var parent = newLinkTestConcept("g");
        parent.Add(null, [docA, bom, docB]);
        parent.Remove(null, [bom]);
        Assert.AreSame(parent, docA.GetParent());
        Assert.AreSame(parent, docB.GetParent());
        Assert.IsNull(bom.GetParent());
        CollectionAssert.AreEqual(new List<INode> { docA, docB }, parent.GetAnnotations().ToList());
    }

    #endregion
}
