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

namespace LionWeb.Core.M1.Derived;

/// <summary>
/// The nature of the connection between a base and derived node.
/// </summary>
public interface IDerivation
{
    NodeId Kind { get; }
    NodeId? Flavor { get; }

    protected internal IDerivedRelation ToDerivationRelation(IReadableNode derivedNode, IReadableNode? baseNode, NodeId? baseNodeId = null);
}

public interface IDerivation<T> : IDerivation where T : IReadableNode
{
    IDerivedRelation IDerivation.ToDerivationRelation(IReadableNode derivedNode, IReadableNode? baseNode, NodeId? baseNodeId)
    {
        if (derivedNode is T t)
            return ToDerivationRelation(t, baseNode, baseNodeId);

        throw new DerivationMismatchException(derivedNode, this, null);
    }

    /// <inheritdoc cref="IDerivation.ToDerivationRelation"/>
    protected internal virtual IDerivedRelation<T> ToDerivationRelation(T derivedNode, IReadableNode? baseNode, NodeId? baseNodeId = null) =>
        new DerivedRelation<T>(derivedNode, this, baseNodeId ?? baseNode?.GetId(), baseNode);
}

public record struct GenericDerivation(NodeId Kind, NodeId? Flavor) : IDerivation<IReadableNode>;