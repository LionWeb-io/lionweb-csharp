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

namespace LionWeb.Protocol.Delta.Test.Json;

using Build.Languages.SubNamespace;
using Core;
using Core.M1;
using Core.Notification;
using Core.Notification.Forest;
using Core.Notification.Partition;
using Core.Serialization;
using Core.Test.Languages;
using Core.Test.Languages.Generated.V2024_1.CustomPrimitiveTypeLang;
using Core.Test.Languages.Generated.V2024_1.TestLanguage;
using Core.Utilities;
using Delta.Client;
using Delta.Repository;
using Message;
using Message.Command;
using Message.Event;
using System.Text.RegularExpressions;
using DataTypeTestConcept = Core.Test.Languages.Generated.V2024_1.TestLanguage.DataTypeTestConcept;
using LinkTestConcept = Core.Test.Languages.Generated.V2024_1.TestLanguage.LinkTestConcept;
using TestLanguageLanguage = Core.Test.Languages.Generated.V2024_1.TestLanguage.TestLanguageLanguage;

[TestClass]
public class JsonSerializationTests : JsonTestsBase
{
    private static IEnumerable<object[]> CollectAllDeltaMessages() => CollectAllMessages();

    [TestMethod]
    [DynamicData(nameof(CollectAllDeltaMessages), DynamicDataSourceType.Method)]
    public void Serialization(IDeltaContent delta, Type messageType)
    {
        var deltaSerializer = new DeltaSerializer();
        var serialized = deltaSerializer.Serialize(delta);
        var deserialized = deltaSerializer.Deserialize<IDeltaContent>(serialized);

        Assert.AreEqual(delta, deserialized);
    }

    private static IEnumerable<object[]> CollectMessagesInsideCompositeCommand() => CollectCommandMessages();

    [TestMethod]
    [DynamicData(nameof(CollectMessagesInsideCompositeCommand), DynamicDataSourceType.Method)]
    public void CompositeCommandSerialization(INonContinuedCommand command, Type commandType)
    {
        var deltaSerializer = new DeltaSerializer();
        var compositeCommand = new CompositeCommand([command], "compositeCommandId", []);
        var serialized = deltaSerializer.Serialize(compositeCommand);
        var deserialized = deltaSerializer.Deserialize<CompositeCommand>(serialized);
        Assert.AreEqual(compositeCommand, deserialized);
    }

    private static IEnumerable<object[]> CollectMessagesInsideCompositeEvent() => CollectEventMessages();

    [TestMethod]
    [DynamicData(nameof(CollectMessagesInsideCompositeEvent), DynamicDataSourceType.Method)]
    public void CompositeEventSerialization(INonContinuedDeltaEvent @event, Type eventType)
    {
        var deltaSerializer = new DeltaSerializer();
        var compositeEvent = new CompositeEvent([@event], null, []);
        var serialized = deltaSerializer.Serialize(compositeEvent);
        var deserialized = deltaSerializer.Deserialize<CompositeEvent>(serialized);
        deserialized.SequenceNumber = IDeltaEvent.DefaultEventSequenceNumber;

        Assert.AreEqual(compositeEvent, deserialized);
    }

    [TestMethod]
    public void NoPrettyPrinting()
    {
        var deltaSerializer = new DeltaSerializer();
        var serialized = deltaSerializer.Serialize(CreateAddChild());

        Assert.IsFalse(Regex.IsMatch(serialized, "\\s"), serialized);
    }

