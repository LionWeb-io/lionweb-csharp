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

namespace LionWeb.Core.Migration;

using M3;

/// Context for resolving the <see cref="Language"/> of an enumeration-literal instance value set on a node.
/// Passed to the <c>resolveWithDomainKnowledge</c> callback of the opt-in
/// <c>CollectUsedLanguages</c> overload in <see cref="MigrationExtensions"/>.
/// <param name="NodeId">Id of the node whose property carries the value.</param>
/// <param name="PropertyKey">Key of the enumeration-typed property the value is set on.</param>
/// <param name="EnumType">Runtime type of the value.</param>
/// <param name="LiteralKey">LionCore key of the enumeration literal, if known.</param>
/// <param name="Value">The raw instance value.</param>
public record EnumValueLanguageContext(NodeId NodeId, MetaPointerKey PropertyKey, Type EnumType,
    MetaPointerKey? LiteralKey, object Value);
