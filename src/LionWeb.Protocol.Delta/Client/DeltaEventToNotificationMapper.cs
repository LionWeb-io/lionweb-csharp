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

namespace LionWeb.Protocol.Delta.Client;

using Core;
using Core.M1;
using Core.Notification;
using Core.Notification.Forest;
using Core.Notification.Partition;
using Message;
using Message.Event;
using System.Diagnostics.CodeAnalysis;

public class DeltaEventToNotificationMapper : ADeltaToNotificationMapper
{
    public DeltaEventToNotificationMapper(
        SharedNodeMap sharedNodeMap,
        SharedKeyedMap sharedKeyedMap,
        DeserializerBuilder deserializerBuilder
    ) : base(sharedNodeMap, sharedKeyedMap, deserializerBuilder)
    {
    }

    public DeltaEventToNotificationMapper(
        SharedNodeMap sharedNodeMap,
        SharedKeyedMap sharedKeyedMap,
        ReusableDeserializer deserializer
    ) : base(sharedNodeMap, sharedKeyedMap, deserializer)
    {
    }

    public INotification Map(IDeltaEvent deltaEvent) =>
        deltaEvent switch
        {
            PartitionAdded a => OnPartitionAdded(a),
            PartitionDeleted a => OnPartitionDeleted(a),
            PropertyAdded a => OnPropertyAdded(a),
            PropertyDeleted a => OnPropertyDeleted(a),
            PropertyChanged a => OnPropertyChanged(a),
            ChildAdded a => OnChildAdded(a),
            ChildDeleted a => OnChildDeleted(a),
            ChildReplaced a => OnChildReplaced(a),
            ChildMovedFromContainmentInOtherParent a => OnChildMovedFromContainmentInOtherParent(a),
            ChildMovedFromOtherContainmentInSameParent a => OnChildMovedFromOtherContainmentInSameParent(a),
            ChildMovedInSameContainmentInSameParent a => OnChildMovedInSameContainmentInSameParent(a),
            ChildMovedAndReplacedFromContainmentInOtherParent a => OnChildMovedAndReplacedFromContainmentInOtherParent(a),
            ChildMovedAndReplacedFromOtherContainmentInSameParent a => OnChildMovedAndReplacedFromOtherContainmentInSameParent(a),
            ChildMovedAndReplacedInSameContainmentInSameParent a => OnChildMovedAndReplacedInSameContainmentInSameParent(a),
            AnnotationAdded a => OnAnnotationAdded(a),
            AnnotationDeleted a => OnAnnotationDeleted(a),
            AnnotationReplaced a => OnAnnotationReplaced(a),
            AnnotationMovedFromOtherParent a => OnAnnotationMovedFromOtherParent(a),
            AnnotationMovedInSameParent a => OnAnnotationMovedInSameParent(a),
            AnnotationMovedAndReplacedFromOtherParent a => OnAnnotationMovedAndReplacedFromOtherParent(a),
            AnnotationMovedAndReplacedInSameParent a => OnAnnotationMovedAndReplacedInSameParent(a),
            ReferenceAdded a => OnReferenceAdded(a),
            ReferenceDeleted a => OnReferenceDeleted(a),
            ReferenceChanged a => OnReferenceChanged(a),
            CompositeEvent a => OnComposite(a),
            _ => throw new ArgumentException($"{nameof(DeltaEventToNotificationMapper)} does not support {deltaEvent.GetType().Name}!")
        };

    #region Partitions

    private PartitionAddedNotification OnPartitionAdded(PartitionAdded partitionAdded) =>
        new(
            (IPartitionInstance)Deserialize(partitionAdded.NewPartition),
            ToNotificationId(partitionAdded)
        );

    private PartitionDeletedNotification OnPartitionDeleted(PartitionDeleted partitionDeleted) =>
        new(
            (IPartitionInstance)ToNode(partitionDeleted.DeletedPartition),
            ToNotificationId(partitionDeleted)
        );

    #endregion

    #region Properties

