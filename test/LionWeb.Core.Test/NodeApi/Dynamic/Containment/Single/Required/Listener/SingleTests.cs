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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required.Listener;

[TestClass]
public class SingleTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Single()
    {
        var node = newLinkTestConcept("od");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });
        var child = newLinkTestConcept("myId");

        var notificationObserver = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(notificationObserver);

        node.Set(LinkTestConcept_containment_1, child);

        Assert.IsInstanceOfType<ChildAddedNotification>(notificationObserver.Notifications[0]);
        Assert.AreEqual(1, notificationObserver.Count);
    }

    [TestMethod]
    public void Setter()
    {
        var node = newLinkTestConcept("od");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });
        var child = newLinkTestConcept("myId");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        node.Set(LinkTestConcept_containment_1, child);

        var notifications = observer.AssertOfType<ChildAddedNotification>(1);
        Assert.AreSame(node, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].NewChild);
    }

    [TestMethod]
    public void FromOtherParent()
    {
        var node = newLinkTestConcept("od");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });
        var child = newLinkTestConcept("myId");
        var oldParent = newLinkTestConcept("oldParent");
        oldParent.Set(LinkTestConcept_containment_1, child);

        var notificationObserver = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(notificationObserver);

        node.Set(LinkTestConcept_containment_1, child);

        Assert.IsInstanceOfType<ChildAddedNotification>(notificationObserver.Notifications[0]);
        Assert.AreEqual(1, notificationObserver.Count);
    }

    [TestMethod]
    public void FromOtherParent_Replace()
    {
        var replacedChild = newLinkTestConcept("replaced");
        var node = newLinkTestConcept("od");
        node.Set(LinkTestConcept_containment_1, replacedChild);
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });
        var child = newLinkTestConcept("myId");
        var oldParent = newLinkTestConcept("oldParent");
        oldParent.Set(LinkTestConcept_containment_1, child);

        var notificationObserver = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(notificationObserver);

        node.Set(LinkTestConcept_containment_1, child);

        Assert.IsInstanceOfType<ChildReplacedNotification>(notificationObserver.Notifications[0]);
        Assert.AreEqual(1, notificationObserver.Count);
    }

    [TestMethod]
    public void FromSameParent()
    {
        var child = newLinkTestConcept("myId");
        var node = newLinkTestConcept("od");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        node.Set(LinkTestConcept_containment_1, child);

        var notifications = observer.AssertOfType<ChildMovedFromOtherContainmentInSameParentNotification>(1);
        Assert.AreSame(LinkTestConcept_containment_0_n, notifications[0].OldContainment);
        Assert.AreEqual(0, notifications[0].OldIndex);
        Assert.AreSame(node, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1, notifications[0].NewContainment);
        Assert.AreEqual(0, notifications[0].NewIndex);
        Assert.AreEqual(child, notifications[0].MovedChild);
    }

    [TestMethod]
    public void FromSameParent_Replace()
    {
        var replacedChild = newLinkTestConcept("replacedChild");
        var child = newLinkTestConcept("myId");
        var node = newLinkTestConcept("od");
        node.Set(LinkTestConcept_containment_0_n, new List<INode> { child });
        node.Set(LinkTestConcept_containment_1, replacedChild);
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        node.Set(LinkTestConcept_containment_1, child);

        var notifications = observer.AssertOfType<ChildMovedAndReplacedFromOtherContainmentInSameParentNotification>(1);
        Assert.AreSame(LinkTestConcept_containment_0_n, notifications[0].OldContainment);
        Assert.AreEqual(0, notifications[0].OldIndex);
        Assert.AreSame(node, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1, notifications[0].NewContainment);
        Assert.AreEqual(0, notifications[0].NewIndex);
        Assert.AreEqual(child, notifications[0].MovedChild);
        Assert.AreEqual(replacedChild, notifications[0].ReplacedChild);
    }

    #region existing

    [TestMethod]
    public void Existing()
    {
        var oldChild = newLinkTestConcept("old");
        var node = newLinkTestConcept("g");
        node.Set(LinkTestConcept_containment_1, oldChild);
        var child = newLinkTestConcept("myId");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        node.Set(LinkTestConcept_containment_1, child);

        var notifications = observer.AssertOfType<ChildReplacedNotification>(1);
        Assert.AreSame(node, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].NewChild);
        Assert.AreEqual(oldChild, notifications[0].ReplacedChild);
    }

    [TestMethod]
    public void Existing_Same()
    {
        var oldChild = newLinkTestConcept("old");
        var node = newLinkTestConcept("g");
        node.Set(LinkTestConcept_containment_1, oldChild);
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        node.Set(LinkTestConcept_containment_1, oldChild);

        observer.AssertEmpty();
    }

    #endregion
}
