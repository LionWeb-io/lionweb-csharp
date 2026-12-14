// Copyright 2026 TRUMPF Laser SE and other contributors
// 
// Licensed under the Apache License, Version 2.0 (the "License")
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

using Languages.Generated.V2024_1.TestLanguage;
using M1;
using M1.Derived;

[TestClass]
public class MoveDerivedTests
{
    [TestMethod]
    public void Detach()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNode = new LinkTestConcept("derivedNode");
        IPartitionInstance derivedPartition = new TestPartition("derivedPartition") { Links = [derivedNode] };

        derivedPartition.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNode, new GenericDerivation("typesystem", "cs"));

        // Act
        derivedNode.DetachFromParent();

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNode, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.IsEmpty(basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNode.GetBaseNodes());
        Assert.IsEmpty(derivedNode.GetDerivedNodes());

        Assert.IsEmpty(derivedPartition.GetBaseNodes());
        Assert.IsEmpty(derivedPartition.GetDerivedNodes());
        Assert.IsEmpty(derivedPartition.CollectBasePartitions());
        Assert.IsEmpty(derivedPartition.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToOtherDerivedPartition()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };
        derivedPartitionB.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        // Act
        derivedParent.Containment_0_1 = derivedNodeA;

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionB, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    
    [TestMethod]
    public void MoveToDifferentlyDerivedPartition()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };
        derivedPartitionB.SetPartitionDerivation(new TypesystemCs());

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Containment_0_1 = derivedNodeA);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    #region MoveToUnderivedPartition

    #region Single

    [TestMethod]
    public void MoveToUnderivedPartition_Single()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Containment_0_1 = derivedNodeA);

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_Single_Raw()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.SetContainmentRaw(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_1, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_Single_Reflective()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Set(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_1, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    #endregion

    #region Multiple

    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.AddContainment_0_n([derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.InsertContainment_0_n(0, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Raw_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.AddContainmentsRaw(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Raw_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.InsertContainmentsRaw(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, 0, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Generic_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Add(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Generic_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Insert(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, 0, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Multiple_Reflective()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedNodeA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Set(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, new List<IReadableNode> { derivedNodeA }));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    #endregion

    #region Multiple nested

    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.AddContainment_0_n([derivedParentA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.InsertContainment_0_n(0, [derivedParentA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Raw_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.AddContainmentsRaw(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Raw_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.InsertContainmentsRaw(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, 0, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Generic_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Add(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Generic_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Insert(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, 0, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_MultipleNested_Reflective()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new LinkTestConcept("derivedNodeA");
        var derivedParentA = new LinkTestConcept("derivedParentA") { Containment_0_1 = derivedNodeA };
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA") { Links = [derivedParentA] };

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Set(TestLanguageLanguage.Instance.LinkTestConcept_containment_0_n, new List<IReadableNode> { derivedNodeA }));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    #endregion

    #region Annotation

    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.AddAnnotations([derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.InsertAnnotations(0, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }
    
    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Raw_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.AddAnnotationsRaw(derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Raw_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.InsertAnnotationsRaw(0, derivedNodeA));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Generic_Add()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Add(null, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Generic_Insert()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Insert(null, 0, [derivedNodeA]));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    [TestMethod]
    public void MoveToUnderivedPartition_Annotation_Reflective()
    {
        // Arrange
        var baseNode = new LinkTestConcept("baseNode");
        IPartitionInstance basePartition = new TestPartition("basePartition") { Links = [baseNode] };

        var derivedNodeA = new TestAnnotation("derivedNodeA");
        IPartitionInstance derivedPartitionA = new TestPartition("derivedPartitionA").WithAnnotation(derivedNodeA);

        derivedPartitionA.SetPartitionDerivation(new GenericDerivation("typesystem", "cs"));

        baseNode.AddDerived(derivedNodeA, new GenericDerivation("typesystem", "cs"));

        var derivedParent = new LinkTestConcept("derivedParent");
        IPartitionInstance derivedPartitionB = new TestPartition("derivedPartitionB") { Links = [derivedParent] };

        // Act
        Assert.ThrowsExactly<DerivationMismatchException>(() => derivedParent.Set(null, new List<IReadableNode> { derivedNodeA }));

        // Assert
        Assert.IsEmpty(baseNode.GetBaseNodes());
        Assert.ContainsSingle(n => n == derivedNodeA, baseNode.GetDerivedNodes());

        Assert.IsEmpty(basePartition.GetBaseNodes());
        Assert.IsEmpty(basePartition.GetDerivedNodes());
        Assert.IsEmpty(basePartition.CollectBasePartitions());
        Assert.ContainsSingle(n => n.Derived == derivedPartitionA, basePartition.CollectDerivedPartitions());

        Assert.ContainsSingle(n => n == baseNode, derivedNodeA.GetBaseNodes());
        Assert.IsEmpty(derivedNodeA.GetDerivedNodes());

        Assert.IsEmpty(derivedPartitionA.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionA.GetDerivedNodes());
        Assert.ContainsSingle(n => n == basePartition, derivedPartitionA.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionA.CollectDerivedPartitions());

        Assert.IsEmpty(derivedPartitionB.GetBaseNodes());
        Assert.IsEmpty(derivedPartitionB.GetDerivedNodes());
        Assert.IsEmpty(derivedPartitionB.CollectBasePartitions());
        Assert.IsEmpty(derivedPartitionB.CollectDerivedPartitions());
    }

    #endregion


    #endregion
}