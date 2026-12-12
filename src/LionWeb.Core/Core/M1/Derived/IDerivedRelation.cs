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
/// Internal representation of the bidirectional connection between base node, derived node, and the <see cref="IDerivation"/>.
/// </summary>
public interface IDerivedRelation
{
    IReadableNode? Base { get; } 
    IReadableNode Derived { get; }
    
    NodeId BaseId { get; }
    NodeId DerivedId { get; }
    
    IDerivation Derivation { get; }

    static IDerivedRelation Create(IReadableNode @base, IReadableNode derived, IDerivation derivation) =>
        new DerivedRelation(@base, derived, derivation);
    
    static IDerivedRelation<T> Create<T>(IReadableNode @base, T derived, ITypedDerivation<T> derivation) where T : IReadableNode =>
        new DerivedRelation<T>(@base, derived, derivation);
}

public interface IDerivedRelation<T> : IDerivedRelation where T : IReadableNode
{
    IReadableNode IDerivedRelation.Derived => Derived;
    new T Derived { get; }

    IDerivation IDerivedRelation.Derivation => Derivation;
    new ITypedDerivation<T> Derivation { get; }
}

public record DerivedRelation : IDerivedRelation
{
    public DerivedRelation(IReadableNode Base, IReadableNode Derived, IDerivation Derivation)
    {
        this.Base = Base;
        this.BaseId = Base.GetId();
        this.Derived = Derived;
        this.Derivation = Derivation;
    }

    public DerivedRelation(NodeId BaseId, IReadableNode Derived, IDerivation Derivation)
    {
        this.BaseId = BaseId;
        this.Derived = Derived;
        this.Derivation = Derivation;
    }

    /// <inheritdoc />
    public IReadableNode? Base { get; }

    /// <inheritdoc />
    public NodeId BaseId { get; }

    /// <inheritdoc />
    public IReadableNode Derived { get; }

    /// <inheritdoc />
    public NodeId DerivedId => Derived.GetId();

    /// <inheritdoc />
    public IDerivation Derivation { get; }
}

public record DerivedRelation<T> : IDerivedRelation<T> where T : IReadableNode
{
    public DerivedRelation(IReadableNode Base, T Derived, ITypedDerivation<T> Derivation)
    {
        this.Base = Base;
        this.BaseId = Base.GetId();
        this.Derived = Derived;
        this.Derivation = Derivation;
    }

    public DerivedRelation(NodeId BaseId, T Derived, ITypedDerivation<T> Derivation)
    {
        this.BaseId = BaseId;
        this.Derived = Derived;
        this.Derivation = Derivation;
    }

    /// <inheritdoc />
    public IReadableNode? Base { get; }

    /// <inheritdoc />
    public NodeId BaseId { get; }

    /// <inheritdoc />
    public T Derived { get; }

    /// <inheritdoc />
    public NodeId DerivedId => Derived.GetId();

    /// <inheritdoc />
    public ITypedDerivation<T> Derivation { get; }
}