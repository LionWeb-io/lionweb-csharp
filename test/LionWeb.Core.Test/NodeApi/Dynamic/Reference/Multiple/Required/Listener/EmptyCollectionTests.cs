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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Required.Listener;

[TestClass]
public class EmptyCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void EmptyArray()
    {
        var source = newLinkTestConcept("mg");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => source.Add(LinkTestConcept_reference_1_n, values));

        observer.AssertNone<ReferenceAddedNotification>();
    }

    [TestMethod]
    public void EmptyArray_Reflective()
    {
        var source = newLinkTestConcept("mg");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => source.Set(LinkTestConcept_reference_1_n, new List<DynamicNode> { }));

        observer.AssertNone<ReferenceAddedNotification>();
    }

    [TestMethod]
    public void Insert_EmptyArray()
    {
        var source = newLinkTestConcept("mg");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => source.Insert(LinkTestConcept_reference_1_n, 0, values));

        observer.AssertNone<ReferenceAddedNotification>();
    }

    [TestMethod]
    public void Remove_EmptyArray()
    {
        var source = newLinkTestConcept("mg");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[0];

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => source.Remove(LinkTestConcept_reference_1_n, values));

        observer.AssertNone<ReferenceAddedNotification>();
    }

    [TestMethod]
    public void EmptyList_Reset_Reflective()
    {
        var source = newLinkTestConcept("mg");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var value = newLinkTestConcept("myId");
        source.Add(LinkTestConcept_reference_1_n, [value]);
        var values = new List<DynamicNode>();

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => source.Set(LinkTestConcept_reference_1_n, values));

        observer.AssertNone<ReferenceDeletedNotification>();
    }
}
