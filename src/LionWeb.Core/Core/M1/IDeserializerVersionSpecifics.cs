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

namespace LionWeb.Core.M1;

using M2;
using M3;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using VersionSpecific.V2023_1;
using VersionSpecific.V2024_1_Compatible;
using VersionSpecific.V2024_1;
using VersionSpecific.V2026_1_Compatible;
using VersionSpecific.V2026_1;

/// Externalized logic of <see cref="IDeserializer"/>, specific to one version of LionWeb standard.
public interface IDeserializerVersionSpecifics : IVersionSpecifics
{
    /// <summary>
    /// Creates an instance of <see cref="IDeserializerVersionSpecifics"/> that implements <paramref name="lionWebVersion"/>.
    /// </summary>
    /// <exception cref="UnsupportedVersionException"></exception>
    public static IDeserializerVersionSpecifics Create<T, H>(LionWebVersions lionWebVersion, DeserializerBase<T, H> deserializer, DeserializerMetaInfo metaInfo, IDeserializerHandler handler)
        where T : class, IReadableNode where H : class, IDeserializerHandler => lionWebVersion switch
    {
        IVersion2023_1 => new DeserializerVersionSpecifics_2023_1<T, H>(deserializer, metaInfo, handler),
        IVersion2024_1 => new DeserializerVersionSpecifics_2024_1<T, H>(deserializer, metaInfo, handler),
        IVersion2024_1_Compatible => new DeserializerVersionSpecifics_2024_1_Compatible<T, H>(deserializer, metaInfo, handler),
        IVersion2026_1 => new DeserializerVersionSpecifics_2026_1<T, H>(deserializer, metaInfo, handler),
        IVersion2026_1_Compatible => new DeserializerVersionSpecifics_2026_1_Compatible<T, H>(deserializer, metaInfo, handler),
        _ => throw new UnsupportedVersionException(lionWebVersion)
    };

    /// Registers all relevant builtins. 
    void RegisterBuiltins();

    /// Converts the low-level string representation <paramref name="value"/> of <paramref name="property"/> into the internal LionWeb-C# representation.
    /// <seealso cref="Deserializer.DeserializeProperties"/>
    object? ConvertDatatype(IReadableNode node, Feature property, LanguageEntity datatype, PropertyValue? value);

    /// <summary>
    /// Tries to resolve <paramref name="resolveInfo"/> in pre-defined languages.
    /// </summary>
    /// <returns><see langword="true"/> if this method <i>should</i> be able to resolve <paramref name="resolveInfo"/>; <see langword="false"/> otherwise.</returns>
    bool TryResolvePredefinedResolveInfo(ResolveInfo resolveInfo, out IKeyed? resolvedTarget);
}

