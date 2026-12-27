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

using M1;
using M2;
using M3;
using Serialization;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

/// <inheritdoc cref="LionWeb.Core.Migration.IModelMigrator"/>
public class ModelMigrator : ILanguageRegistry, IModelMigrator
{
    private const int _maxMigrationRounds = 20;

    private readonly List<IMigration> _migrations = [];
    private readonly DeserializerBuilder _deserializerBuilder;
    private readonly SerializerBuilder _serializerBuilder;
    private readonly Dictionary<LanguageIdentity, DynamicLanguage> _initializedLanguages;

    private Dictionary<LanguageIdentity, DynamicLanguage> _currentRoundLanguages;

    /// <param name="lionWebVersion">Version of LionWeb standard to use for
    /// <see cref="Deserializer.LionWebVersion">deserializing</see>,
    /// <see cref="DynamicLanguageCloner">language adjustment</see>,
    /// and <see cref="Serializer.LionWebVersion">serialization</see>.</param>
    /// 
    /// <param name="languages">Languages we expect to see during the migration.
    /// We <i>can</i> handle unknown languages, classifiers, features etc.
    /// However, we <i>cannot</i> reconstruct complex inheritance hierarchies just from nodes;
    /// this might lead to serialization issues. 
    /// </param>
    [RequiresDynamicCode(ReflectiveBaseNodeFactory._dynamicEnumsRequireDynamicCode)]
    public ModelMigrator(LionWebVersions lionWebVersion, IEnumerable<Language> languages)
    {
        LionWebVersion = lionWebVersion;
        _initializedLanguages = new DynamicLanguageCloner(lionWebVersion).Clone(languages);
        foreach ((_, DynamicLanguage lang) in _initializedLanguages)
        {
            lang.SetFactory(new MigrationFactory(lang));
        }

        _currentRoundLanguages = new();
    }

    /// <inheritdoc />
    public int MaxMigrationRounds { get; init; } = _maxMigrationRounds;

    public DeserializerBuilder DeserializerBuilder
    {
        get => _deserializerBuilder;
        init
        {
            value.LionWebVersion.AssureCompatible(LionWebVersion);
            if (SerializerBuilder != null)
                value.LionWebVersion.AssureCompatible(SerializerBuilder.LionWebVersion);

            _deserializerBuilder = value;
        }
    }

    public SerializerBuilder SerializerBuilder
    {
        get => _serializerBuilder;
        init
        {
            value.LionWebVersion.AssureCompatible(LionWebVersion);
            if (DeserializerBuilder != null)
                value.LionWebVersion.AssureCompatible(DeserializerBuilder.LionWebVersion);

            _serializerBuilder = value;
        }
    }

    /// <inheritdoc />
    public async Task<bool> MigrateAsync(Stream inputUtf8JsonStream, Stream migratedUtf8JsonStream)
    {
        (List<IReadableNode> loaded, bool anyMatchingMigration) = await Deserialize(inputUtf8JsonStream);

        int migrationRound = 0;
        bool anyChange = false;
        bool changeInThisRound;
        var rootNodes = loaded.Cast<LenientNode>().ToList();

        if (!anyMatchingMigration)
        {
            if (inputUtf8JsonStream.CanSeek)
            {
                inputUtf8JsonStream.Seek(0, SeekOrigin.Begin);
                await inputUtf8JsonStream.CopyToAsync(migratedUtf8JsonStream);
            } else
            {
                await Serialize(migratedUtf8JsonStream, rootNodes);
            }

            return false;
        }

        do
        {
            CheckMigrationRounds(migrationRound);

            migrationRound++;
            changeInThisRound = false;

            _currentRoundLanguages = CollectUsedLanguages(rootNodes);
            var usedLanguages = _currentRoundLanguages.Keys.ToImmutableHashSet();
            var applicableMigrations = SelectApplicableMigrations(usedLanguages);

            foreach (var migration in applicableMigrations)
            {
                (var b, rootNodes) = migration.Migrate(rootNodes).Validate(rootNodes);
                changeInThisRound |= b;
                ValidateRootNodes(rootNodes, migration);
            }

            anyChange |= changeInThisRound;
        } while (changeInThisRound);

        await Serialize(migratedUtf8JsonStream, rootNodes);

        return anyChange;
    }

    private async Task<(List<IReadableNode> loaded, bool anyMatchingMigration)> Deserialize(Stream inputUtf8JsonStream)
    {
        var anyMatchingMigration = true;
        var builder = DeserializerBuilder ?? new DeserializerBuilder().WithLionWebVersion(LionWebVersion);
        var deserializer = builder
            .WithHandler(new MigrationDeserializerHandler(LionWebVersion, KnownLanguages,
                builder.Handler ?? new DeserializerExceptionHandler()))
            .WithLanguages(KnownLanguages).Build();

        var loaded = await JsonUtils.ReadNodesFromStreamAsync(inputUtf8JsonStream, deserializer,
            serializedVersion =>
        {
            UpdateSerializedLionWebVersion(serializedVersion);
            deserializer.LionWebVersion.AssureCompatible(serializedVersion);
        },
            langRefs =>
        {
            var usedLanguages = langRefs.Select(r => new LanguageIdentity(r.Key, r.Version)).ToHashSet();
            anyMatchingMigration = _migrations.Any(m => m.IsApplicable(usedLanguages));
            return !inputUtf8JsonStream.CanSeek || anyMatchingMigration;
        });

        return (loaded, anyMatchingMigration);
    }

    private void UpdateSerializedLionWebVersion(string? lionWebVersion)
    {
        if (lionWebVersion == null)
            return;

        foreach (var migration in _migrations.OfType<IMigrationWithLionWebVersion>())
            migration.SerializedLionWebVersion = lionWebVersion;
    }

