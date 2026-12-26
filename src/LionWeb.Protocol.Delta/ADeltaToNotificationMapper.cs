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

namespace LionWeb.Protocol.Delta;

using Core;
using Core.M1;
using Core.M3;
using Core.Notification;
using Core.Serialization;
using Message;
using System.Diagnostics.CodeAnalysis;

public abstract class ADeltaToNotificationMapper
{
    protected readonly SharedNodeMap SharedNodeMap;
    protected readonly SharedKeyedMap SharedKeyedMap;
    protected readonly ReusableDeserializer Deserializer;

    public ADeltaToNotificationMapper(
        SharedNodeMap sharedNodeMap,
        SharedKeyedMap sharedKeyedMap,
        DeserializerBuilder deserializerBuilder
    ) : this(sharedNodeMap, sharedKeyedMap, new ReusableDeserializer(sharedNodeMap, deserializerBuilder))
    {
    }
    
    public ADeltaToNotificationMapper(
        SharedNodeMap sharedNodeMap,
        SharedKeyedMap sharedKeyedMap,
        ReusableDeserializer deserializer
    )
    {
        SharedNodeMap = sharedNodeMap;
        SharedKeyedMap = sharedKeyedMap;
        Deserializer = deserializer;
    }

    protected Property ToProperty(MetaPointer deltaProperty, IReadableNode node) =>
        ToFeature<Property>(deltaProperty, node);

    protected SemanticPropertyValue ToPropertyValue(IReadableNode node, Property property, PropertyValue value) =>
        Deserializer.VersionSpecifics.ConvertDatatype(node, property, property.Type, value) ??
        throw new InvalidValueException(property, value);

    private T ToFeature<T>(MetaPointer deltaReference, IReadableNode node) where T : Feature
    {
        if (SharedKeyedMap.TryGetValue(deltaReference, out var e) && e is T c)
            return c;

        throw new UnknownFeatureException(node.GetClassifier(), deltaReference);
    }

    protected Containment ToContainment(MetaPointer deltaContainment, IReadableNode node) =>
        ToFeature<Containment>(deltaContainment, node);

    protected Reference ToReference(MetaPointer deltaReference, IReadableNode node) =>
        ToFeature<Reference>(deltaReference, node);

    private protected virtual IReferenceTarget ToTarget(TargetNode? targetNode, ResolveInfo? resolveInfo)
    {
        IReadableNode? target = null;
        if (targetNode != null &&
            SharedNodeMap.TryGetValue(targetNode, out var node))
            target = node;

        return new ReferenceTarget(resolveInfo, targetNode, target);
    }

    protected Index NewIndex(Index oldIndex, IndexOffset indexOffset) =>
        indexOffset != 0 ? oldIndex + indexOffset : throw new LionWebMappingException("IndexOffset", "0");

    private protected bool TryToNode(TargetNode nodeId, [NotNullWhen(true)] out IReadableNode? node)
    {
        if (SharedNodeMap.TryGetValue(nodeId, out node))
            return true;

        node = null;
        return false;
    }

    private protected virtual IWritableNode ToNode(TargetNode nodeId)
    {
        if (TryToNode(nodeId, out var r) && r is IWritableNode w)
            return w;

        throw new DeltaException(DeltaErrorCode.UnknownNodeId.AsError(null, null, nodeId));
    }

    private protected IWritableAnnotationInstance ToAnnotation(TargetNode nodeId) =>
        (IWritableAnnotationInstance)ToNode(nodeId);

    private protected virtual IWritableNode Deserialize(DeltaSerializationChunk deltaChunk)
    {
        List<IWritableNode> nodes;
        try
        {
            foreach (var serializedNode in deltaChunk.Nodes)
            {
                Deserializer.Process(serializedNode);
            }

            nodes = Deserializer.Finish().ToList();
        } finally
        {
            Deserializer.Reset();
        }

        var node = nodes.FirstOrDefault();
        return node ?? throw new UnsupportedNodeTypeException(node, nameof(node));
    }

    private protected IWritableAnnotationInstance DeserializeAnnotation(DeltaSerializationChunk deltaChunk) =>
        (IWritableAnnotationInstance)Deserialize(deltaChunk);
}