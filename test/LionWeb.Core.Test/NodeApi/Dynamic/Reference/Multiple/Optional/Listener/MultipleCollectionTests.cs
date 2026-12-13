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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Multiple.Optional.Listener;

[TestClass]
public class MultipleCollectionTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Array()
    {
        var source = newLinkTestConcept("src");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Add(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceAddedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].NewTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].NewTarget);
    }

    [TestMethod]
    public void Array_Reflective()
    {
        var source = newLinkTestConcept("src");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Set(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceAddedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].NewTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].NewTarget);
    }

    #region Insert

    [TestMethod]
    public void Insert_Empty()
    {
        var source = newLinkTestConcept("src");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Insert(LinkTestConcept_reference_0_n, 0, values);

        var notifications = observer.AssertOfType<ReferenceAddedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].NewTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].NewTarget);
    }

    [TestMethod]
    public void Insert_Two_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Insert(LinkTestConcept_reference_0_n, 1, values);

        var notifications = observer.AssertOfType<ReferenceAddedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].NewTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(2, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].NewTarget);
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Remove_ListMatchingType()
    {
        var source = newLinkTestConcept("src");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new List<DynamicNode> { valueA, valueB };
        source.Add(LinkTestConcept_reference_0_n, values);

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].DeletedTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(0, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].DeletedTarget);
    }

    [TestMethod]
    public void Remove_NonContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        observer.AssertNone<ReferenceDeletedNotification>();
    }

    [TestMethod]
    public void Remove_HalfContained()
    {
        var circleA = newLinkTestConcept("cA");
        var circleB = newLinkTestConcept("cB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, circleB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var valueA = newLinkTestConcept("sA");
        var values = new DynamicNode[] { valueA, circleA };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(1);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(circleA), notifications[0].DeletedTarget);
    }

    [TestMethod]
    public void Remove_Only()
    {
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { valueA, valueB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].DeletedTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(0, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].DeletedTarget);
    }

    [TestMethod]
    public void Remove_Last()
    {
        var circle = newLinkTestConcept("cId");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { circle, valueA, valueB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].DeletedTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].DeletedTarget);
    }

    [TestMethod]
    public void Remove_Between()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { circleA, valueA, valueB, circleB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(1, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].DeletedTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].DeletedTarget);
    }

    [TestMethod]
    public void Remove_Mixed()
    {
        var circleA = newLinkTestConcept("cIdA");
        var circleB = newLinkTestConcept("cIdB");
        var valueA = newLinkTestConcept("sA");
        var valueB = newLinkTestConcept("sB");
        var source = newLinkTestConcept("src");
        source.Set(LinkTestConcept_reference_0_n, new List<INode> { valueA, circleA, valueB, circleB });
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { source });
        var values = new DynamicNode[] { valueA, valueB };

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        source.Remove(LinkTestConcept_reference_0_n, values);

        var notifications = observer.AssertOfType<ReferenceDeletedNotification>(2);
        Assert.AreSame(source, notifications[0].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[0].Reference);
        Assert.AreEqual(0, notifications[0].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueA), notifications[0].DeletedTarget);
        Assert.AreSame(source, notifications[1].Parent);
        Assert.AreSame(LinkTestConcept_reference_0_n, notifications[1].Reference);
        Assert.AreEqual(1, notifications[1].Index);
        Assert.AreEqual(ReferenceTarget.FromNode(valueB), notifications[1].DeletedTarget);
    }

    #endregion
}
