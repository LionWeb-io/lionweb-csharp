// Copyright 2024 TRUMPF Laser SE and other contributors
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

namespace LionWeb.Core.M2;

using M1;
using M3;
using Serialization;

public partial class LanguageDeserializer
{
    /// <inheritdoc />
    public override void Process(SerializedNode serializedNode)
    {
        var acceptedSerializedNode = RegisterSerializedNode(serializedNode);
        if (acceptedSerializedNode == null || !IsLanguageNode(acceptedSerializedNode))
            return;

        ProcessInternal(acceptedSerializedNode, id => CreateNodeWithProperties(acceptedSerializedNode, id));
    }

    /// <summary>
    /// Registers <paramref name="serializedNode"/> to <see cref="_serializedNodesById"/>,
    /// and allows <see cref="ILanguageDeserializerHandler.DuplicateNodeId(NodeId,LionWeb.Core.Serialization.SerializedNode,LionWeb.Core.Serialization.SerializedNode)"/>
    /// to fix duplicate node ids (repeatedly, if needed). 
    /// </summary>
    /// <returns><see langword="null"/> if <paramref name="serializedNode"/> should be skipped; the node to serialize (with potentially adjusted id) otherwise.</returns>
    /// <seealso cref="DeserializerBase{T,H}.ProcessInternal"/>
    private SerializedNode? RegisterSerializedNode(SerializedNode serializedNode)
    {
        var id = serializedNode.Id;

        NodeId nodeId;

        bool duplicateFound = false;

        do
        {
            nodeId = id;
            if (IsInDependentNodes(nodeId) && _handler.SkipDeserializingDependentNode(nodeId))
                return null;

            duplicateFound = false;

            if (_serializedNodesById.TryGetValue(nodeId, out var existingNode))
            {
                id = _handler.DuplicateNodeId(nodeId, existingNode, serializedNode);
                if (id == null)
                    return null;
                duplicateFound = true;
            }
        } while (duplicateFound);

        var result = nodeId == serializedNode.Id ? serializedNode : serializedNode with { Id = nodeId };
        _serializedNodesById[nodeId] = result;
        return result;
    }

    private DynamicIKeyed CreateNodeWithProperties(SerializedNode serializedNode, NodeId id) =>
        _languageVersionSpecifics.CreateNodeWithProperties(serializedNode, id);
}