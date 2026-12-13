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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Optional.Listener;

using Core.Notification.Partition;
using Notification;

[TestClass]
public class EmptyCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void EmptyArray()
    {
        var parent = newTestPartition("g");
        var values = Array.Empty<DynamicNode>();

        var notificationObserver = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(notificationObserver);

        parent.Add(TestPartition_links, values);

        Assert.AreEqual(0, notificationObserver.Count);
    }

    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parent = newTestPartition("g");
        var values = Array.Empty<DynamicNode>();

        var notificationObserver = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(notificationObserver);

        parent.Set(TestPartition_links, values);

        Assert.AreEqual(0, notificationObserver.Count);
    }

    [TestMethod]
    public void Insert_EmptyArray()
    {
        var parent = newTestPartition("g");
        var values = Array.Empty<DynamicNode>();

        var notificationObserver = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(notificationObserver);

        parent.Insert(TestPartition_links, 0, values);

        Assert.AreEqual(0, notificationObserver.Count);
    }

    [TestMethod]
    public void Remove_EmptyArray()
    {
        var parent = newTestPartition("g");
        var values = Array.Empty<DynamicNode>();

        var notificationObserver = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(notificationObserver);

        parent.Remove(TestPartition_links, values);

        Assert.AreEqual(0, notificationObserver.Count);
    }

    [TestMethod]
    public void EmptyList_Reset_Reflective()
    {
        var parent = newTestPartition("g");
        var child = newLinkTestConcept("myId");
        parent.Add(TestPartition_links, [child]);
        var values = new List<DynamicNode>();

        var notificationObserver = new NotificationObserver();
        parent.GetNotificationSender()!.ConnectTo(notificationObserver);

        parent.Set(TestPartition_links, values);

        var childDeletedNotification = (ChildDeletedNotification)notificationObserver.Notifications[0];
        Assert.AreEqual(1, notificationObserver.Count);
        Assert.AreSame(parent, childDeletedNotification.Parent);
        Assert.AreSame(TestPartition_links, childDeletedNotification.Containment);
        Assert.AreEqual(0, childDeletedNotification.Index);
        Assert.AreSame(child, childDeletedNotification.DeletedChild);
    }
}
