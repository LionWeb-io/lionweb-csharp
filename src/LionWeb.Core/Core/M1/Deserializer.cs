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

namespace LionWeb.Core.M1;

using M2;
using M3;
using Serialization;

/// <summary>
/// Instances of this class can deserialize a <see cref="SerializationChunk"/> as a list of <see cref="IWritableNode"/>s that are root nodes.
/// An instance is parametrized with a collection of <see cref="Language"/> definitions with a corresponding <see cref="INodeFactory"/>.
/// </summary>
public partial class Deserializer : DeserializerBase<IWritableNode, IDeserializerHandler>
{
    /// Some design principles of this class:
    /// 
    /// * Don't throw any exception directly. Rather, delegate to <see cref="IDeserializerHandler"/>.
    ///   Rationale: This way, a handler can decide to ignore the bad situation and continue deserializing the rest of the input chunk.
    /// 
    /// * Don't make any assumptions on feature validity. Rather, call <see cref="IWritableNode.Set"/>, let it decide, and react on exceptions.
    ///   Rationale: Different implementations might accept different levels of "broken" nodes. 
    protected readonly Dictionary<NodeId, SerializedContainment[]> _containmentsByOwnerId = new();

    protected readonly Dictionary<NodeId, SerializedReference[]> _referencesByOwnerId = new();
    protected readonly Dictionary<NodeId, NodeId[]> _annotationsByOwnerId = new();
    protected readonly Dictionary<NodeId, NodeId[]> _baseNodesByDerivedId = new();

    /// <inheritdoc />
    public Deserializer(LionWebVersions lionWebVersion, IDeserializerHandler? handler = null) :
        base(lionWebVersion, handler ?? new DeserializerExceptionHandler())
    {
    }

    /// <inheritdoc />
    [Obsolete("Use Deserializer(LionWebVersions, IDeserializerHandler?) instead.")]
    public Deserializer(LionWebVersions lionWebVersion, IDeserializerHandler? handler = null, CompressedIdConfig? compressedIdConfig = null) :
        this(lionWebVersion, handler)
    {
    }
}