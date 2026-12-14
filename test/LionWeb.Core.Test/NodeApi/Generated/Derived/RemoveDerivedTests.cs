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

namespace LionWeb.Core.Test.NodeApi.Generated.Derived;

using Core.Notification.Partition;
using Languages.Generated.V2024_1.TestLanguage;
using M1.Derived;
using M1.Raw;
using Notification;

[TestClass]
public class RemoveDerivedTests
{
    #region Floating

    [TestMethod]
    public void Floating()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        var derivedNode = new LinkTestConcept("derivedNode");

        baseNode.AddDerived(derivedNode, new GenericDerivation("typesystem", "cs"));

        // Act
        baseNode.RemoveDerived(derivedNode);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());

        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.IsEmpty(derivedNode.GetBaseNodes());
    }

    [TestMethod]
    public void Floating_Empty()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        var derivedNode = new LinkTestConcept("derivedNode");

        // Act
        baseNode.RemoveDerived(derivedNode);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());

        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.IsEmpty(derivedNode.GetBaseNodes());
    }

    #endregion

    #region Partition

    [TestMethod]
    public void Partition()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNode = new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") { Links = [derivedNode] };

        derivedPartition.SetPartitionDerivation(new TypesystemJava());

        var derivation = new TypesystemJava();
        baseNode.AddDerived(derivedNode, derivation);

        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        // Act
        baseNode.RemoveDerived(derivedNode);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.IsEmpty(basePartition.CollectDerivedPartitions());

        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.IsEmpty(derivedNode.GetBaseNodes());

        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserver.AssertOfType<DerivationRemovedNotification>(1).First();
        Assert.AreSame(baseNode, notification.BaseNode);
        Assert.AreSame(derivedNode, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationRemovedNotification>(1).First());
    }

    [TestMethod]
    public void Partition_Raw()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNode = new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") { Links = [derivedNode] };

        derivedPartition.SetPartitionDerivation(new TypesystemJava());

        var derivation = new TypesystemJava();
        baseNode.AddDerived(derivedNode, derivation);

        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        // Act
        baseNode.RemoveDerivedRaw(derivedNode);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.IsEmpty(basePartition.CollectDerivedPartitions());

        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.IsEmpty(derivedNode.GetBaseNodes());

        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(baseObserver.Notifications);
        Assert.IsEmpty(derivedObserver.Notifications);
    }

    [TestMethod]
    public void Partition_TwoBases()
    {
        // Arrange
        var baseNodeA = new LinkTestConcept("baseNodeA");
        IPartitionInstance basePartitionA = new TestPartition("basePartitionA") { Links = [baseNodeA] };

        var baseNodeB = new LinkTestConcept("baseNodeB");
        IPartitionInstance basePartitionB = new TestPartition("basePartitionB") { Links = [baseNodeB] };

        var derivedNode = new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") { Links = [derivedNode] };

        derivedPartition.SetPartitionDerivation(new TypesystemJava());

        var derivation = new TypesystemJava();
        baseNodeA.AddDerived(derivedNode, derivation);
        baseNodeB.AddDerived(derivedNode, derivation);

        var baseObserverA = new NotificationObserver();
        basePartitionA.GetNotificationSender()!.ConnectTo(baseObserverA);
        var baseObserverB = new NotificationObserver();
        basePartitionB.GetNotificationSender()!.ConnectTo(baseObserverB);
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        // Act
        baseNodeA.RemoveDerived(derivedNode);

        // Assert
        Assert.IsEmpty(baseNodeA.GetBaseNodes());
        Assert.IsEmpty(baseNodeA.GetDerivedNodes());

        Assert.IsEmpty(basePartitionA.GetBaseNodes());
        Assert.IsEmpty(basePartitionA.GetDerivedNodes());
        Assert.IsEmpty(basePartitionA.CollectBasePartitions());
        Assert.IsEmpty(basePartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(baseNodeB.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNodeB.GetDerivedNodes());

        Assert.IsEmpty(basePartitionB.GetBaseNodes());
        Assert.IsEmpty(basePartitionB.GetDerivedNodes());
        Assert.IsEmpty(basePartitionB.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartitionB.CollectDerivedPartitions());

        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNodeB, derivedNode.GetBaseNodes());

        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartitionB, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserverA.AssertOfType<DerivationRemovedNotification>(1).First();
        Assert.AreSame(baseNodeA, notification.BaseNode);
        Assert.AreSame(derivedNode, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationRemovedNotification>(1).First());
        
        Assert.IsEmpty(baseObserverB.Notifications);
    }

    #endregion
}