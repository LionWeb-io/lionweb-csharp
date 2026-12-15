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
    IReadableNode? Base { get; protected internal set; }
    IReadableNode Derived { get; }

    NodeId BaseId { get; }
    NodeId DerivedId { get; }

    IDerivation Derivation { get; }
}

public interface IDerivedRelation<T> : IDerivedRelation where T : IReadableNode
{
    IReadableNode IDerivedRelation.Derived => Derived;
    new T Derived { get; }

    IDerivation IDerivedRelation.Derivation => Derivation;
    new IDerivation<T> Derivation { get; }
}

public record DerivedRelation : IDerivedRelation
{
    private IReadableNode? _base;

    public DerivedRelation(IReadableNode Base, IReadableNode Derived, IDerivation Derivation) : this(Derived, Derivation, Base.GetId(), Base)
    {
    }

    public DerivedRelation(NodeId BaseId, IReadableNode Derived, IDerivation Derivation) : this(Derived, Derivation, BaseId, null)
    {
    }

    public DerivedRelation(IReadableNode Derived, IDerivation Derivation, NodeId BaseId, IReadableNode? Base)
    {
        this.Base = Base;
        this.BaseId = BaseId;
        this.Derived = Derived;
        this.Derivation = Derivation;
    }

    /// <inheritdoc cref="IDerivedRelation.Base" />
    public IReadableNode? Base
    {
        get => _base;
        protected internal set
        {
            _base = value;
            if (_base != null)
                BaseId = _base.GetId();
        }
    }

    /// <inheritdoc />
    IReadableNode? IDerivedRelation.Base
    {
        get => Base;
        set => Base = value;
    }

    /// <inheritdoc />
    public NodeId BaseId { get; protected internal set; }

    /// <inheritdoc />
    public IReadableNode Derived { get; }

    /// <inheritdoc />
    public NodeId DerivedId => Derived.GetId();

    /// <inheritdoc />
    public IDerivation Derivation { get; }
}

public record DerivedRelation<T> : IDerivedRelation<T> where T : IReadableNode
{
    private IReadableNode? _base;

    public DerivedRelation(IReadableNode Base, T Derived, IDerivation<T> Derivation) : this(Derived, Derivation, Base.GetId(), Base)
    {
    }

    public DerivedRelation(NodeId BaseId, T Derived, IDerivation<T> Derivation) : this(Derived, Derivation, BaseId, null)
    {
    }

    public DerivedRelation(T Derived, IDerivation<T> Derivation, NodeId BaseId, IReadableNode? Base)
    {
        this.Base = Base;
        this.BaseId = BaseId;
        this.Derived = Derived;
        this.Derivation = Derivation;
    }

    /// <inheritdoc cref="IDerivedRelation.Base" />
    public IReadableNode? Base
    {
        get => _base;
        protected internal set
        {
            _base = value;
            if (_base != null)
                BaseId = _base.GetId();
        }
    }

    /// <inheritdoc />
    IReadableNode? IDerivedRelation.Base
    {
        get => Base;
        set => Base = value;
    }

    /// <inheritdoc />
    public NodeId BaseId { get; protected internal set; }

    /// <inheritdoc />
    public T Derived { get; }

    /// <inheritdoc />
    public NodeId DerivedId => Derived.GetId();

    /// <inheritdoc />
    public IDerivation<T> Derivation { get; }
}