    [TestMethod]
    public void SerializeNumericNotificationId()
    {
        var notification = new PropertyAddedNotification(new DataTypeTestConcept("nodeId"), TestLanguageLanguage.Instance.DataTypeTestConcept_booleanValue_0_1, true,
            new NumericNotificationId("myBase", 23));

        var lionWebVersion = TestLanguageLanguage.Instance.LionWebVersion;
        var deltaSerializer = new DeltaSerializer();

        var deltaCommand = new NotificationToDeltaCommandMapper(new CommandIdProvider(), lionWebVersion).Map(notification);
        Assert.IsTrue(IdUtils.IsValid(deltaCommand.Id));
        Assert.IsTrue(IdUtils.IsValid(deltaCommand.CommandId!));
        var serializedCommand = deltaSerializer.Serialize(deltaCommand);
        Assert.AreEqual(
            """{"messageKind":"AddProperty","node":"nodeId","property":{"language":"TestLanguage","version":"0","key":"DataTypeTestConcept-booleanValue_0_1"},"newValue":"true","commandId":"1","additionalInfos":[]}""",
            serializedCommand);

        var deltaEvent = new NotificationToDeltaEventMapper(new ParticipationIdProvider(), lionWebVersion, new EventSequenceNumberProvider()).Map(notification);
        Assert.IsTrue(IdUtils.IsValid(deltaEvent.Id));
        Assert.IsTrue(IdUtils.IsValid(deltaEvent.OriginCommands![0].CommandId));
        Assert.IsTrue(IdUtils.IsValid(deltaEvent.OriginCommands![0].ParticipationId));
        var serializedEvent = deltaSerializer.Serialize(deltaEvent);
        Assert.AreEqual(
            """{"messageKind":"PropertyAdded","node":"nodeId","property":{"language":"TestLanguage","version":"0","key":"DataTypeTestConcept-booleanValue_0_1"},"newValue":"true","sequenceNumber":1,"originCommands":[{"participationId":"participationId1","commandId":"myBase__23"}],"additionalInfos":[]}""",
            serializedEvent);
    }

    [TestMethod]
    public void SerializeParticipationNotificationId()
    {
        var notification = new PropertyAddedNotification(new DataTypeTestConcept("nodeId"), TestLanguageLanguage.Instance.DataTypeTestConcept_booleanValue_0_1, true,
            new ParticipationNotificationId("myParticipation", "myCommand"));

        var lionWebVersion = TestLanguageLanguage.Instance.LionWebVersion;
        var deltaSerializer = new DeltaSerializer();

        var deltaCommand = new NotificationToDeltaCommandMapper(new CommandIdProvider(), lionWebVersion).Map(notification);
        Assert.IsTrue(IdUtils.IsValid(deltaCommand.Id));
        Assert.IsTrue(IdUtils.IsValid(deltaCommand.CommandId!));
        var serializedCommand = deltaSerializer.Serialize(deltaCommand);
        Assert.AreEqual(
            """{"messageKind":"AddProperty","node":"nodeId","property":{"language":"TestLanguage","version":"0","key":"DataTypeTestConcept-booleanValue_0_1"},"newValue":"true","commandId":"myCommand","additionalInfos":[]}""",
            serializedCommand);
        var deltaEvent = new NotificationToDeltaEventMapper(new ParticipationIdProvider(), lionWebVersion, new EventSequenceNumberProvider()).Map(notification);
        Assert.IsTrue(IdUtils.IsValid(deltaEvent.Id));
        Assert.IsTrue(IdUtils.IsValid(deltaEvent.OriginCommands![0].CommandId));
        Assert.IsTrue(IdUtils.IsValid(deltaEvent.OriginCommands![0].ParticipationId));
        var serializedEvent = deltaSerializer.Serialize(deltaEvent);
        Assert.AreEqual(
            """{"messageKind":"PropertyAdded","node":"nodeId","property":{"language":"TestLanguage","version":"0","key":"DataTypeTestConcept-booleanValue_0_1"},"newValue":"true","sequenceNumber":1,"originCommands":[{"participationId":"myParticipation","commandId":"myCommand"}],"additionalInfos":[]}""",
            serializedEvent);
    }