    private void CheckMigrationRounds(int migrationRound)
    {
        if (migrationRound >= MaxMigrationRounds)
            throw new MaxMigrationRoundsExceededException(MaxMigrationRounds);
    }

    private Dictionary<LanguageIdentity, DynamicLanguage> CollectUsedLanguages(List<LenientNode> nodes) =>
        MigrationExtensions.CollectUsedLanguages(nodes)
            .ToDictionary(LanguageIdentity.FromLanguage, l => l);

    private IOrderedEnumerable<IMigration> SelectApplicableMigrations(ImmutableHashSet<LanguageIdentity> usedLanguages)
        => _migrations
            .Where(m => m.IsApplicable(usedLanguages))
            .OrderByDescending(m => m.Priority);

    private void ValidateRootNodes(List<LenientNode> rootNodes, IMigration migration)
    {
        var nullRootNodes = rootNodes
            .Where(n => n == null)
            .ToList();

        if (nullRootNodes.Count > 0)
            throw new InvalidRootNodesException(migration, "null root nodes");

        var nonRootNodes = rootNodes
            .Where(n => n.GetParent() != null)
            .ToList();

        var duplicateRootIds = rootNodes
            .GroupBy(n => n.GetId())
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .Distinct()
            .ToList();

        List<string> messages = [];
        if (nonRootNodes.Count != 0)
            messages.Add($"non-root nodes: {JoinNodeIds(nonRootNodes)}");

        if (duplicateRootIds.Count != 0)
            messages.Add($"duplicate ids: {JoinNodeIds(duplicateRootIds)}");

        if (messages.Count != 0)
            throw new InvalidRootNodesException(migration, string.Join("; ", messages));
        return;

        string JoinNodeIds(IEnumerable<IReadableNode> nodes) =>
            string.Join(", ", nodes.Select(n => n.GetId()));
    }

    private async Task Serialize(Stream migratedUtf8JsonStream, List<LenientNode> rootNodes)
    {
        var builder = SerializerBuilder ?? new SerializerBuilder().WithLionWebVersion(LionWebVersion);

        var serializer = builder
            .WithHandler(new MigrationSerializerHandler(builder.Handler ?? new SerializerExceptionHandler()))
            .Build();

        var allNodes = rootNodes.Descendants().ToList();
        await JsonUtils.WriteNodesToStreamAsync(migratedUtf8JsonStream, serializer, allNodes);
    }

    /// <inheritdoc />
    public void RegisterMigration(IMigration migration)
    {
        migration.Initialize(this);
        _migrations.Add(migration);
    }

    #region ILanguageRegistry

    /// <inheritdoc />
    public LionWebVersions LionWebVersion { get; }

    /// <inheritdoc />
    /// Languages are deduplicated by <see cref="LanguageIdentity"/>; on duplicates the current-round language wins.
    public IEnumerable<DynamicLanguage> KnownLanguages { get => _currentRoundLanguages.Values
        .Concat(_initializedLanguages.Values)
        .DistinctBy(LanguageIdentity.FromLanguage); }

    /// <inheritdoc />
    public bool TryGetLanguage(LanguageIdentity languageIdentity, [NotNullWhen(true)] out DynamicLanguage? language) =>
        _currentRoundLanguages.TryGetValue(languageIdentity, out language) ||
        _initializedLanguages.TryGetValue(languageIdentity, out language);

    /// <inheritdoc />
    public bool RegisterLanguage(DynamicLanguage language, LanguageIdentity? languageIdentity = null)
    {
        language.SetFactory(new MigrationFactory(language));
        return _currentRoundLanguages.TryAdd(languageIdentity ?? LanguageIdentity.FromLanguage(language), language);
    }

    /// <inheritdoc />
    public T Lookup<T>(T keyed) where T : IKeyed
    {
        var languageIdentity = LanguageIdentity.FromLanguage(keyed.GetLanguage());
        if (TryLookup<T>(keyed.Key, languageIdentity, out var result))
            return result;
        
        throw new UnknownLookupException(keyed.Key, languageIdentity);
    }

    /// <inheritdoc />
    public bool TryLookup<T>(string key, LanguageIdentity languageIdentity,[NotNullWhen(true)]  out T? result) where T : IKeyed
    {
        // BuiltIns elements are canonicalized to the LionWebVersion.BuiltIns singleton throughout the migration
        // pipeline: DynamicLanguageCloner resolves builtIns references to it (cf. DynamicLanguageCloner.TryLookup),
        // and MigrationDeserializerHandler fabricates features with it. KnownLanguages only ever contain
        // DynamicLanguages, so resolving a builtIns identity against them either fails or returns a non-canonical
        // dynamic clone -- breaking the one-object-per-(key+version)-identity invariant (e.g. IsInstanceOf against
        // builtIns interfaces threw UnknownLookupException, or yielded false negatives because AllSpecializations
        // matches the referenced singleton by reference). Resolve builtIns identities against the canonical
        // singleton instead, matching by key and kind. This also canonicalizes cross-version requests: within one
        // pipeline there is exactly one builtIns object per key, namely the migrator's LionWebVersion singleton.
        if (languageIdentity.Key == LionWebVersion.BuiltIns.Key)
            return MigrationExtensions.TryLookup<T>(key, LionWebVersion.BuiltIns, out result);

        if (!TryGetLanguage(languageIdentity, out var inputLanguageEquivalent))
        {
            result = default;
            return false;
        }

        return MigrationExtensions.TryLookup<T>(key, inputLanguageEquivalent, out result);
    }

    #endregion
}