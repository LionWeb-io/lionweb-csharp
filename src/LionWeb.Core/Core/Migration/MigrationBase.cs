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

namespace LionWeb.Core.Migration;

using M2;
using M3;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Utilities;

/// Migrates instances from <see cref="OriginLanguageIdentity"/> to <see cref="DestinationLanguage"/>.
/// Implementers MUST use the setters in <see cref="MigrationHelperBase"/> instead of <see cref="IWritableNode.Set"/>
/// to avoid mixing languages of different migration rounds.
/// The migration toolkit (lookups, node creation and conversion, instance-of checks, feature accessors) lives in
/// <see cref="MigrationHelperBase"/>, which plain <see cref="IMigration"/> implementations can also use standalone.
public abstract class MigrationBase<TDestinationLanguage> : MigrationHelperBase, IMigration
    where TDestinationLanguage : Language
{
    /// Language we migrate <i>to</i>, as the compiled language type.
    /// <seealso cref="OriginLanguageIdentity"/>
    protected new TDestinationLanguage DestinationLanguage => (TDestinationLanguage)base.DestinationLanguage;

    /// <inheritdoc />
    public virtual int Priority { get; init; } = IMigration.DefaultPriority;

    /// Migrates instances from <paramref name="originLanguage"/> to <paramref name="destinationLanguage"/>.
    protected MigrationBase(LanguageIdentity originLanguage, TDestinationLanguage destinationLanguage)
        : base(originLanguage, destinationLanguage)
    {
    }

    /// Migrates instances from <tt>{ Key = <paramref name="destinationLanguage"/>.key, Version = <paramref name="originVersion"/> }</tt> to <paramref name="destinationLanguage"/>.
    protected MigrationBase(string originVersion, TDestinationLanguage destinationLanguage)
        : this(new LanguageIdentity(destinationLanguage.Key, originVersion), destinationLanguage)
    {
    }

    /// <inheritdoc />
    public virtual void Initialize(ILanguageRegistry languageRegistry)
    {
        LanguageRegistry = languageRegistry;
        if (RetagsOriginLanguage)
            RegisterDestinationLanguage();
    }

    private void RegisterDestinationLanguage()
    {
        if (OriginLanguageIdentity.Key != DestinationLanguage.Key ||
            OriginLanguageIdentity.Version == DestinationLanguage.Version)
            return;

        var destinationIdentity = LanguageIdentity.FromLanguage(DestinationLanguage);

        if (LanguageRegistry.TryGetLanguage(destinationIdentity, out _))
            return;

        if (DestinationLanguage is DynamicLanguage dynamicLang)
        {
            LanguageRegistry.RegisterLanguage(dynamicLang, OriginLanguageIdentity);
            return;
        }

        var dynamicDestination = new DynamicLanguageCloner(
                DestinationLanguage.LionWebVersion,
                LanguageRegistry.KnownLanguages.Where(l =>
                    l.Key != DestinationLanguage.Key || l.Version != DestinationLanguage.Version)
            )
            .Clone(DestinationLanguage);
        LanguageRegistry.RegisterLanguage(dynamicDestination);
    }

    /// <inheritdoc />
    /// <returns><c>true</c> if <paramref name="languageIdentities"/> includes <see cref="OriginLanguageIdentity"/>.</returns>
    public virtual bool IsApplicable(ISet<LanguageIdentity> languageIdentities) =>
        languageIdentities.Contains(OriginLanguageIdentity);

    /// Whether <see cref="Migrate"/> changes all usages of <see cref="OriginLanguageIdentity"/> to <see cref="DestinationLanguage"/>
    /// and <see cref="Initialize"/> registers the destination language.
    /// Override to <c>false</c> for migrations that don't retag languages themselves,
    /// e.g. when a separate <see cref="LanguageVersionMigration"/> handles the version change.
    protected virtual bool RetagsOriginLanguage => true;

    /// <inheritdoc />
    /// Executes <see cref="MigrateInternal"/> and afterward changes all usages of <see cref="OriginLanguageIdentity"/> to <see cref="DestinationLanguage"/>.
    public MigrationResult Migrate(List<LenientNode> inputRootNodes)
    {
        ResetInstanceOfCache();
        var result = MigrateInternal(inputRootNodes);
        if (!RetagsOriginLanguage)
            return result;

        if (!LanguageRegistry.TryGetLanguage(OriginLanguageIdentity, out var originLanguage))
            return result;

        if (originLanguage.Key == DestinationLanguage.Key && originLanguage.Version == DestinationLanguage.Version)
            return result;

        originLanguage.Key = DestinationLanguage.Key;
        originLanguage.Version = DestinationLanguage.Version;
        result = result with { Changed = true };

        return result;
    }

    /// Executes the actual migration.
    protected abstract MigrationResult MigrateInternal(List<LenientNode> inputRootNodes);
}
