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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.Listener.Single;

[TestClass]
public class RemoveTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Empty()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var child = newLinkTestConcept("myId");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => parentNode.Remove(LinkTestConcept_containment_1_n, [child]));

        observer.AssertNone<ChildDeletedNotification>();
    }

    [TestMethod]
    public void Empty_Reflective()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var child = newLinkTestConcept("myId");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() =>
            parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { }));

        observer.AssertNone<ChildDeletedNotification>();
    }

    [TestMethod]
    public void NotContained()
    {
        var childA = newLinkTestConcept("myC");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var child = newLinkTestConcept("myId");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Remove(LinkTestConcept_containment_1_n, [child]);

        observer.AssertNone<ChildDeletedNotification>();
    }

    [TestMethod]
    public void Only()
    {
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { child });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => parentNode.Remove(LinkTestConcept_containment_1_n, [child]));

        observer.AssertNone<ChildDeletedNotification>();
    }

    [TestMethod]
    public void First()
    {
        var childA = newLinkTestConcept("cId");
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { child, childA });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Remove(LinkTestConcept_containment_1_n, [child]);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parentNode, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1_n, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void First_Reflective()
    {
        var childA = newLinkTestConcept("cId");
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { child, childA });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parentNode, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1_n, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void Last()
    {
        var childA = newLinkTestConcept("cId");
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA, child });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Remove(LinkTestConcept_containment_1_n, [child]);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parentNode, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1_n, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void Last_Reflective()
    {
        var childA = newLinkTestConcept("cId");
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA, child });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parentNode, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1_n, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void Between()
    {
        var childA = newLinkTestConcept("cIdA");
        var childB = newLinkTestConcept("cIdB");
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA, child, childB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Remove(LinkTestConcept_containment_1_n, [child]);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parentNode, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1_n, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void Between_Reflective()
    {
        var childA = newLinkTestConcept("cIdA");
        var childB = newLinkTestConcept("cIdB");
        var child = newLinkTestConcept("myId");
        var parentNode = newLinkTestConcept("cs");
        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA, child, childB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        parentNode.Set(LinkTestConcept_containment_1_n, new List<INode> { childA, childB });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parentNode, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_containment_1_n, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(child, notifications[0].DeletedChild);
    }
}
