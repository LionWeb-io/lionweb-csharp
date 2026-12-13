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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Single.Listener;

[TestClass]
public class ListenerTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void ReferenceAdded_Optional()
    {
        var partition = newTestPartition("g");
        var source = newLinkTestConcept("g");
        partition.Add(TestPartition_links, [source]);
        var target = newLinkTestConcept("myId");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Set(LinkTestConcept_reference_0_1, target);

        var notifications = observer.AssertOfType<ReferenceAddedNotification>(1);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_1, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(target), notifications[0].NewTarget);
    }

    [TestMethod]
    public void ReferenceDeleted_Optional()
    {
        var partition = newTestPartition("g");
        var source = newLinkTestConcept("g");
        partition.Add(TestPartition_links, [source]);
        var target = newLinkTestConcept("myId");
        source.Set(LinkTestConcept_reference_0_1, target);

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Set(LinkTestConcept_reference_0_1, null);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(1);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_1, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(target), notifications[0].DeletedTarget);
    }

    [TestMethod]
    public void ReferenceChanged_Optional()
    {
        var partition = newTestPartition("g");
        var source = newLinkTestConcept("g");
        partition.Add(TestPartition_links, [source]);
        var oldTarget = newLinkTestConcept("oldTarget");
        source.Set(LinkTestConcept_reference_0_1, oldTarget);
        var newTarget = newLinkTestConcept("newTarget");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Set(LinkTestConcept_reference_0_1, newTarget);

        var notifications = observer.AssertOfType<ReferenceChangedNotification>(1);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_1, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(oldTarget), notifications[0].OldTarget);
        Assert.AreEqual(ReferenceTarget.FromNode(newTarget), notifications[0].NewTarget);
        observer.AssertNone<ReferenceAddedNotification>();
        observer.AssertNone<ReferenceDeletedNotification>();
    }

    [TestMethod]
    public void ReferenceAdded_Required_Reflective()
    {
        var partition = newTestPartition("g");
        var source = newLinkTestConcept("g");
        partition.Add(TestPartition_links, [source]);
        var target = newLinkTestConcept("myId");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Set(LinkTestConcept_reference_1, target);

        var notifications = observer.AssertOfType<ReferenceAddedNotification>(1);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_1, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(target), notifications[0].NewTarget);
    }

    [TestMethod]
    public void ReferenceDeleted_Required()
    {
        var partition = newTestPartition("g");
        var source = newLinkTestConcept("g");
        partition.Add(TestPartition_links, [source]);
        var target = newLinkTestConcept("myId");
        source.Set(LinkTestConcept_reference_1, target);

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => source.Set(LinkTestConcept_reference_1, null));

        observer.AssertNone<ReferenceDeletedNotification>();
    }

    [TestMethod]
    public void ReferenceChanged_Required()
    {
        var partition = newTestPartition("g");
        var source = newLinkTestConcept("g");
        partition.Add(TestPartition_links, [source]);
        var oldTarget = newLinkTestConcept("oldTarget");
        source.Set(LinkTestConcept_reference_1, oldTarget);
        var newTarget = newLinkTestConcept("newTarget");

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Set(LinkTestConcept_reference_1, newTarget);

        var notifications = observer.AssertOfType<ReferenceChangedNotification>(1);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_1, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(oldTarget), notifications[0].OldTarget);
        Assert.AreEqual(ReferenceTarget.FromNode(newTarget), notifications[0].NewTarget);
        observer.AssertNone<ReferenceAddedNotification>();
        observer.AssertNone<ReferenceDeletedNotification>();
    }
}
