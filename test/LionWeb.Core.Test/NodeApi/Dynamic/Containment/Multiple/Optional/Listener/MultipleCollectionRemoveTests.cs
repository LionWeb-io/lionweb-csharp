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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional.Listener;

[TestClass]
public class MultipleCollectionRemoveTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ListMatchingType()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(0, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void ListMatchingType_Reflective()
    {
        var parent = newTestPartition("g");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode>() { valueA, valueB };
        parent.Add(TestPartition_links, values);

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Set(TestPartition_links, new List<INode> { });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(0, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void NonContained()
    {
        var childA = newLinkTestConcept("cA");
        var childB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { childA, childB });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        observer.AssertNone<ChildDeletedNotification>();
    }

    [TestMethod]
    public void HalfContained()
    {
        var childA = newLinkTestConcept("cA");
        var childB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { childA, childB });
        var valueA = newLinkTestConcept("sA");
        var values = new DynamicNode[] { valueA, childA };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(childA, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void HalfContained_Reflective()
    {
        var childA = newLinkTestConcept("cA");
        var childB = newLinkTestConcept("cB");
        var parent = newTestPartition("cs");
        parent.Set(TestPartition_links, new List<INode> { childA, childB });
        var valueA = newLinkTestConcept("sA");
        var values = new DynamicNode[] { valueA, childA };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Set(TestPartition_links, new List<INode> { childB });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(1);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(childA, notifications[0].DeletedChild);
    }

    [TestMethod]
    public void Only()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(0, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Only_Reflective()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Set(TestPartition_links, new List<INode> { });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(0, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Last()
    {
        var child = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { child, valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Last_Reflective()
    {
        var child = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { child, valueA, valueB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Set(TestPartition_links, new List<INode> { child });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Between()
    {
        var childA = newLinkTestConcept("cIdA");
        var childB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { childA, valueA, valueB, childB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Between_Reflective()
    {
        var childA = newLinkTestConcept("cIdA");
        var childB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { childA, valueA, valueB, childB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Set(TestPartition_links, new List<INode> { childA, childB });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Mixed()
    {
        var childA = newLinkTestConcept("cIdA");
        var childB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, childA, valueB, childB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Remove(TestPartition_links, values);

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }

    [TestMethod]
    public void Mixed_Reflective()
    {
        var childA = newLinkTestConcept("cIdA");
        var childB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var parent = newTestPartition("g");
        parent.Set(TestPartition_links, new List<INode> { valueA, childA, valueB, childB });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(observer);

        parent.Set(TestPartition_links, new List<INode> { childA, childB });

        var notifications = observer.AssertOfType<ChildDeletedNotification>(2);
        Assert.AreSame(parent, notifications[0].Parent);
        Assert.AreSame(TestPartition_links, notifications[0].Containment);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(valueA, notifications[0].DeletedChild);
        Assert.AreSame(parent, notifications[1].Parent);
        Assert.AreSame(TestPartition_links, notifications[1].Containment);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(valueB, notifications[1].DeletedChild);
    }
}
