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

using LionWeb.Core.Notification.Partition;
using LionWeb.Core.Test.Notification;

namespace LionWeb.Core.Test.NodeApi.Dynamic.Annotation.Listener.Single;

[TestClass]
public class InsertTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Empty()
    {
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(0, [annotation]);

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void One_Before()
    {
        var existing = newTestAnnotation("cId");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(0, [annotation]);

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void One_Before_Reflective()
    {
        var existing = newTestAnnotation("cId");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { annotation, existing });

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void One_After()
    {
        var existing = newTestAnnotation("cId");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(1, [annotation]);

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void One_After_Reflective()
    {
        var existing = newTestAnnotation("cId");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existing]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { existing, annotation });

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void Two_Before()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(0, [annotation]);

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void Two_Before_Reflective()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { annotation, existingA, existingB });

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void Two_Between()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(1, [annotation]);

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void Two_Between_Reflective()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { existingA, annotation, existingB });

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void Two_After()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(2, [annotation]);

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(2, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void Two_After_Reflective()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { existingA, existingB, annotation });

        var notifications = observer.AssertOfType<AnnotationAddedNotification>(1);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(2, notifications[0].Index);
        Assert.AreEqual(annotation, notifications[0].NewAnnotation);
    }

    [TestMethod]
    public void FromOtherParent()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");
        var oldParent = newLinkTestConcept("oldParent");
        oldParent.AddAnnotations([newTestAnnotation("doc"), annotation]);

        var partition = newTestPartition("partition");

        partition.Set(TestPartition_links, new List<INode> { parent, oldParent });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(2, [annotation]);

        var notifications = observer.AssertOfType<AnnotationMovedFromOtherParentNotification>(1);
        Assert.AreSame(oldParent, notifications[0].OldParent);
        Assert.AreEqual(1, notifications[0].OldIndex);
        Assert.AreSame(child, notifications[0].NewParent);
        Assert.AreEqual(2, notifications[0].NewIndex);
        Assert.AreEqual(annotation, notifications[0].MovedAnnotation);
    }

    [TestMethod]
    public void FromOtherParent_Reflective()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        child.AddAnnotations([existingA, existingB]);
        var annotation = newTestAnnotation("myId");
        var oldParent = newLinkTestConcept("oldParent");
        oldParent.AddAnnotations([newTestAnnotation("doc"), annotation]);

        var partition = newTestPartition("partition");

        partition.Set(TestPartition_links, new List<INode> { parent, oldParent });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { existingA, existingB, annotation });

        var notifications = observer.AssertOfType<AnnotationMovedFromOtherParentNotification>(1);
        Assert.AreSame(oldParent, notifications[0].OldParent);
        Assert.AreEqual(1, notifications[0].OldIndex);
        Assert.AreSame(child, notifications[0].NewParent);
        Assert.AreEqual(2, notifications[0].NewIndex);
        Assert.AreEqual(annotation, notifications[0].MovedAnnotation);
    }

    [TestMethod]
    public void FromSameParent()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        var annotation = newTestAnnotation("myId");
        child.AddAnnotations([existingA, annotation, existingB]);

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(2, [annotation]);

        var notifications = observer.AssertOfType<AnnotationMovedInSameParentNotification>(1);
        Assert.AreEqual(1, notifications[0].OldIndex);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(2, notifications[0].NewIndex);
        Assert.AreEqual(annotation, notifications[0].MovedAnnotation);
    }

    [TestMethod]
    public void FromSameParent_Reflective()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        var annotation = newTestAnnotation("myId");
        child.AddAnnotations([existingA, annotation, existingB]);

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { existingA, existingB, annotation });

        var notifications = observer.AssertOfType<AnnotationMovedInSameParentNotification>(1);
        Assert.AreEqual(1, notifications[0].OldIndex);
        Assert.AreSame(child, notifications[0].Parent);
        Assert.AreEqual(2, notifications[0].NewIndex);
        Assert.AreEqual(annotation, notifications[0].MovedAnnotation);
    }

    [TestMethod]
    public void FromSameParent_NoOp()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        var annotation = newTestAnnotation("myId");
        child.AddAnnotations([existingA, annotation, existingB]);

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.InsertAnnotations(1, [annotation]);

        observer.AssertNone<AnnotationMovedInSameParentNotification>();
    }

    [TestMethod]
    public void FromSameParent_NoOp_Reflective()
    {
        var existingA = newTestAnnotation("cIdA");
        var existingB = newTestAnnotation("cIdB");
        var child = newLinkTestConcept("g");
        var parent = newTestPartition("parent");
        parent.Set(TestPartition_links, new List<INode> { child });
        var annotation = newTestAnnotation("myId");
        child.AddAnnotations([existingA, annotation, existingB]);

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        child.Set(null, new List<INode> { existingA, annotation, existingB });

        observer.AssertNone<AnnotationMovedInSameParentNotification>();
    }
}