    private PropertyAddedNotification OnPropertyAdded(PropertyAdded propertyAddedEvent)
    {
        var parent = ToNode(propertyAddedEvent.Node);
        var property = ToProperty(propertyAddedEvent.Property, parent);
        return new PropertyAddedNotification(
            parent,
            property,
            ToPropertyValue(parent, property, propertyAddedEvent.NewValue),
            ToNotificationId(propertyAddedEvent)
        );
    }

    private PropertyDeletedNotification OnPropertyDeleted(PropertyDeleted propertyDeletedEvent)
    {
        var parent = ToNode(propertyDeletedEvent.Node);
        var property = ToProperty(propertyDeletedEvent.Property, parent);
        return new PropertyDeletedNotification(
            parent,
            property,
            parent.Get(property) ?? throw new UnsetFeatureException(property),
            ToNotificationId(propertyDeletedEvent)
        );
    }

    private PropertyChangedNotification OnPropertyChanged(PropertyChanged propertyChangedEvent)
    {
        var parent = ToNode(propertyChangedEvent.Node);
        var property = ToProperty(propertyChangedEvent.Property, parent);
        return new PropertyChangedNotification(
            parent,
            property,
            ToPropertyValue(parent, property, propertyChangedEvent.NewValue),
            parent.Get(property) ?? throw new UnsetFeatureException(property),
            ToNotificationId(propertyChangedEvent)
        );
    }

    #endregion

    #region Children

    private ChildAddedNotification OnChildAdded(ChildAdded childAddedEvent)
    {
        var parent = ToNode(childAddedEvent.Parent);
        var containment = ToContainment(childAddedEvent.Containment, parent);
        return new ChildAddedNotification(
            parent,
            Deserialize(childAddedEvent.NewChild),
            containment,
            childAddedEvent.Index,
            ToNotificationId(childAddedEvent)
        );
    }

    private ChildDeletedNotification OnChildDeleted(ChildDeleted childDeletedEvent)
    {
        var parent = ToNode(childDeletedEvent.Parent);
        var containment = ToContainment(childDeletedEvent.Containment, parent);
        return new ChildDeletedNotification(
            ToNode(childDeletedEvent.DeletedChild),
            parent,
            containment,
            childDeletedEvent.Index,
            ToNotificationId(childDeletedEvent)
        );
    }

    private ChildReplacedNotification OnChildReplaced(ChildReplaced childReplacedEvent)
    {
        var parent = ToNode(childReplacedEvent.Parent);
        var containment = ToContainment(childReplacedEvent.Containment, parent);
        return new ChildReplacedNotification(
            Deserialize(childReplacedEvent.NewChild),
            ToNode(childReplacedEvent.ReplacedChild),
            parent,
            containment,
            childReplacedEvent.Index,
            ToNotificationId(childReplacedEvent)
        );
    }

    private ChildMovedFromContainmentInOtherParentNotification OnChildMovedFromContainmentInOtherParent(
        ChildMovedFromContainmentInOtherParent childMovedEvent)
    {
        var movedChild = ToNode(childMovedEvent.MovedChild);
        var oldParent = ToNode(childMovedEvent.OldParent);
        var newParent = ToNode(childMovedEvent.NewParent);
        var oldContainment = ToContainment(childMovedEvent.OldContainment, oldParent);
        var newContainment = ToContainment(childMovedEvent.NewContainment, newParent);
        return new ChildMovedFromContainmentInOtherParentNotification(
            newParent,
            newContainment,
            childMovedEvent.NewIndex,
            movedChild,
            oldParent,
            oldContainment,
            childMovedEvent.OldIndex,
            ToNotificationId(childMovedEvent)
        );
    }

    private ChildMovedAndReplacedFromContainmentInOtherParentNotification OnChildMovedAndReplacedFromContainmentInOtherParent(
        ChildMovedAndReplacedFromContainmentInOtherParent childMovedAndReplacedEvent)
    {
        var movedChild = ToNode(childMovedAndReplacedEvent.MovedChild);
        var oldParent = ToNode(childMovedAndReplacedEvent.OldParent);
        var oldContainment = ToContainment(childMovedAndReplacedEvent.OldContainment, oldParent);

        var newParent = ToNode(childMovedAndReplacedEvent.NewParent);
        var newContainment = ToContainment(childMovedAndReplacedEvent.NewContainment, newParent);

        var replacedChild = ToNode(childMovedAndReplacedEvent.ReplacedChild);

        return new ChildMovedAndReplacedFromContainmentInOtherParentNotification(
            newParent,
            newContainment,
            childMovedAndReplacedEvent.NewIndex,
            movedChild,
            oldParent,
            oldContainment,
            childMovedAndReplacedEvent.OldIndex,
            replacedChild,
            ToNotificationId(childMovedAndReplacedEvent)
        );
    }

