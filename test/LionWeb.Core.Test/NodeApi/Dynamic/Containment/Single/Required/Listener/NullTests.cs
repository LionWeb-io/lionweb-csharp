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

using LionWeb.Core.Test.Notification;

namespace LionWeb.Core.Test.NodeApi.Dynamic.Containment.Single.Required.Listener;

[TestClass]
public class NullTests : DynamicTestLanguageTestsBase
{
    [TestMethod]
    public void Null()
    {
        var node = newLinkTestConcept("od");
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => node.Set(LinkTestConcept_containment_1, null));

        observer.AssertEmpty();
    }

    [TestMethod]
    public void Existing()
    {
        var node = newLinkTestConcept("od");
        node.Set(LinkTestConcept_containment_1, newLinkTestConcept("myId"));
        var partition = newTestPartition("g");
        partition.Set(TestPartition_links, new List<INode> { node });

        var observer = new NotificationObserver();
        partition.GetNotificationSender()!.ConnectTo(observer);

        Assert.ThrowsExactly<InvalidValueException>(() => node.Set(LinkTestConcept_containment_1, null));

        observer.AssertEmpty();
    }
}
