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

namespace LionWeb.Core.Test.Utilities.Hasher;

using Languages.Generated.V2024_1.Shapes.M2;
using M1.Derived;
using M3;
using System.Diagnostics.CodeAnalysis;

class SpoofNode(string id) : IShape
{
    public string GetId() => id;

    public INode? GetParent() => null;

    public IReadOnlyList<INode> GetAnnotations() => [];

    public Classifier GetClassifier() => ShapesLanguage.Instance.IShape;

    public IEnumerable<Feature> CollectAllSetFeatures() => [];

    public object? Get(Feature feature) => throw new UnknownFeatureException(GetClassifier(), feature);
    public bool TryGet(Feature feature, [NotNullWhen(true)] out object? value)
    {
        value = null;
        return false;
    }

    public void DetachFromParent() { }

    public void Set(Feature feature, object? value) { }
    public void Add(Link? link, IEnumerable<IReadableNode> nodes) {}

    public void Insert(Link? link, int index, IEnumerable<IReadableNode> nodes) {}

    public void Remove(Link? link, IEnumerable<IReadableNode> nodes) {}

    public void SetParent(INode? parent) { }

    public bool DetachChild(INode child) => false;

    public Containment? GetContainmentOf(INode child) => null;

    public void AddAnnotations(IEnumerable<INode> annotations) { }

    public void InsertAnnotations(Int32 index, IEnumerable<INode> annotations) { }

    public bool RemoveAnnotations(IEnumerable<INode> annotations) => false;

    public IReadOnlyList<Coord> Fixpoints { get => []; init { } }
    public IShape AddFixpoints(IEnumerable<Coord> nodes) => this;

    public IShape InsertFixpoints(int index, IEnumerable<Coord> nodes) => this;

    public IShape RemoveFixpoints(IEnumerable<Coord> nodes) => this;
        
    public string Uuid { get => null; set { } }
    public IShape SetUuid(string value) => this;

    IReadOnlyList<IReadableNode> IReadableNode.GetAnnotationsRaw() => [];

    bool IReadableNode.TryGetPropertyRaw(Property property, out object? value)
    {
        value = null;
        return false;
    }

    bool IReadableNode.TryGetContainmentRaw(Containment containment, out IReadableNode? node)
    {
        node = null;
        return false;
    }

    bool IReadableNode.TryGetContainmentsRaw(Containment containment, out IReadOnlyList<IReadableNode> nodes)
    {
        nodes = [];
        return false;
    }

    bool IReadableNode.TryGetReferenceRaw(Reference reference, out IReferenceTarget? target)
    {
        target = null;
        return false;
    }

    bool IReadableNode.TryGetReferencesRaw(Reference reference, out IReadOnlyList<IReferenceTarget> targets)
    {
        targets = [];
        return false;
    }

    bool IWritableNode.AddAnnotationsRaw(IWritableNode annotationInstances) => false;

    bool IWritableNode.InsertAnnotationsRaw(Index index, IWritableNode annotationInstances) => false;

    bool IWritableNode.RemoveAnnotationsRaw(IWritableNode annotationInstances) => false;

    public bool SetRaw(Feature feature, object? value) => false;

    bool IWritableNode.SetPropertyRaw(Property property, object? value) => false;

    bool IWritableNode.SetContainmentRaw(Containment containment, IWritableNode? node) => false;

    bool IWritableNode.AddContainmentsRaw(Containment containment, IWritableNode node) => false;

    bool IWritableNode.InsertContainmentsRaw(Containment containment, Index index, IWritableNode node) => false;

    bool IWritableNode.RemoveContainmentsRaw(Containment containment, IWritableNode node) => false;

    bool IWritableNode.SetReferenceRaw(Reference reference, ReferenceTarget? targets) => false;

    bool IWritableNode.AddReferencesRaw(Reference reference, ReferenceTarget target) => false;

    bool IWritableNode.InsertReferencesRaw(Reference reference, Index index, ReferenceTarget target) => false;

    bool IWritableNode.RemoveReferencesRaw(Reference reference, ReferenceTarget target) => false;
    public HashSet<IDerivedRelation> GetDerivationRelations() => throw new NotImplementedException();

    public IDerivation? GetDerivation() => throw new NotImplementedException();

    public bool AddDerivationRelation(IDerivedRelation derivedRelation) => throw new NotImplementedException();

    public bool RemoveDerivationRelation(IDerivedRelation derivedRelation) => throw new NotImplementedException();

    public void AddDerived<Tderived>(Tderived derived, IDerivation derivation) where Tderived : class, INode => throw new NotImplementedException();

    public void RemoveDerived(INode derived) => throw new NotImplementedException();

    public bool AddDerivedRaw<Tderived>(Tderived derived, IDerivation derivation) where Tderived : class, IWritableNode => throw new NotImplementedException();

    public bool RemoveDerivedRaw(IWritableNode derived) => throw new NotImplementedException();
}