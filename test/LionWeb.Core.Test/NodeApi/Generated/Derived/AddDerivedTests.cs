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
using M1;
using M1.Derived;
using M1.Raw;
using Notification;

[TestClass]
public class AddDerivedTests
{
    [TestMethod]
    public void Annotation_AsBase()
    {
        // Arrange
        var baseNode = new TestAnnotation("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition").WithAnnotation(baseNode);
        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
   
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);
        
        derivedPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        baseNode.AddDerived(derivedNode, derivation);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserver.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame(baseNode, notification.BaseNode);
        Assert.AreSame(derivedNode, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationAddedNotification>(1).First());
    }
    
    [TestMethod]
    public void Annotation_AsDerived()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") {Links = [baseNode]};
        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
    
        var derivedNode =  new TestAnnotation("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition").WithAnnotation(derivedNode);
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);
        
        derivedPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        baseNode.AddDerived(derivedNode, derivation);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserver.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame(baseNode, notification.BaseNode);
        Assert.AreSame(derivedNode, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationAddedNotification>(1).First());
    }
    
    #region Floating

    [TestMethod]
    public void Floating()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        var derivedNode =  new LinkTestConcept("derivedNode");
        
        // Act
        baseNode.AddDerived(derivedNode, new GenericDerivation("typesystem", "cs"));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
    }
    
    [TestMethod]
    public void Floating_SelfDerived()
    {
        // Arrange
        var selfNode = new LinkTestConcept("baseNode");
        
        // Act
        selfNode.AddDerived(selfNode, new GenericDerivation("typesystem", "cs"));

        // Assert
        Assert.ContainsSingle(n => n == selfNode, selfNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == selfNode, selfNode.GetBaseNodes());
    }
    
    [TestMethod]
    public void Floating_MismatchedDerivedType()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        var derivedNode =  new LinkTestConcept("derivedNode");
        
        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => baseNode.AddDerived(derivedNode, new TypesystemCs()));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetBaseNodes());
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
    }
    
    [TestMethod]
    public void Floating_SecondDerived_EqualDerivation()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        var derivedNodeA =  new LinkTestConcept("derivedNodeA");
        var derivedNodeB =  new DataTypeTestConcept("derivedNodeB");
        
        // Act
        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));
        baseNode.AddDerived(derivedNodeB, new GenericDerivation("typesystem", "cs"));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        CollectionAssert.AreEqual(new List<IReadableNode> { derivedNodeA, derivedNodeB }, baseNode.GetDerivedNodes().ToList());
        
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        
        Assert.IsEmpty(derivedNodeB.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNodeB.GetBaseNodes());
    }
    
    [TestMethod]
    public void Floating_SecondDerived_SameDerivation()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        var derivedNodeA =  new LinkTestConcept("derivedNodeA");
        var derivedNodeB =  new DataTypeTestConcept("derivedNodeB");

        var derivation = new GenericDerivation("typesystem", "cs");
        
        // Act
        baseNode.AddDerived(derivedNodeA, derivation);
        baseNode.AddDerived(derivedNodeB, derivation);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        CollectionAssert.AreEqual(new List<IReadableNode> { derivedNodeA, derivedNodeB }, baseNode.GetDerivedNodes().ToList());
        
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        
        Assert.IsEmpty(derivedNodeB.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNodeB.GetBaseNodes());
    }
    
    [TestMethod]
    public void Floating_SecondBase_EqualDerivation()
    {
        // Arrange
        var baseNodeA = new LinkTestConcept("baseNodeA");
        var baseNodeB = new DataTypeTestConcept("baseNodeB");
        var derivedNode =  new LinkTestConcept("derivedNode");
        
        // Act
        baseNodeA.AddDerived(derivedNode, new GenericDerivation("typesystem", "cs"));
        baseNodeB.AddDerived(derivedNode, new GenericDerivation("typesystem", "cs"));

        // Assert
        Assert.IsEmpty(baseNodeA.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNodeA.GetDerivedNodes());
        
        Assert.IsEmpty(baseNodeB.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNodeB.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        CollectionAssert.AreEqual(new List<IReadableNode> { baseNodeA, baseNodeB }, derivedNode.GetBaseNodes().ToList());
    }
    
    [TestMethod]
    public void Floating_SecondBase_SameDerivation()
    {
        // Arrange
        var baseNodeA = new LinkTestConcept("baseNodeA");
        var baseNodeB = new DataTypeTestConcept("baseNodeB");
        var derivedNode =  new LinkTestConcept("derivedNode");

        var derivation = new GenericDerivation("typesystem", "cs");

        // Act
        baseNodeA.AddDerived(derivedNode, derivation);
        baseNodeB.AddDerived(derivedNode, derivation);

        // Assert
        Assert.IsEmpty(baseNodeA.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNodeA.GetDerivedNodes());
        
        Assert.IsEmpty(baseNodeB.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNodeB.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        CollectionAssert.AreEqual(new List<IReadableNode> { baseNodeA, baseNodeB }, derivedNode.GetBaseNodes().ToList());
    }
    
    [TestMethod]
    public void Floating_SecondBase_DifferentDerivation()
    {
        // Arrange
        var baseNodeA = new LinkTestConcept("baseNodeA");
        var baseNodeB = new DataTypeTestConcept("baseNodeB");
        var derivedNode =  new LinkTestConcept("derivedNode");
        
        baseNodeA.AddDerived(derivedNode, new GenericDerivation("A", "cs"));
        
        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => baseNodeB.AddDerived(derivedNode, new GenericDerivation("B", "cs")));

        // Assert
        Assert.IsEmpty(baseNodeA.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNodeA.GetDerivedNodes());
        
        Assert.IsEmpty(baseNodeB.GetBaseNodes());
        Assert.IsEmpty(baseNodeB.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNodeA, derivedNode.GetBaseNodes());
    }
    
    #endregion

    #region Partition

    [TestMethod]
    public void Partition()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") {Links = [baseNode]};
        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        derivedPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        baseNode.AddDerived(derivedNode, derivation);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserver.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame(baseNode, notification.BaseNode);
        Assert.AreSame(derivedNode, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationAddedNotification>(1).First());
    }

    [TestMethod]
    public void Partition_Raw()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") {Links = [baseNode]};
        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        derivedPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        baseNode.AddDerivedRaw(derivedNode, derivation);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(baseObserver.Notifications);
        Assert.IsEmpty(derivedObserver.Notifications);
    }

    [TestMethod]
    public void Partition_ContainingSelfDerived()
    {
        // Arrange
        var selfNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance selfPartition = new TestPartition("derivedPartition") {Links = [selfNode]};
        var observer = new NotificationObserver();
        selfPartition.GetNotificationSender()!.ConnectTo(observer);

        selfPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        selfNode.AddDerived(selfNode, derivation);

        // Assert
        Assert.ContainsSingle(n => n == selfNode, selfNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == selfNode, selfNode.GetDerivedNodes());
        
        Assert.IsEmpty(selfPartition.GetBaseNodes());
        Assert.IsEmpty(selfPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == selfPartition, selfPartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == selfPartition, selfPartition.CollectDerivedPartitions());
        
        var notification = observer.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame(selfNode, notification.BaseNode);
        Assert.AreSame(selfNode, notification.DerivedNode);
        Assert.AreSame(selfPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
    }

    [TestMethod]
    public void Partition_AsDerived()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") {Links = [baseNode]};
        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
        
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition");
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        derivedPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        baseNode.AddDerived((TestPartition)derivedPartition, derivation);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedPartition, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartition.CollectDerivedPartitions());
        
        Assert.ContainsSingle(n => n == baseNode, derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserver.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame(baseNode, notification.BaseNode);
        Assert.AreSame((IWritableNode)derivedPartition, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationAddedNotification>(1).First());
    }

    [TestMethod]
    public void Partition_AsBase()
    {
        // Arrange
        IPartitionInstance basePartition = new TestPartition("basePartition");
        var baseObserver = new NotificationObserver();
        basePartition.GetNotificationSender()!.ConnectTo(baseObserver);
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        derivedPartition.SetPartitionDerivation(new TypesystemJava());
        
        // Act
        var derivation = new TypesystemJava();
        ((TestPartition)basePartition).AddDerived(derivedNode, derivation);

        // Assert
        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartition, basePartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        var notification = baseObserver.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame((IWritableNode)basePartition, notification.BaseNode);
        Assert.AreSame(derivedNode, notification.DerivedNode);
        Assert.AreSame(derivedPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
        
        Assert.AreSame(notification, derivedObserver.AssertOfType<DerivationAddedNotification>(1).First());
    }

    [TestMethod]
    public void Partition_AsSelfDerived()
    {
        // Arrange
        IPartitionInstance selfPartition = new TestPartition("derivedPartition");

        selfPartition.SetPartitionDerivation(new TypesystemJava());
        var observer = new NotificationObserver();
        selfPartition.GetNotificationSender()!.ConnectTo(observer);
        
        // Act
        var derivation = new TypesystemJava();
        ((TestPartition)selfPartition).AddDerived((TestPartition)selfPartition, derivation);

        // Assert
        Assert.ContainsSingle(n => n == selfPartition, selfPartition.GetDerivedNodes());
        Assert.ContainsSingle(n => n.Derived == selfPartition, selfPartition.CollectDerivedPartitions());
        Assert.ContainsSingle(n => n == selfPartition, selfPartition.GetBaseNodes());
        Assert.ContainsSingle(n => n == selfPartition, selfPartition.CollectBasePartitions());
        
        var notification = observer.AssertOfType<DerivationAddedNotification>(1).First();
        Assert.AreSame((IWritableNode)selfPartition, notification.BaseNode);
        Assert.AreSame((IWritableNode)selfPartition, notification.DerivedNode);
        Assert.AreSame(selfPartition, notification.DerivedPartition);
        Assert.AreSame(derivation, notification.Derivation);
    }

    [TestMethod]
    public void Partition_UnsetDerivation()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => baseNode.AddDerived(derivedNode, new GenericDerivation("typesystem", "cs")));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.IsEmpty(derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void Partition_MismatchDerivation()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        
        derivedPartition.SetPartitionDerivation(new GenericDerivation("A", "cs"));
        var derivedObserver = new NotificationObserver();
        derivedPartition.GetNotificationSender()!.ConnectTo(derivedObserver);

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => baseNode.AddDerived(derivedNode, new GenericDerivation("B", "cs")));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.IsEmpty(baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.IsEmpty(derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
        
        Assert.IsEmpty(derivedObserver.Notifications);
    }

    [TestMethod]
    public void Partition_ResetDerivation_Mismatch()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        
        derivedPartition.SetPartitionDerivation(new GenericDerivation("A", "cs"));
        baseNode.AddDerived(derivedNode, new GenericDerivation("A", "cs"));
        
        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedPartition.SetPartitionDerivation(new GenericDerivation("B", "cs")));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
    }

    [TestMethod]
    public void Partition_ResetDerivation_Removed()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        
        var derivedNode =  new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") {Links = [derivedNode]};
        
        derivedPartition.SetPartitionDerivation(new GenericDerivation("A", "cs"));
        baseNode.AddDerived(derivedNode, new GenericDerivation("A", "cs"));
        
        // Act
        derivedNode.DetachFromParent();

        derivedPartition.SetPartitionDerivation(new GenericDerivation("B", "cs"));
        
        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());
        
        Assert.IsEmpty(derivedNode.GetDerivedNodes());
        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        
        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
    }

    #endregion
    
}