    [TestMethod]
    public void SerializeDuplicateNodeId()
    {
        var notification = new PartitionAddedNotification(new TestPartition("duplicate") { Links = [new LinkTestConcept("duplicate")] },
            new ParticipationNotificationId("myParticipation", "myCommand"));
        var lionWebVersion = TestLanguageLanguage.Instance.LionWebVersion;
        var mapper = new NotificationToDeltaCommandMapper(new CommandIdProvider(), lionWebVersion);
        var exception = Assert.ThrowsExactly<SerializerException>(() => mapper.Map(notification));
        Assert.AreEqual("nodes have same id 'duplicate': LionWeb.Core.Test.Languages.Generated.V2024_1.TestLanguage.LinkTestConcept", exception.Message);
    }

    [TestMethod]
    public void DeserializeDuplicateNodeId()
    {
        var lionWebVersion = TestLanguageLanguage.Instance.LionWebVersion;
        var deserializerBuilder = new DeserializerBuilder().WithLionWebVersion(lionWebVersion).WithLanguage(TestLanguageLanguage.Instance);
        var mapper = new DeltaCommandToNotificationMapper(new SharedNodeMap(), SharedKeyedMapBuilder.BuildSharedKeyMap([TestLanguageLanguage.Instance]), deserializerBuilder);
        var cmd = new AddPartition(new DeltaSerializationChunk([
            new SerializedNode { Id = "duplicate", Classifier = TestLanguageLanguage.Instance.TestPartition.ToMetaPointer() },
            new SerializedNode { Id = "duplicate", Classifier = TestLanguageLanguage.Instance.TestPartition.ToMetaPointer() }
        ]), "cmdId", []);
        var exception = Assert.ThrowsExactly<DeserializerException>(() => mapper.Map(cmd));
        Assert.AreEqual("Duplicate node with id=duplicate", exception.Message);
    }

    #region Command

    [TestMethod]
    public void Command_SerializeCustomPrimitiveType_Chunk()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept") { CustomNestedTypeOptional = new CustomType(3.14f, true) };
        var partition = new PrimitivePartition("partition");
        var notification = new ChildAddedNotification(partition, primitiveConcept, lang.PrimitivePartition_contents, 0,
            new ParticipationNotificationId("myParticipation", "myCommand"));
        var lionWebVersion = lang.LionWebVersion;
        var mapper = new NotificationToDeltaCommandMapper(new CommandIdProvider(), lionWebVersion) { SerializationHandler = new CustomTypeSerializationHandler() };
        IDeltaCommand deltaCommand = mapper.Map(notification);

        Assert.IsInstanceOfType<AddChild>(deltaCommand);
        var addChild = (AddChild)deltaCommand;

