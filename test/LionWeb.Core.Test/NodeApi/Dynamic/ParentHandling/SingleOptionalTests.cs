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

namespace LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling;

using Set = Languages.Generated.V2023_1.LanguageWithLionWebNamedConcepts.Set;

[TestClass]
public class SingleOptionalTests : DynamicTestLanguageTestsBase
{
    #region SameInOtherInstance

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_SameInOtherInstance_Reflective"/>
    [TestMethod]
    public void SameInOtherInstance()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_0_1, child);
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_0_1));
        Assert.IsNull(source.Get(LinkTestConcept_containment_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_SameInOtherInstance_detach_Reflective"/>
    [TestMethod]
    public void SameInOtherInstance_detach()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_0_1, child);
        var orphan = newLinkTestConcept("o");
        var target = newLinkTestConcept("tgt");
        target.Set(LinkTestConcept_containment_0_1, orphan);

        target.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_containment_0_1));
        Assert.IsNull(source.Get(LinkTestConcept_containment_0_1));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion

    #region other

    /// <remarks>The generated counterpart in NodeApi/Generated is a copy-paste duplicate of SameInOtherInstance; this version tests the intended "other containment in other instance" scenario.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_Other_Reflective"/>
    [TestMethod]
    public void Other()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_0_1, child);
        var target = newLinkTestConcept("tgt");

        target.Set(LinkTestConcept_otherContainment_0_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_otherContainment_0_1));
        Assert.IsNull(source.Get(LinkTestConcept_containment_0_1));
    }

    /// <remarks>The generated counterpart in NodeApi/Generated is a copy-paste duplicate of SameInOtherInstance; this version tests the intended "other containment in other instance" scenario.</remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_Other_detach_Reflective"/>
    [TestMethod]
    public void Other_detach()
    {
        var child = newLinkTestConcept("myId");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_containment_0_1, child);
        var orphan = newLinkTestConcept("o");
        var target = newLinkTestConcept("tgt");
        target.Set(LinkTestConcept_otherContainment_0_1, orphan);

        target.Set(LinkTestConcept_otherContainment_0_1, child);

        Assert.AreSame(target, child.GetParent());
        Assert.AreSame(child, target.Get(LinkTestConcept_otherContainment_0_1));
        Assert.IsNull(source.Get(LinkTestConcept_containment_0_1));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion

    #region otherInSameInstance

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_OtherInSameInstance_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_1, child);

        parent.Set(LinkTestConcept_otherContainment_0_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_otherContainment_0_1));
        Assert.IsNull(parent.Get(LinkTestConcept_containment_0_1));
    }

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_OtherInSameInstance_detach_Reflective"/>
    [TestMethod]
    public void OtherInSameInstance_detach()
    {
        var child = newLinkTestConcept("myId");
        var orphan = newLinkTestConcept("o");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_1, child);
        parent.Set(LinkTestConcept_otherContainment_0_1, orphan);

        parent.Set(LinkTestConcept_otherContainment_0_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_otherContainment_0_1));
        Assert.IsNull(parent.Get(LinkTestConcept_containment_0_1));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion

    #region sameInSameInstance

    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_SameInSameInstance_Reflective"/>
    [TestMethod]
    public void SameInSameInstance()
    {
        var child = newLinkTestConcept("myId");
        var parent = newLinkTestConcept("src");
        parent.Set(LinkTestConcept_containment_0_1, child);

        parent.Set(LinkTestConcept_containment_0_1, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.AreSame(child, parent.Get(LinkTestConcept_containment_0_1));
    }

    #endregion

    #region annotation

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_ToAnnotation"/>
    [TestMethod]
    public void ToAnnotation()
    {
        var child = newTestAnnotation("myId");
        var source = newTestAnnotation("src");
        source.Set(TestAnnotation_containment, child);
        var target = newLinkTestConcept("tgt");

        target.AddAnnotations([child]);

        Assert.AreSame(target, child.GetParent());
        Assert.IsTrue(target.GetAnnotations().Contains(child));
        Assert.IsFalse(source.GetAnnotations().Contains(child));
        Assert.IsNull(source.Get(TestAnnotation_containment));
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_ToAnnotation_Reflective"/>
    [TestMethod]
    public void ToAnnotation_Reflective()
    {
        var child = newTestAnnotation("myId");
        var source = newTestAnnotation("src");
        source.Set(TestAnnotation_containment, child);
        var target = newLinkTestConcept("tgt");

        target.Set(null, new List<INode> { child });

        Assert.AreSame(target, child.GetParent());
        Assert.IsTrue(target.GetAnnotations().Contains(child));
        Assert.IsFalse(source.GetAnnotations().Contains(child));
        Assert.IsNull(source.Get(TestAnnotation_containment));
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Annotation_ToSingleOptional_Reflective"/>
    [TestMethod]
    public void Annotation_ToSingleOptional_Reflective()
    {
        var child = newTestAnnotation("myId");
        var source = newLinkTestConcept("src");
        source.AddAnnotations([child]);
        var target = newTestAnnotation("tgt");

        target.Set(TestAnnotation_containment, child);

        Assert.AreSame(target, child.GetParent());
        Assert.IsFalse(source.GetAnnotations().Contains(child));
        Assert.AreSame(child, target.Get(TestAnnotation_containment));
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Annotation_ToSingleOptional_detach_Reflective"/>
    [TestMethod]
    public void Annotation_ToSingleOptional_detach_Reflective()
    {
        var child = newTestAnnotation("myId");
        var orphan = newTestAnnotation("o");
        var source = newLinkTestConcept("src");
        source.AddAnnotations([child]);
        var target = newTestAnnotation("tgt");
        target.Set(TestAnnotation_containment, orphan);

        target.Set(TestAnnotation_containment, child);

        Assert.AreSame(target, child.GetParent());
        Assert.IsFalse(source.GetAnnotations().Contains(child));
        Assert.AreSame(child, target.Get(TestAnnotation_containment));
        Assert.IsNull(orphan.GetParent());
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_ToAnnotation_SameInstance"/>
    [TestMethod]
    public void ToAnnotation_SameInstance()
    {
        var child = newTestAnnotation("myId");
        var parent = newTestAnnotation("src");
        parent.Set(TestAnnotation_containment, child);

        parent.AddAnnotations([child]);

        Assert.AreSame(parent, child.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(child));
        Assert.IsNull(parent.Get(TestAnnotation_containment));
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Optional_ToAnnotation_SameInstance_Reflective"/>
    [TestMethod]
    public void ToAnnotation_SameInstance_Reflective()
    {
        var child = newTestAnnotation("myId");
        var parent = newTestAnnotation("src");
        parent.Set(TestAnnotation_containment, child);

        parent.Set(null, new List<INode> { child });

        Assert.AreSame(parent, child.GetParent());
        Assert.IsTrue(parent.GetAnnotations().Contains(child));
        Assert.IsNull(parent.Get(TestAnnotation_containment));
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Annotation_ToSingleOptional_SameInstance_Reflective"/>
    [TestMethod]
    public void Annotation_ToSingleOptional_SameInstance_Reflective()
    {
        var child = newTestAnnotation("myId");
        var parent = newTestAnnotation("src");
        parent.AddAnnotations([child]);

        parent.Set(TestAnnotation_containment, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(child));
        Assert.AreSame(child, parent.Get(TestAnnotation_containment));
    }

    /// <remarks>
    /// The Shapes test uses <c>Documentation</c>, which is both an annotation and a valid containment child of <c>Geometry.documentation</c>.
    /// Here, <c>TestAnnotation</c> plays that role: it can annotate any node, and is a valid child of the single optional containment <c>TestAnnotation.containment</c> (type <c>Node</c>).
    /// Thus, the source parent is a <c>TestAnnotation</c> instance instead of a <c>Geometry</c>/<c>OffsetDuplicate</c>.
    /// </remarks>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.Dynamic.ParentHandling.SingleTests_Shapes.Annotation_ToSingleOptional_SameInstance_detach_Reflective"/>
    [TestMethod]
    public void Annotation_ToSingleOptional_SameInstance_detach_Reflective()
    {
        var child = newTestAnnotation("myId");
        var orphan = newTestAnnotation("o");
        var parent = newTestAnnotation("src");
        parent.Set(TestAnnotation_containment, orphan);
        parent.AddAnnotations([child]);

        parent.Set(TestAnnotation_containment, child);

        Assert.AreSame(parent, child.GetParent());
        Assert.IsFalse(parent.GetAnnotations().Contains(child));
        Assert.AreSame(child, parent.Get(TestAnnotation_containment));
        Assert.IsNull(orphan.GetParent());
    }

    #endregion
}