internal abstract class DeserializerVersionSpecificsBase<T, H>(
    DeserializerBase<T, H> deserializer,
    DeserializerMetaInfo metaInfo,
    IDeserializerHandler handler)
    : IDeserializerVersionSpecifics
    where T : class, IReadableNode where H : class, IDeserializerHandler
{
    private readonly IDeserializer _deserializer = deserializer;
    internal readonly DeserializerMetaInfo _metaInfo = metaInfo;
    internal readonly IDeserializerHandler _handler = handler;

    public abstract LionWebVersions Version { get; }

    public abstract void RegisterBuiltins();

    public abstract object? ConvertDatatype(IReadableNode node, Feature property, LanguageEntity datatype,
        PropertyValue? value);

    protected void RegisterLanguage(Language language)
    {
        switch (_deserializer)
        {
            case ILanguageDeserializer l:
                l.RegisterDependentLanguage(language);
                break;
            default:
                _deserializer.RegisterInstantiatedLanguage(language);
                break;
        }
    }

    protected Enum? ConvertEnumeration(IReadableNode nodeId, Feature property, Enumeration enumeration, PropertyValue value)
    {
        var literal = enumeration.Literals.FirstOrDefault(literal => literal.Key == value);

        if (literal != null && _metaInfo.LookupFactory(enumeration.GetLanguage(), out var factory))
        {
            Enum? result = factory.GetEnumerationLiteral(literal);
            if (result != null)
            {
                return result;
            }
        }

        return _handler.UnknownEnumerationLiteral(value, enumeration, property, nodeId);
    }

    public abstract bool TryResolvePredefinedResolveInfo(ResolveInfo resolveInfo, out IKeyed? resolvedTarget);

    private protected IStructuredDataTypeInstance? ConvertStructuredDataType(IReadableNode node, Feature property,
        StructuredDataType sdt, PropertyValue value) =>
        TryParseSdt(value, out var jsonObject)
            ? ConvertSdt(node, property, sdt, jsonObject)
            : UnknownSdt(node, property, sdt, value);

    /// Returns <see langword="false"/> if <paramref name="json"/> is not a JSON object,
    /// or any part of it is malformed.
    private static bool TryParseSdt(string json, [NotNullWhen(true)] out JsonObject? jsonObject)
    {
        try
        {
            // JsonNode does not use reflection, so this also works where
            // reflection-based serialization is disabled (trimmed and AOT apps).
            jsonObject = JsonNode.Parse(json) as JsonObject;
            ValidateContent(jsonObject);
        } catch (Exception e) when (e is JsonException or ArgumentException or InvalidOperationException)
        {
            // JsonNode.Parse throws ArgumentException if json is broken UTF-16, e.g. contains half of an emoji.
            jsonObject = null;
        }

        return jsonObject != null;
    }

    /// <see cref="JsonNode"/> reads its content only on access, so we read every key and string here,
    /// to make malformed content throw now and not in the middle of the conversion.
    private static void ValidateContent(JsonNode? jsonNode)
    {
        switch (jsonNode)
        {
            case JsonObject jsonObject:
                foreach ((_, JsonNode? value) in jsonObject)
                    ValidateContent(value);
                break;
            case JsonArray jsonArray:
                foreach (JsonNode? item in jsonArray)
                    ValidateContent(item);
                break;
            case JsonValue jsonValue when jsonValue.GetValueKind() == JsonValueKind.String:
                jsonValue.GetValue<string>();
                break;
        }
    }

    private IStructuredDataTypeInstance? ConvertSdt(IReadableNode node, Feature property, StructuredDataType sdt,
        JsonObject jsonObject)
    {
        var fieldValues = new FieldValues();

        foreach ((var key, JsonNode? jsonNode) in jsonObject)
        {
            var field = sdt.Fields.FirstOrDefault(f => f.Key == key) ??
                        _handler.UnknownField(key, sdt, property, node);
            if (field != null)
                fieldValues.Add(field, ConvertFieldValue(node, property, sdt, field, jsonNode));
        }

        return _metaInfo.LookupFactory(property.GetLanguage(), out var factory)
            ? factory.CreateStructuredDataTypeInstance(sdt, fieldValues)
            : UnknownSdt(node, property, sdt, jsonObject.ToString());
    }

    private object? ConvertFieldValue(IReadableNode node, Feature property, StructuredDataType sdt, Field field,
        JsonNode? jsonNode) => (field.Type, jsonNode) switch
        {
            (_, null) => null,
            (StructuredDataType nestedSdt, JsonObject nestedObject) =>
                ConvertSdt(node, property, nestedSdt, nestedObject),
            (not StructuredDataType, JsonValue j) when j.GetValueKind() == JsonValueKind.String =>
                ConvertDatatype(node, property, field.Type, j.GetValue<string>()),
            _ => _handler.UnknownDatatype(jsonNode.ToString(), sdt, property, node)
        };

    private IStructuredDataTypeInstance? UnknownSdt(IReadableNode node, Feature property, StructuredDataType sdt,
        string value) =>
        _handler.UnknownDatatype(value, sdt, property, node) as IStructuredDataTypeInstance;

    protected static IEnumerable<(ResolveInfo, IKeyed)> CollectPredefinedResolveInfos(Language language, string prefix) => language
        .Descendants(n => true, true, false)
        .OfType<IKeyed>()
        .Select(k => (prefix + (k is Feature f ? f.GetFeatureClassifier().Name + "." + k.Name : k.Name), k));
}