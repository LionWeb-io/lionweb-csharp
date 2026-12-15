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

// ReSharper disable InconsistentNaming

namespace LionWeb.Core.VersionSpecific.V2026_1_Compatible;

using M1;
using M3;
using Utilities;
using V2023_1;
using V2024_1;
using V2026_1;

/// <see cref="IDeserializer"/> parts specific to LionWeb <see cref="IVersion2026_1_Compatible"/>.  
internal class DeserializerVersionSpecifics_2026_1_Compatible<T, H>(
    DeserializerBase<T, H> deserializer,
    DeserializerMetaInfo metaInfo,
    IDeserializerHandler handler)
    : DeserializerVersionSpecifics_2026_1<T, H>(deserializer, metaInfo, handler)
    where T : class, IReadableNode where H : class, IDeserializerHandler
{
    public override LionWebVersions Version => LionWebVersions.v2026_1_Compatible;

    protected override object? ConvertPrimitiveType(IReadableNode node, Feature property, PrimitiveType datatype,
        PropertyValue value)
    {
        var nodeId = node.GetId();
        return datatype switch
        {
            var b when
                BuiltInsLanguage_2023_1.Instance.Boolean.EqualsIdentity(b) ||
                BuiltInsLanguage_2024_1.Instance.Boolean.EqualsIdentity(b) ||
                BuiltInsLanguage_2026_1.Instance.Boolean.EqualsIdentity(b)
                =>
                bool.TryParse(value, out var result)
                    ? result
                    : _handler.InvalidPropertyValue<bool>(value, property, nodeId),
            var i when
                BuiltInsLanguage_2023_1.Instance.Integer.EqualsIdentity(i) ||
                BuiltInsLanguage_2024_1.Instance.Integer.EqualsIdentity(i) ||
                BuiltInsLanguage_2026_1.Instance.Integer.EqualsIdentity(i) =>
                int.TryParse(value, out var result)
                    ? result
                    : _handler.InvalidPropertyValue<int>(value, property, nodeId),
            // leave a String value as a string:
            var s when
                BuiltInsLanguage_2023_1.Instance.String.EqualsIdentity(s) ||
                BuiltInsLanguage_2024_1.Instance.String.EqualsIdentity(s) ||
                BuiltInsLanguage_2026_1.Instance.String.EqualsIdentity(s) =>
                value,
            _ => _handler.UnknownDatatype(value, datatype, property, node)
        };
    }

    public override void RegisterBuiltins()
    {
        RegisterLanguage(BuiltInsLanguage_2023_1.Instance);
        RegisterLanguage(BuiltInsLanguage_2024_1.Instance);
        RegisterLanguage(BuiltInsLanguage_2026_1.Instance);
    }

    private static readonly Dictionary<ResolveInfo, IKeyed?> _predefinedResolveInfos_2023_1 = new List<Language> { LionCoreLanguage_2023_1.Instance, BuiltInsLanguage_2023_1.Instance }
        .SelectMany(l => l.Descendants(n => true, true, false))
        .OfType<IKeyed>()
        .ToDictionary(k => k.Key, k => _predefinedResolveInfos.Values.FirstOrDefault(v => v.Name == k.Name));

    public override bool TryResolvePredefinedResolveInfo(ResolveInfo resolveInfo, out IKeyed? resolvedTarget) =>
        base.TryResolvePredefinedResolveInfo(resolveInfo, out resolvedTarget)
        || _predefinedResolveInfos_2023_1.TryGetValue(resolveInfo, out resolvedTarget);
}