    private ChildMovedAndReplacedFromOtherContainmentInSameParentNotification
        OnChildMovedAndReplacedFromOtherContainmentInSameParent(
            ChildMovedAndReplacedFromOtherContainmentInSameParent childMovedAndReplaced)
    {
        var parent = ToNode(childMovedAndReplaced.Parent);
        var movedChild = ToNode(childMovedAndReplaced.MovedChild);
        var oldContainment = ToContainment(childMovedAndReplaced.OldContainment, parent);
        var replacedChild = ToNode(childMovedAndReplaced.ReplacedChild);
        var newContainment = ToContainment(childMovedAndReplaced.NewContainment, parent);

        return new ChildMovedAndReplacedFromOtherContainmentInSameParentNotification(
            newContainment,
            childMovedAndReplaced.NewIndex,
            movedChild,
            parent,
            oldContainment,
            childMovedAndReplaced.OldIndex,
            replacedChild,
            ToNotificationId(childMovedAndReplaced)
        );
    }

    private ChildMovedFromOtherContainmentInSameParentNotification OnChildMovedFromOtherContainmentInSameParent(
        ChildMovedFromOtherContainmentInSameParent childMovedEvent)
    {
        var parent = ToNode(childMovedEvent.Parent);
        var movedChild = ToNode(childMovedEvent.MovedChild);
        var oldContainment = ToContainment(childMovedEvent.OldContainment, parent);
        var newContainment = ToContainment(childMovedEvent.NewContainment, parent);
        return new ChildMovedFromOtherContainmentInSameParentNotification(
            newContainment,
            childMovedEvent.NewIndex,
            movedChild,
            parent,
            oldContainment,
            childMovedEvent.OldIndex,
            ToNotificationId(childMovedEvent)
        );
    }

    private ChildMovedAndReplacedInSameContainmentInSameParentNotification OnChildMovedAndReplacedInSameContainmentInSameParent(
        ChildMovedAndReplacedInSameContainmentInSameParent childMovedEvent)
    {
        var parent = ToNode(childMovedEvent.Parent);
        var movedChild = ToNode(childMovedEvent.MovedChild);
        var containment = ToContainment(childMovedEvent.Containment, parent);
        return new ChildMovedAndReplacedInSameContainmentInSameParentNotification(
            NewIndex(childMovedEvent.OldIndex, childMovedEvent.IndexOffset),
            movedChild,
            parent,
            containment,
            ToNode(childMovedEvent.ReplacedChild),
            childMovedEvent.OldIndex,
            childMovedEvent.IndexOffset,
            ToNotificationId(childMovedEvent)
        );
    }

    private ChildMovedInSameContainmentInSameParentNotification OnChildMovedInSameContainmentInSameParent(
        ChildMovedInSameContainmentInSameParent childMovedEvent)
    {
        var parent = ToNode(childMovedEvent.Parent);
        var movedChild = ToNode(childMovedEvent.MovedChild);
        var containment = ToContainment(childMovedEvent.Containment, parent);
        var newIndex = NewIndex(childMovedEvent.OldIndex, childMovedEvent.IndexOffset);
        return new ChildMovedInSameContainmentInSameParentNotification(
            newIndex,
            movedChild,
            parent,
            containment,
            childMovedEvent.OldIndex,
            childMovedEvent.IndexOffset,
            ToNotificationId(childMovedEvent)
        );
    }

    #endregion

    #region Annotations

    private AnnotationAddedNotification OnAnnotationAdded(AnnotationAdded annotationAddedEvent)
    {
        var parent = ToNode(annotationAddedEvent.Parent);
        return new AnnotationAddedNotification(
            parent,
            DeserializeAnnotation(annotationAddedEvent.NewAnnotation),
            annotationAddedEvent.Index,
            ToNotificationId(annotationAddedEvent)
        );
    }

