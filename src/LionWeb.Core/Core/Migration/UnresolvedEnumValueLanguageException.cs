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

/// Thrown when the language of an enumeration-literal instance value cannot be resolved during opt-in
/// enumeration-value language collection, and no <c>resolveWithDomainKnowledge</c> callback supplied one.
public class UnresolvedEnumValueLanguageException(EnumValueLanguageContext context)
    : MigrationExceptionBase($"Cannot resolve the language of enumeration value '{context.Value}' (type {context.EnumType.FullName}, literal key {context.LiteralKey ?? "<unknown>"}) set on property '{context.PropertyKey}' of node '{context.NodeId}'. " +
                $"Pass a resolveWithDomainKnowledge callback to CollectUsedLanguages to supply the language from domain knowledge.")
{
    /// The context of the unresolvable enumeration value.
    public EnumValueLanguageContext Context { get; } = context;
}
