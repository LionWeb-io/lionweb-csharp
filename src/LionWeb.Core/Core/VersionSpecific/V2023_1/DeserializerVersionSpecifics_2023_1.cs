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

namespace LionWeb.Core.VersionSpecific.V2023_1;

using M1;
using M3;

/// <see cref="IDeserializer"/> parts specific to LionWeb <see cref="IVersion2023_1"/>.  
internal class DeserializerVersionSpecifics_2023_1<T, H>(
    DeserializerBase<T, H> deserializer,
    DeserializerMetaInfo metaInfo,
    IDeserializerHandler handler)
    : DeserializerVersionSpecificsBase<T, H>(deserializer, metaInfo, handler)
    where T : class, IReadableNode where H : class, IDeserializerHandler
{
    public override LionWebVersions Version => LionWebVersions.v2023_1;

    public override void RegisterBuiltins() =>
        RegisterLanguage(BuiltInsLanguage_2023_1.Instance);

    public override object? ConvertDatatype(IReadableNode node, Feature property, LanguageEntity datatype,
        PropertyValue? value)
    {
        var convertedValue = (datatype, value) switch
        {
            (_, null) => null,
            (PrimitiveType p, { } v) => ConvertPrimitiveType(node, property, p, v),
            (Enumeration enumeration, { } v) => ConvertEnumeration(node, property, enumeration, v),
            var (_, v) => _handler.UnknownDatatype(v, datatype, property, node)
        };
        return convertedValue;
    }

    private object? ConvertPrimitiveType(IReadableNode node, Feature property, PrimitiveType datatype, PropertyValue value)
    {
        var nodeId = node.GetId();
        return datatype switch
        {
            var b when b == BuiltInsLanguage_2023_1.Instance.Boolean =>
                bool.TryParse(value, out var result)
                    ? result
                    : _handler.InvalidPropertyValue<bool>(value, property, nodeId),
            var i when i == BuiltInsLanguage_2023_1.Instance.Integer =>
                int.TryParse(value, out var result)
                    ? result
                    : _handler.InvalidPropertyValue<int>(value, property, nodeId),
            // leave both a String and JSON value as a string:
            var s when s == BuiltInsLanguage_2023_1.Instance.String ||
                       s == BuiltInsLanguage_2023_1.Instance.Json => value,
            _ => _handler.UnknownDatatype(value, datatype, property, node)
        };
    }

    private static readonly Dictionary<ResolveInfo, IKeyed> _predefinedResolveInfos = new List<Language> { LionCoreLanguage_2023_1.Instance, BuiltInsLanguage_2023_1.Instance }
        .SelectMany(l => l.Descendants(n => true, true, false))
        .OfType<IKeyed>()
        .ToDictionary(k => k.Key, k => k);

    public override bool TryResolvePredefinedResolveInfo(ResolveInfo resolveInfo, out IKeyed? resolvedTarget) =>
        _predefinedResolveInfos.TryGetValue(resolveInfo, out resolvedTarget);
}