    private AnnotationDeletedNotification OnAnnotationDeleted(AnnotationDeleted annotationDeletedEvent)
    {
        var parent = ToNode(annotationDeletedEvent.Parent);
        var deletedAnnotation = ToAnnotation(annotationDeletedEvent.DeletedAnnotation);
        return new AnnotationDeletedNotification(
            deletedAnnotation,
            parent,
            annotationDeletedEvent.Index,
            ToNotificationId(annotationDeletedEvent)
        );
    }

    private AnnotationReplacedNotification OnAnnotationReplaced(AnnotationReplaced annotationReplacedEvent)
    {
        var parent = ToNode(annotationReplacedEvent.Parent);
        var replacedAnnotation = ToAnnotation(annotationReplacedEvent.ReplacedAnnotation);
        return new AnnotationReplacedNotification(
            DeserializeAnnotation(annotationReplacedEvent.NewAnnotation),
            replacedAnnotation,
            parent,
            annotationReplacedEvent.Index,
            ToNotificationId(annotationReplacedEvent)
        );
    }

    private AnnotationMovedFromOtherParentNotification OnAnnotationMovedFromOtherParent(
        AnnotationMovedFromOtherParent annotationMovedEvent)
    {
        var oldParent = ToNode(annotationMovedEvent.OldParent);
        var newParent = ToNode(annotationMovedEvent.NewParent);
        var movedAnnotation = ToAnnotation(annotationMovedEvent.MovedAnnotation);
        return new AnnotationMovedFromOtherParentNotification(
            newParent,
            annotationMovedEvent.NewIndex,
            movedAnnotation,
            oldParent,
            annotationMovedEvent.OldIndex,
            ToNotificationId(annotationMovedEvent)
        );
    }

    private AnnotationMovedInSameParentNotification OnAnnotationMovedInSameParent(
        AnnotationMovedInSameParent annotationMovedEvent)
    {
        var parent = ToNode(annotationMovedEvent.Parent);
        var movedAnnotation = ToAnnotation(annotationMovedEvent.MovedAnnotation);
        return new AnnotationMovedInSameParentNotification(
            NewIndex(annotationMovedEvent.OldIndex, annotationMovedEvent.IndexOffset),
            movedAnnotation,
            parent,
            annotationMovedEvent.OldIndex,
            annotationMovedEvent.IndexOffset,
            ToNotificationId(annotationMovedEvent)
        );
    }

    private AnnotationMovedAndReplacedFromOtherParentNotification OnAnnotationMovedAndReplacedFromOtherParent(
        AnnotationMovedAndReplacedFromOtherParent annotationMovedEvent)
    {
        var oldParent = ToNode(annotationMovedEvent.OldParent);
        var newParent = ToNode(annotationMovedEvent.NewParent);
        var movedAnnotation = ToAnnotation(annotationMovedEvent.MovedAnnotation);
        return new AnnotationMovedAndReplacedFromOtherParentNotification(
            newParent,
            annotationMovedEvent.NewIndex,
            movedAnnotation,
            oldParent,
            annotationMovedEvent.OldIndex,
            ToAnnotation(annotationMovedEvent.ReplacedAnnotation),
            ToNotificationId(annotationMovedEvent)
        );
    }

    private AnnotationMovedAndReplacedInSameParentNotification OnAnnotationMovedAndReplacedInSameParent(
        AnnotationMovedAndReplacedInSameParent annotationMovedEvent)
    {
        var parent = ToNode(annotationMovedEvent.Parent);
        var movedAnnotation = ToAnnotation(annotationMovedEvent.MovedAnnotation);
        return new AnnotationMovedAndReplacedInSameParentNotification(
            NewIndex(annotationMovedEvent.OldIndex, annotationMovedEvent.IndexOffset),
            movedAnnotation,
            parent,
            annotationMovedEvent.OldIndex,
            annotationMovedEvent.IndexOffset,
            ToAnnotation(annotationMovedEvent.ReplacedAnnotation),
            ToNotificationId(annotationMovedEvent)
        );
    }

    #endregion

    #region References

