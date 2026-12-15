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

namespace LionWeb.Core.Test.NodeApi.Generated.Derived;

using Languages.Generated.V2024_1.TestLanguage;
using M1.Derived;

internal record UntypedDerivation(string Kind, string? Flavor) : IDerivation
{
    IDerivedRelation IDerivation.ToDerivationRelation(IReadableNode derivedNode, IReadableNode? baseNode, string? baseNodeId = null) =>
        new DerivedRelation(derivedNode, this, baseNodeId ?? baseNode?.GetId(), baseNode);
}

internal record TypesystemCs : IDerivation<TestAnnotation>
{
    public string Kind => "typesystem";
    public string Flavor => "cs";
}

internal record TypesystemJava : IDerivation<IReadableNode>
{
    public string Kind => "typesystem";
    public string Flavor => "java";
}