        var commandProperty = addChild.NewChild.Nodes.SelectMany(n => n.Properties).First(p => p.Property == lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer());
        Assert.AreEqual("""
                        "3.14"-"True"
                        """, commandProperty.Value);
    }

    [TestMethod]
    public void Command_DeserializeCustomPrimitiveType_Chunk()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept") { CustomNestedTypeOptional = new CustomType(3.14f, true) };
        var partition = new PrimitivePartition("partition") { Contents = [primitiveConcept] };

        var lionWebVersion = lang.LionWebVersion;
        var deserializerBuilder = new DeserializerBuilder().WithLionWebVersion(lionWebVersion).WithLanguage(lang).WithHandler(new CustomTypeDeserializationHandler());
        var mapper = new DeltaCommandToNotificationMapper(new SharedNodeMap(), SharedKeyedMapBuilder.BuildSharedKeyMap([lang]), deserializerBuilder);
        var cmd = new AddPartition(new DeltaSerializationChunk([
            new SerializedNode
            {
                Id = "partition",
                Classifier = lang.PrimitivePartition.ToMetaPointer(),
                Containments = [new SerializedContainment { Containment = lang.PrimitivePartition_contents.ToMetaPointer(), Children = ["concept"] }]
            },
            new SerializedNode
            {
                Id = "concept",
                Classifier = lang.PrimitiveConcept.ToMetaPointer(),
                Parent = "partition",
                Properties =
                [
                    new SerializedProperty
                    {
                        Property = lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer(),
                        Value = """
                                "3.14"-"True"
                                """
                    }
                ]
            }
        ]), "myCommand", []);
        var notification = mapper.Map(cmd);
        Assert.IsInstanceOfType<PartitionAddedNotification>(notification);

        AssertEquals([partition], [(INode)((PartitionAddedNotification)notification).NewPartition]);
    }

    [TestMethod]
    public void Command_SerializeCustomPrimitiveType_Property()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept");
        var propertyValue = new CustomType(3.14f, true);
        var notification = new PropertyAddedNotification(primitiveConcept, lang.PrimitiveConcept_customNestedTypeOptional, propertyValue,
            new ParticipationNotificationId("myParticipation", "myCommand"));
        var lionWebVersion = lang.LionWebVersion;
        var mapper = new NotificationToDeltaCommandMapper(new CommandIdProvider(), lionWebVersion) { SerializationHandler = new CustomTypeSerializationHandler() };
        IDeltaCommand deltaCommand = mapper.Map(notification);
        Assert.AreEqual(
            new AddProperty(
                "concept",
                lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer(),
                """
                "3.14"-"True"
                """,
                "myCommand",
                []),
            deltaCommand
        );
    }

    [TestMethod]
    public void Command_DeserializeCustomPrimitiveType_Property()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept");
        var partition = new PrimitivePartition("partition") { Contents = [primitiveConcept] };

        var lionWebVersion = lang.LionWebVersion;
        var deserializerBuilder = new DeserializerBuilder().WithLionWebVersion(lionWebVersion).WithLanguage(lang).WithHandler(new CustomTypeDeserializationHandler());
        var sharedNodeMap = new SharedNodeMap();
        sharedNodeMap.RegisterNode(partition);
        var mapper = new DeltaCommandToNotificationMapper(sharedNodeMap, SharedKeyedMapBuilder.BuildSharedKeyMap([lang]), deserializerBuilder);
        var cmd = new AddProperty(
            "concept",
            lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer(),
            """
            "3.14"-"True"
            """,
            "myCommand",
            []
        );
        var notification = mapper.Map(cmd);
        Assert.IsInstanceOfType<PropertyAddedNotification>(notification);

        Assert.AreEqual(new CustomType(3.14f, true), ((PropertyAddedNotification)notification).NewValue);
    }

    #endregion

    #region Event

    [TestMethod]
    public void Event_SerializeCustomPrimitiveType_Chunk()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept") { CustomNestedTypeOptional = new CustomType(3.14f, true) };
        var partition = new PrimitivePartition("partition");
        var notification = new ChildAddedNotification(partition, primitiveConcept, lang.PrimitivePartition_contents, 0,
            new ParticipationNotificationId("myParticipation", "myCommand"));

        var mapper = new NotificationToDeltaEventMapper(new ParticipationIdProvider(), lang.LionWebVersion, new EventSequenceNumberProvider())
        {
            SerializationHandler = new CustomTypeSerializationHandler()
        };
        var deltaEvent = mapper.Map(notification);

        Assert.IsInstanceOfType<ChildAdded>(deltaEvent);
        var childAdded = (ChildAdded)deltaEvent;

        var eventProperty = childAdded.NewChild.Nodes.SelectMany(n => n.Properties).First(p => p.Property == lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer());
        Assert.AreEqual("""
                        "3.14"-"True"
                        """, eventProperty.Value);
    }

    [TestMethod]
    public void Event_DeserializeCustomPrimitiveType_Chunk()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept") { CustomNestedTypeOptional = new CustomType(3.14f, true) };
        var partition = new PrimitivePartition("partition") { Contents = [primitiveConcept] };

        var lionWebVersion = lang.LionWebVersion;
        var deserializerBuilder = new DeserializerBuilder().WithLionWebVersion(lionWebVersion).WithLanguage(lang).WithHandler(new CustomTypeDeserializationHandler());

        var mapper = new DeltaEventToNotificationMapper(new SharedNodeMap(), SharedKeyedMapBuilder.BuildSharedKeyMap([lang]), deserializerBuilder);
        var evnt = new PartitionAdded(
            new DeltaSerializationChunk([
                new SerializedNode
                {
                    Id = "partition",
                    Classifier = lang.PrimitivePartition.ToMetaPointer(),
                    Containments = [new SerializedContainment { Containment = lang.PrimitivePartition_contents.ToMetaPointer(), Children = ["concept"] }]
                },
                new SerializedNode
                {
                    Id = "concept",
                    Classifier = lang.PrimitiveConcept.ToMetaPointer(),
                    Parent = "partition",
                    Properties =
                    [
                        new SerializedProperty
                        {
                            Property = lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer(),
                            Value = """
                                    "3.14"-"True"
                                    """
                        }
                    ]
                }
            ]),
            "partition"
            , [new CommandSource("myParticipation", "myCommand")],
            []
        );
        var notification = mapper.Map(evnt);
        Assert.IsInstanceOfType<PartitionAddedNotification>(notification);

        AssertEquals([partition], [(INode)((PartitionAddedNotification)notification).NewPartition]);
    }

    [TestMethod]
    public void Event_SerializeCustomPrimitiveType_Property()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept");
        var propertyValue = new CustomType(3.14f, true);
        var notification = new PropertyAddedNotification(primitiveConcept, lang.PrimitiveConcept_customNestedTypeOptional, propertyValue,
            new ParticipationNotificationId("myParticipation", "myCommand"));
        var lionWebVersion = lang.LionWebVersion;
        var mapper = new NotificationToDeltaEventMapper(new ParticipationIdProvider(), lionWebVersion, new EventSequenceNumberProvider())
        {
            SerializationHandler = new CustomTypeSerializationHandler()
        };
        var evnt = mapper.Map(notification);
        Assert.AreEqual(
            new PropertyAdded(
                "concept",
                lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer(),
                """
                "3.14"-"True"
                """,
                [new CommandSource("myParticipation", "myCommand")],
                []
            ),
            evnt
        );
    }

    [TestMethod]
    public void Event_DeserializeCustomPrimitiveType_Property()
    {
        var lang = CustomPrimitiveTypeLangLanguage.Instance;

        var primitiveConcept = new PrimitiveConcept("concept");
        var partition = new PrimitivePartition("partition") { Contents = [primitiveConcept] };

        var lionWebVersion = lang.LionWebVersion;
        var deserializerBuilder = new DeserializerBuilder().WithLionWebVersion(lionWebVersion).WithLanguage(lang).WithHandler(new CustomTypeDeserializationHandler());
        var sharedNodeMap = new SharedNodeMap();
        sharedNodeMap.RegisterNode(partition);
        var mapper = new DeltaEventToNotificationMapper(sharedNodeMap, SharedKeyedMapBuilder.BuildSharedKeyMap([lang]), deserializerBuilder);
        var evnt = new PropertyAdded(
            "concept",
            lang.PrimitiveConcept_customNestedTypeOptional.ToMetaPointer(),
            """
            "3.14"-"True"
            """,
            [new CommandSource("myParticipation", "myCommand")],
            []
        );
        var notification = mapper.Map(evnt);
        Assert.IsInstanceOfType<PropertyAddedNotification>(notification);

        Assert.AreEqual(new CustomType(3.14f, true), ((PropertyAddedNotification)notification).NewValue);
    }

    #endregion


    private static void AssertEquals(IEnumerable<INode?> expected, IEnumerable<INode?> actual)
    {
        List<IDifference> differences = new Comparer(expected.ToList(), actual.ToList()).Compare().ToList();
        Assert.IsFalse(differences.Count != 0, differences.DescribeAll(new()));
    }
}