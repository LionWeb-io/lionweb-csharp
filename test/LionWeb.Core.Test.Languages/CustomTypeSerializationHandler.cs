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

namespace LionWeb.Core.Test.Languages;

using Build.Languages;
using M1;
using M3;
using CustomNestedType = Build.Languages.SubNamespace.CustomType;

public class CustomTypeSerializationHandler : SerializerExceptionHandler
{
    public override string? UnknownDatatype(IReadableNode node, Feature property, object? value) => value switch
    {
        CustomType t => $"{t.a}\n{t.b}",
        CustomNestedType t => t.Serialize(),
        CustomEqualityType c => c.I.ToString(),
        CustomEnumType c => c.ToString(),
        CustomReferenceType c => c.ToString(),
        string s => s,
        int i => i.ToString(),
        bool b => b.ToString(),
        decimal d => d.ToString(),
        _ => base.UnknownDatatype(node, property, value)
    };
}

public class CustomTypeDeserializationHandler : DeserializerExceptionHandler
{
    public override object? UnknownDatatype(string? value, LanguageEntity datatype, Feature property, IReadableNode node)
    {
        if (property is not Property prop || value is null)
            return null;

        return prop.Type.Key switch
        {
            "key-CustomType" => Deserialize(value),
            "key-CustomNestedType" => CustomNestedType.Deserialize(value),
            "key-CustomEqualityType" => new CustomEqualityType(int.Parse(value)),
            "key-CustomEnumType" => Enum.TryParse<CustomEnumType>(value, out var e) ? e : null,
            "key-CustomReferenceType" => new CustomReferenceType { Value = value },
            "key-String" => value,
            "key-Integer" => int.Parse(value),
            "key-Int" => int.Parse(value),
            "key-Boolean" => bool.Parse(value),
            "key-Decimal" => decimal.Parse(value),
            _ => base.UnknownDatatype(value, datatype, property, node)
        };
    }

    private static CustomType Deserialize(string value)
    {
        var split = value.Split("\n");
        return new CustomType(split[0], int.Parse(split[1]));
    }
}