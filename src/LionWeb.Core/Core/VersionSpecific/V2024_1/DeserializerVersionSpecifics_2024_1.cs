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

namespace LionWeb.Core.VersionSpecific.V2024_1;

using M1;
using M2;
using M3;

/// <see cref="IDeserializer"/> parts specific to LionWeb <see cref="IVersion2023_1"/>.  
internal class DeserializerVersionSpecifics_2024_1<T, H>(
    DeserializerBase<T, H> deserializer,
    DeserializerMetaInfo metaInfo,
    IDeserializerHandler handler)
    : DeserializerVersionSpecificsBase<T, H>(deserializer, metaInfo, handler)
    where T : class, IReadableNode where H : class, IDeserializerHandler
{
    public override LionWebVersions Version => LionWebVersions.v2024_1;

    public override void RegisterBuiltins() =>
        RegisterLanguage(BuiltInsLanguage_2024_1.Instance);

    public override object? ConvertDatatype(IReadableNode node, Feature property,
        LanguageEntity datatype, PropertyValue? value)
    {
        var convertedValue = (datatype, value) switch
        {
            (_, null) => null,
            (PrimitiveType p, { } v) => ConvertPrimitiveType(node, property, p, v),
            (Enumeration enumeration, { } v) => ConvertEnumeration(node, property, enumeration, v),
            (StructuredDataType sdt, { } v) => ConvertStructuredDataType(node, property, sdt, v),
            var (_, v) => _handler.UnknownDatatype(v, datatype, property, node)
        };
        return convertedValue;
    }

    protected virtual object? ConvertPrimitiveType(IReadableNode node, Feature property, PrimitiveType datatype,
        PropertyValue value)
    {
        var nodeId = node.GetId();
        return datatype switch
        {
            var b when b == BuiltInsLanguage_2024_1.Instance.Boolean => bool.TryParse(value, out var result)
                ? result
                : _handler.InvalidPropertyValue<bool>(value, property, nodeId),
            var i when i == BuiltInsLanguage_2024_1.Instance.Integer => int.TryParse(value, out var result)
                ? result
                : _handler.InvalidPropertyValue<int>(value, property, nodeId),
            // leave a String value as a string:
            var s when s == BuiltInsLanguage_2024_1.Instance.String => value,
            _ => _handler.UnknownDatatype(value, datatype, property, node)
        };
    }

    protected static readonly Dictionary<ResolveInfo, IKeyed> _predefinedResolveInfos = CollectPredefinedResolveInfos(LionCoreLanguage_2024_1.Instance, ILionCoreLanguage.ResolveInfoPrefix)
        .Concat(CollectPredefinedResolveInfos(BuiltInsLanguage_2024_1.Instance, IBuiltInsLanguage.ResolveInfoPrefix))
        .ToDictionary();

    public override bool TryResolvePredefinedResolveInfo(ResolveInfo resolveInfo, out IKeyed? resolvedTarget) =>
        _predefinedResolveInfos.TryGetValue(resolveInfo, out resolvedTarget);
}