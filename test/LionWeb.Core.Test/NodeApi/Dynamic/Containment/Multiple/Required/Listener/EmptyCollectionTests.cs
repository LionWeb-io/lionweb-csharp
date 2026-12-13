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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Multiple.Required.Listener;

[TestClass]
public class EmptyCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void EmptyArray()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => parentNode.Add(LinkTestConcept_containment_1_n, values));

        observer.AssertNone<ChildAddedNotification>();
    }

    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        var values = new DynamicNode[0];
        Assert.ThrowsExactly<InvalidValueException>(
            () => parentNode.Set(LinkTestConcept_containment_1_n, values));

        observer.AssertNone<ChildAddedNotification>();
    }

    [TestMethod]
    public void Insert_EmptyArray()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => parentNode.Insert(LinkTestConcept_containment_1_n, 0, values));

        observer.AssertNone<ChildAddedNotification>();
    }

    [TestMethod]
    public void Remove_EmptyArray()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => parentNode.Remove(LinkTestConcept_containment_1_n, values));

        observer.AssertEmpty();
    }

    [TestMethod]
    public void EmptyList_Reset_Reflective()
    {
        var parentNode = newLinkTestConcept("cs");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { parentNode });
        var value = newLinkTestConcept("myId");
        parentNode.Add(LinkTestConcept_containment_1_n, [value]);

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        var values = new List<DynamicNode>();
        Assert.ThrowsExactly<InvalidValueException>(
            () => parentNode.Set(LinkTestConcept_containment_1_n, values));

        observer.AssertEmpty();
    }
}
