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

namespace LionWeb.Core.M1;

using Derived;
using M3;
using Serialization;

/// Throws some variant of <see cref="LionWebExceptionBase"/> for any callback.
public class DeserializerExceptionHandler : IDeserializerHandler
{
    /// <inheritdoc />
    public virtual Classifier? UnknownClassifier(MetaPointer classifier, NodeId id) =>
        throw new UnsupportedClassifierException(classifier, $"On node with id={id}: ");

    /// <inheritdoc />
    public virtual NodeId? DuplicateNodeId(NodeId nodeId, IReadableNode existingNode, IReadableNode node) =>
        throw new DeserializerException($"Duplicate node with id={existingNode.GetId()}");

    /// <inheritdoc />
    public virtual T? SelectVersion<T>(MetaPointer metaPointer, List<Language> languages)
        where T : class, IKeyed =>
        // TODO think about correct handling
        // throw new DeserializerException($"Unknown meta-pointer {metaPointer}");
        null;

    #region features

    /// <inheritdoc />
    public virtual Feature? UnknownFeature<TFeature>(MetaPointer feature,
        Classifier classifier,
        IReadableNode node) where TFeature : class, Feature =>
        throw new UnknownFeatureException(classifier, feature, $"On node with id={node.GetId()}:");

    /// <inheritdoc />
    public virtual Feature? InvalidFeature<TFeature>(MetaPointer feature,
        Classifier classifier,
        IReadableNode node) where TFeature : class, Feature =>
        throw new UnknownFeatureException(classifier, feature, $"On node with id={node.GetId()}:");

    /// <inheritdoc />
    public virtual List<T>? InvalidLinkValue<T>(List<T> value, Feature link, IReadableNode node)
        where T : class, IReadableNode =>
        throw new InvalidValueException(link, value);

    /// <inheritdoc />
    public virtual IWritableNode? InvalidAnnotation(IReadableNode annotation, IReadableNode? node) =>
        throw new DeserializerException(
            $"On node with id={node?.GetId()}: unsuitable annotation {annotation}");

    /// <inheritdoc />
    public virtual IWritableNode? CircularContainment(IReadableNode containedNode, IReadableNode parent) =>
        throw new DeserializerException(
            $"On node with id={parent.GetId()}: adding {containedNode.GetId()} as child/annotation would result in circular containment.");

    /// <inheritdoc />
    public virtual bool DuplicateContainment(IReadableNode containedNode, IReadableNode newParent,
        IReadableNode existingParent) =>
        throw new DeserializerException(
            $"On node with id={containedNode.GetId()}: already has parent {existingParent.GetId()}, but also child/annotation of {newParent.GetId()}.");

    #endregion

    #region properties

    /// <inheritdoc />
    public virtual Enum? UnknownEnumerationLiteral(MetaPointerKey key, Enumeration enumeration,
        Feature property, IReadableNode node) =>
        throw new DeserializerException(
            $"On node with id={node.GetId()}: unknown enumeration literal for enumeration {enumeration} with key {key}");

    /// <inheritdoc />
    public Field? UnknownField(MetaPointerKey key, StructuredDataType structuredDataType, Feature property,
        IReadableNode node) =>
        throw new DeserializerException(
            $"On node with id={node.GetId()}: unknown field for structured datatype {structuredDataType} with key {key}");

    /// <inheritdoc />
    public virtual object? UnknownDatatype(PropertyValue? value, LanguageEntity datatype, Feature property,
        IReadableNode node) =>
        throw new DeserializerException(
            $"On node with id={node.GetId()}: unknown property type {property /*.Type*/} with value {value}");

    /// <inheritdoc />
    public virtual object? InvalidPropertyValue<TValue>(PropertyValue? value, Feature property, NodeId nodeId) =>
        throw new DeserializerException(
            $"On node with id={nodeId}: invalid property value '{value}' for property {property}");

    #endregion

    #region unresolveable nodes

    /// <inheritdoc />
    public virtual IWritableNode? UnresolvableChild(NodeId childId, Feature containment, IReadableNode node) =>
        throw new DeserializerException($"On node with id={node.GetId()}: couldn't find child with id={childId}");

    /// <inheritdoc />
    public virtual IReferenceTarget? UnresolvableReferenceTarget(IReferenceTarget target,
        Feature reference,
        IReadableNode parent) =>
        throw new DeserializerException(
            $"On node with id={parent.GetId()}: couldn't find reference target with id={target}");

    /// <inheritdoc />
    public virtual IWritableNode? UnresolvableAnnotation(NodeId annotationId, IReadableNode node) =>
        throw new DeserializerException(
            $"On node with id={node.GetId()}: couldn't find annotation with id={annotationId}");

    #endregion

    /// <inheritdoc />
    public virtual void InvalidReference(IReadableNode node) =>
        throw new UnsupportedClassifierException(node.GetClassifier().ToMetaPointer(),
            $"On node with id={node.GetId()}:");

    /// <inheritdoc />
    public virtual bool SkipDeserializingDependentNode(NodeId id) =>
        throw new DeserializerException(
            $"Skip deserializing node with id '{id}' because dependentLanguages contains node with same id");

    #region Derived nodes

    /// <inheritdoc />
    public IWritableNode? InvalidDerivedNode(IReadableNode node) =>
        throw new DeserializerException($"Invalid derived node with id={node.GetId()}");

    /// <inheritdoc />
    public virtual IDerivedRelation? InvalidBaseNode(IReadableNode derivedNode, IDerivation derivation, IReadableNode? baseNode, NodeId baseNodeId, IDerivedRelation? derivedRelation) =>
        throw new DeserializerException($"Invalid base node with id={baseNodeId} of derived node with id={derivedNode.GetId()}");

    /// <inheritdoc />
    public IDerivation? MissingPartitionDerivation(IReadableNode derivedNode, IPartitionInstance? derivedPartition) =>
        throw new DeserializerException($"Missing partition derivation on partition with id={derivedPartition?.GetId() ?? "none"} for derived node with id={derivedNode.GetId()}");

    #endregion
}

/// <summary>
/// Keeps unresolved reference targets as-is, i.e. stores their resolveInfo and/or targetId.
/// </summary>
public class DeserializerKeepUnresolvedReferencesHandler : DeserializerExceptionHandler
{
    /// <inheritdoc />
    public override IReferenceTarget? UnresolvableReferenceTarget(IReferenceTarget target, Feature reference,
        IReadableNode parent) =>
        target;
}

/// Something went wrong during serialization.
public class SerializerException(string? message) : LionWebExceptionBase(message);

/// Something went wrong during deserialization.
public class DeserializerException(string? message) : LionWebExceptionBase(message);