    private ReferenceAddedNotification OnReferenceAdded(ReferenceAdded referenceAddedEvent)
    {
        var parent = ToNode(referenceAddedEvent.Parent);
        var reference = ToReference(referenceAddedEvent.Reference, parent);
        return new ReferenceAddedNotification(
            parent,
            reference,
            referenceAddedEvent.Index,
            ToTarget(referenceAddedEvent.NewReference, referenceAddedEvent.NewResolveInfo),
            ToNotificationId(referenceAddedEvent)
        );
    }

    private ReferenceDeletedNotification OnReferenceDeleted(ReferenceDeleted referenceDeletedEvent)
    {
        var parent = ToNode(referenceDeletedEvent.Parent);
        var reference = ToReference(referenceDeletedEvent.Reference, parent);
        return new ReferenceDeletedNotification(
            parent,
            reference,
            referenceDeletedEvent.Index,
            ToTarget(referenceDeletedEvent.DeletedReference, referenceDeletedEvent.DeletedResolveInfo),
            ToNotificationId(referenceDeletedEvent)
        );
    }

    private ReferenceChangedNotification OnReferenceChanged(ReferenceChanged referenceChangedEvent)
    {
        var parent = ToNode(referenceChangedEvent.Parent);
        var reference = ToReference(referenceChangedEvent.Reference, parent);
        return new ReferenceChangedNotification(
            parent,
            reference,
            referenceChangedEvent.Index,
            ToTarget(referenceChangedEvent.NewReference, referenceChangedEvent.NewResolveInfo),
            ToTarget(referenceChangedEvent.OldReference, referenceChangedEvent.OldResolveInfo),
            ToNotificationId(referenceChangedEvent)
        );
    }

    #endregion

    private CompositeNotification OnComposite(CompositeEvent compositeEvent)
    {
        var mapper = new InterdependentDeltaEventToNotificationMapper(SharedNodeMap, SharedKeyedMap, Deserializer);

        return new(
            compositeEvent.Parts.Select(mapper.Map),
            ToNotificationId(compositeEvent)
        );
    }

    private static INotificationId ToNotificationId(IDeltaEvent deltaEvent) =>
        new ParticipationNotificationId(deltaEvent.InternalParticipationId, deltaEvent.Id);
}

/// <inheritdoc/>
/// <summary>
/// Variant of <see cref="DeltaEventToNotificationMapper"/>
/// that resolves references to nodes that were created during mapping, but not yet added to <paramref name="sharedNodeMap"/>. 
/// </summary>
internal class InterdependentDeltaEventToNotificationMapper(SharedNodeMap sharedNodeMap, SharedKeyedMap sharedKeyedMap, ReusableDeserializer deserializer)
    : DeltaEventToNotificationMapper(sharedNodeMap, sharedKeyedMap, deserializer)
{
    private readonly Dictionary<NodeId, IReadableNode> _interdependentNodeMap = new();

    private protected override IWritableNode ToNode(TargetNode nodeId)
    {
        if (!TryToNode(nodeId, out IReadableNode? readableNode))
            TryToInterdependentNode(nodeId, out readableNode);

        if (readableNode is IWritableNode wr)
            return wr;

        throw new DeltaException(DeltaErrorCode.UnknownNodeId.AsError(null, null, nodeId));
    }

    private protected override IReferenceTarget ToTarget(TargetNode? targetNode, ResolveInfo? resolveInfo)
    {
        IReadableNode? target = null;
        if (targetNode != null)
        {
            if (!TryToNode(targetNode, out target))
                TryToInterdependentNode(targetNode, out target);
        }

        return new ReferenceTarget(resolveInfo, targetNode, target);
    }

    private protected override IWritableNode Deserialize(DeltaSerializationChunk deltaChunk)
    {
        var result = base.Deserialize(deltaChunk);
        foreach (IWritableNode node in M1Extensions.Descendants(result, true, true))
        {
            _interdependentNodeMap[node.GetId()] = node;
        }

        return result;
    }

    private void TryToInterdependentNode(TargetNode nodeId, [NotNullWhen(true)] out IReadableNode? node)
    {
        if (_interdependentNodeMap.TryGetValue(nodeId, out node))
            return;

        node = null;
    }
}