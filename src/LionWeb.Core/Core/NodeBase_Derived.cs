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

namespace LionWeb.Core;

using M1;
using M1.Derived;
using Notification.Partition.Emitter;

public abstract partial class NodeBase
{
    /// <inheritdoc />
    public void AddDerived<Tderived>(Tderived derived, IDerivation derivation) where Tderived : class, INode
    {
        DerivationAddedEmitter emitter = new(this, derived, derivation);
        emitter.CollectOldData();
        if (((IWritableNode)this).AddDerivedRaw(derived, derivation))
            emitter.Notify();
        else
            throw new DerivationMismatchException(derived, derivation, derived.GetPartition());
    }

    /// <inheritdoc />
    bool IWritableNode.AddDerivedRaw<Tderived>(Tderived derived, IDerivation derivation)
    {
        if (derivation is ITypedDerivation typedDerivation && !typedDerivation.Type.IsInstanceOfType(derived))
            return false;

        IDerivedRelation derivedRelation = derivation is ITypedDerivation<Tderived> typed
            ? IDerivedRelation.Create(this, derived, typed)
            : IDerivedRelation.Create(this, derived, derivation);

        return derived.AddDerivationRelation(derivedRelation)
               && ((IWritableNode)this).AddDerivationRelation(derivedRelation);
    }

    /// <inheritdoc />
    public void RemoveDerived(INode derived)
    {
        DerivationRemovedEmitter emitter = new(this, derived);
        emitter.CollectOldData();
        if (((IWritableNode)this).RemoveDerivedRaw(derived))
            emitter.Notify();
    }

    bool IWritableNode.RemoveDerivedRaw(IWritableNode derived)
    {
        var derivedRelation = ReadOnlyDerivationRelations().FirstOrDefault(r => r.Derived == derived);

        if (derivedRelation is null)
            return false;

        return derived.RemoveDerivationRelation(derivedRelation)
               && ((IWritableNode)this).RemoveDerivationRelation(derivedRelation);
    }

    /// <inheritdoc />
    bool IWritableNode.AddDerivationRelation(IDerivedRelation derivedRelation)
    {
        if (derivedRelation.Derived == this)
        {
            var partition = this.GetPartition();
            if (partition is not null)
            {
                var partitionDerivation = partition.GetPartitionDerivation();
                if (!derivedRelation.Derivation.Equals(partitionDerivation))
                    return false;
            } else
            {
                var existingDerivation = ((IReadableNode)this).GetDerivation();
                if (existingDerivation is not null && !derivedRelation.Derivation.Equals(existingDerivation))
                    return false;
            }
        }

        WritableDerivationRelations().Add(derivedRelation);
        return true;
    }

    /// <inheritdoc />
    bool IWritableNode.RemoveDerivationRelation(IDerivedRelation derivedRelation) =>
        WritableDerivationRelations().Remove(derivedRelation);

    /// <summary>
    /// Asserts that <paramref name="child"/> can serve as derived node inside <paramref name="parent"/>'s <see cref="M1Extensions.GetPartition">partition</see>,
    /// or throws <see cref="DerivationMismatchException"/>.
    /// </summary>
    /// <exception cref="DerivationMismatchException"></exception>
    private static void AssertCompatibleDerivation(IReadableNode child, IReadableNode? parent)
    {
        var partition = parent?.GetPartition();
        if (partition is null)
            return;

        var partitionDerivation = partition.GetPartitionDerivation();

        foreach (var descendant in child.Descendants(n => true, true, true))
        {
            var derivation = descendant.GetDerivation();
            if (derivation is not null && !derivation.Equals(partitionDerivation))
                throw new DerivationMismatchException(descendant, derivation, partition);
        }
    }
}