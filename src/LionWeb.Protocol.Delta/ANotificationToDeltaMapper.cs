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

namespace LionWeb.Protocol.Delta;

using Core;
using Core.M1;
using Core.M3;
using Core.Serialization;
using Message;

public abstract class ANotificationToDeltaMapper
{
    private readonly LionWebVersions _lionWebVersion;
    private ISerializerVersionSpecifics? _propertySerializer;

    protected ANotificationToDeltaMapper(LionWebVersions lionWebVersion)
    {
        _lionWebVersion = lionWebVersion;
    }

    public ISerializerHandler? SerializationHandler { get; init; }

    protected DeltaSerializationChunk ToDeltaChunk(IReadableNode node)
    {
        var serializer = CreateSerializer();
        return new DeltaSerializationChunk(Enumerable.ToArray<SerializedNode>(serializer.Serialize(M1Extensions.Descendants(node, true, true))));
    }

    protected Serializer CreateSerializer() => new(_lionWebVersion) { Handler = SerializationHandler ?? new SerializerExceptionHandler() };

    protected PropertyValue? ToDelta(IReadableNode parent, Property property, Object newValue)
    {
        _propertySerializer ??= CreateSerializer().VersionSpecifics;

        return _propertySerializer.SerializeProperty(parent, property, newValue).Value;
    }
}