// Copyright 2025 TRUMPF Laser SE and other contributors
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

namespace LionWeb.Core;

using M1;
using M1.Derived;
using M3;
using Notification.Partition;
using Notification.Pipe;

/// Instance of an <see cref="Concept.Partition"/>.
/// <inheritdoc />
public interface IPartitionInstance : IConceptInstance
{
    /// <summary>
    /// This partition's <see cref="IDerivation"/>, if any.
    /// </summary>

    IDerivation? GetPartitionDerivation() => null;
    
    /// <summary>
    /// Sets this partition's <see cref="IDerivation"/>.
    /// </summary>
    /// <exception cref="DerivationMismatchException">If this partition already contains derived nodes with an incompatible <paramref name="derivation"/>.</exception>
    void SetPartitionDerivation(IDerivation derivation) => throw new NotImplementedException();

    protected static IDerivation AssurePartitionDerivationConsistent(IPartitionInstance self, IDerivation derivation)
    {
        var derivedRelation = self.Descendants(_ => true, true, true)
            .SelectMany(n => n.GetDerivationRelations().Where(r => r.Derived == n))
            .FirstOrDefault(r => !r.Derivation.Equals(derivation));
        
        return derivedRelation is null
            ? derivation
            : throw new DerivationMismatchException(derivedRelation, derivation);
    }

    /// <summary>
    /// Collects all derived partitions of this partition
    /// (i.e. partitions that contain derived nodes of nodes in this partition).
    /// </summary>
    IEnumerable<IDerivedRelation> CollectDerivedPartitions() =>
        this.Descendants(_ => true, true, true)
            .SelectMany(n => n.GetDerivationRelations().Where(r => r.Base == n))
            .Select(r => (partition: r.Derived.GetPartition(), r.Derivation))
            .Where(p => p.partition is not null)
            .Select(p => IDerivedRelation.Create(this, p.partition!, p.Derivation))
            .Distinct();

    /// <summary>
    /// Collects all base partitions of this partition
    /// (i.e. partitions that contain base nodes of nodes in this partition).
    /// </summary>
    protected internal IEnumerable<IPartitionInstance> CollectBasePartitions() =>
        (GetPartitionDerivation() is null
            ? []
            : this.Descendants(_ => true, true, true)
                .SelectMany(n => n.GetBaseNodes())
                .Select(b => b.GetPartition())
                .Distinct()
                .Where(p => p is not null))!;

    /// Optional hook to listen to partition notifications.
    /// Not supported by every implementation. 
    INotificationSender? GetNotificationSender() => GetNotificationProducer();

    /// Optional hook to raise partition notifications.
    /// Not supported by every implementation.
    protected internal IPartitionNotificationProducer? GetNotificationProducer();
}

/// <inheritdoc cref="IPartitionInstance" />
public interface IPartitionInstance<out T> : IConceptInstance<T>, IPartitionInstance where T : IReadableNode
{
}

/// Base implementation of <see cref="IPartitionInstance{T}"/>.
public abstract class PartitionInstanceBase : ConceptInstanceBase, IPartitionInstance<INode>
{
    private IDerivation? _partitionDerivation;

    /// <inheritdoc />
    protected PartitionInstanceBase(NodeId id) : base(id) { }

    /// <inheritdoc />
    public IDerivation? GetPartitionDerivation() => _partitionDerivation;

    /// <inheritdoc />
    public void SetPartitionDerivation(IDerivation derivation) => _partitionDerivation = derivation;

    /// <inheritdoc />
    public INotificationSender? GetNotificationSender() => GetNotificationProducer();

    /// <inheritdoc />
    IPartitionNotificationProducer? IPartitionInstance.GetNotificationProducer() => GetNotificationProducer();

    /// <inheritdoc cref="IPartitionInstance.GetNotificationProducer"/>
    protected internal abstract IPartitionNotificationProducer? GetNotificationProducer();
}