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

public static class IReadableNodeDerivedExtensions
{
    public static IEnumerable<IReadableNode> GetBaseNodes(this IReadableNode self) =>
        self.GetDerivationRelations()
            .Where(r => r.Derived == self && r.Base is not null)
            .Select(r => r.Base)!;

    public static IEnumerable<IReadableNode> GetDerivedNodes(this IReadableNode self, IDerivation? derivation = null)
    {
        IEnumerable<IDerivedRelation> derivedRelations = derivation is { } der
            ? self.GetDerivationRelations()
                .Where(r => r.Derivation.Equals(der))
            : self.GetDerivationRelations();

        return derivedRelations
            .Where(r => r.Base == self)
            .Select(r => r.Derived);
    }

    public static IEnumerable<T> GetDerivedNodes<T>(this IReadableNode self, ITypedDerivation<T> derivation) where T : IReadableNode =>
        self.GetDerivationRelations()
            .OfType<IDerivedRelation<T>>()
            .Where(r => r.Derivation.Equals(derivation) && r.Base == self)
            .Select(r => r.Derived);
}