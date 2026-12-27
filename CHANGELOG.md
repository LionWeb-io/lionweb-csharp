# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres _loosely_ to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.7.0] - tbd
### Added
### Fixed
* `LionWebClient.SignOn()` mixed up repositoryId and queryId parameters.
* `M1Extensions.ReplaceWith()` threw `DuplicateNodeIdException` or emitted wrong `NodeReplacedNotification` if replacing a node with one of its children.
* `LenientNode` didn't handle empty string properties correctly.
* `Comparer` now handles arbitrary property types.
* `LanguageDeserializer` now detects duplicate node ids in annotations.
* Fixes for edge cases in (de)serializing references to predefined language elements.
* `M1Extension.GetPartition()` throws `TreeShapeException` if called on circular tree with no `IPartitionInstance` in it.
* Support custom primitive datatypes in delta (de)serialization.
* Support custom primitives datatypes in `Hasher`; throw `SerializerException` if unsupported.
* Fixed duplicated, order-dependent, and not 100 % `LenientNode`-compatible `MigrationBase.IsInstanceOf()` and `.CollectUsedLanguages()`.
* Better handling of dynamically created enums and builtins in `MigrationBase`.
* Enums of generated languages work in NativeAOT applications.
* NativeAOT applications get a build warning on `ModelMigrator`: enumeration values of dynamic languages do not work there.
* Custom node factories can create structured data type instances with `StructuredDataTypeInstanceFor()`.
### Changed
* Renamed delta command `MoveChildFromOtherContainment` -> `MoveChildFromContainmentInOtherParent`.
* Renamed delta event `ChildMovedFromOtherContainment` -> `ChildMovedFromContainmentInOtherParent`
  and notification `ChildMovedFromOtherContainmentNotification` -> `ChildMovedFromContainmentInOtherParentNotification`.
* Renamed delta command `MoveAndReplaceChildFromOtherContainment` -> `MoveAndReplaceChildFromContainmentInOtherParent`.
* Renamed delta event `ChildMovedAndReplacedFromOtherContainment` -> `ChildMovedAndReplacedFromContainmentInOtherParent`
  and notification `ChildMovedAndReplacedFromOtherContainmentNotification` -> `ChildMovedAndReplacedFromContainmentInOtherParentNotification`.
* Renamed delta command `MoveChildInSameContainment` -> `MoveChildInSameContainmentInSameParent`.
* Renamed delta event `ChildMovedInSameContainment` -> `ChildMovedInSameContainmentInSameParent`
  and notification `ChildMovedInSameContainmentNotification` -> `ChildMovedInSameContainmentInSameParentNotification`.
* Renamed delta command `MoveAndReplaceChildInSameContainment` -> `MoveAndReplaceChildInSameContainmentInSameParent`.
* Renamed delta event `ChildMovedAndReplacedInSameContainment` -> `ChildMovedAndReplacedInSameContainmentInSameParent`
  and notification `ChildMovedAndReplacedInSameContainmentNotification` -> `ChildMovedAndReplacedInSameContainmentInSameParentNotification`.
* Made all delta `AdditionalInfos` parameters non-nullable.
* Moved `IdComparer` to `LionWeb.Core.Utilities` as it's generally useful.
* Moved `SameIdCloner` to `LionWeb.Core.Utilities` as it's generally useful.
* Undefined enumeration values are reported with an `ArgumentException` naming value and enumeration.
### Removed
### Deprecated
### Security

## [0.6.0] - 2026-09-09
### Added
* Added `IGlobalM2Cache`, defaults to unset. If available, used by `M2Extensions`.
* Added `ReusableDeserializer` to avoid initialization effort during delta deserialization.
* Added `IChildNotification` and `IAnnotationNotification` marker interfaces.
* Added `M1Extension.Descendants()` with filter.
* Introduced `FilteringSerializer` to omit nodes from serialization by filter.
* Introduced `IWritableAnnotationInstance` as combination of `IAnnotationInstance` and `IWritableNode`.
* Clarified semantics of `INotification.AffectedNodes`.
### Fixed
* `InsertBefore()` and `InsertAfter()` works now with annotations.
* Moving or replacing nodes between partitions and free-floating nodes produces the proper added/deleted notifications.
* Fixed `newIndex` calculation when moving/replacing nodes in the same containment.
* Fixed resolving nodes or references to target nodes created within the same `CompositeCommand` / `CompositeEvent`.
### Changed
* Adjusted to latest spec changes:
  * `AdditionalInfo`: `Distribute` flag, Dictionary instead of array of `AdditionalInfoData`
  * `ReconnectRequest`: added `DeltaProtocolVersion`, `ClientId`, `RepositoryId`
  * Introduced `IDeltaSplittable` and `IDeltaContinued` types (no functionality yet)
  * Introduced `ICustomDeltaContent` types (no functionality yet)
  * Introduced `IndexOffset` to all move/moveAndReplace in same list
* Don't send notification if `NotificationComposer` didn't receive any notifications.
* Ensure unique event sequence numbers.
* Simplified notification processing in `LionWebRepository`.
### Removed
### Deprecated
### Security

## [0.5.0] - 2026-06-19

This release focuses on performance.
In our tests, we gained in all measured use cases:

| Use case    | Speed  | Memory |
|-------------|--------|--------|
| Serialize   | + 48 % | -47 %  |
| Deserialize | + 30 % | -30 %  |
| Replicate   | + 48 % | -51 %  |
| Migrate     | +260 % | - 6 %  |

### Added
* Small cli project to run profilers.
* Introduced `M2Extensions.AsAnnotations()`
* Added `INotificationFilter.Handles()`, as we don't care about which notification type we're handling.
* `IReferenceNotification` grouping interface.
* Added `CompositeEvent` members `SequenceNumber` and `OriginCommands` to JSON.
### Fixed
* Mappers + replicator support all kinds of messages (except `ChangeClassifier`).
* `MigrationDeserializerHandler` created way too many M2 instances for unknown keys.
### Changed
* Made `SerializedNode` and related record members non-required.
* Optimizations to `Serializer`.
* **Breaking change** Declared `ICompressedId`, `CompressedMetaPointer` and `CompressedIdConfig` obsolete.
  All public methods using these types have now overloads using `NodeId` and `MessagePointer` instead.
  Customizations of `IDeserializerHandler` might need to change the type of overloaded methods.
* Simplified `INotificationPipe` and `NotificationPipeBase`.
* Simplified NotificationEmitter classes.
* Multiple link fields in generated classes are not initialized by default anymore, but only on first access. No change to external behavior, but saves some memory.
* Removed `ReadableNodeBase._m3`.
* Changed `ReadableNodeBase._annotations` to _private_; use `ReadOnlyAnnotations()` / WritableAnnotations() instead.
* Marked `IDeltaEvent.OriginCommands` non-nullable.
* Replaced most LINQ by loops in `Serializer`, `Deserializer`, and `Children()`.
* `JsonUtils.ReadNodesFromStream[Async]()` got an additional parameter `languageReferencesChecker` to inspect the `languages` section of a serialization chunk.
* `ModelMigrator` uses aforementioned `languageReferencesChecker`.
### Removed
* Removed `sender` parameter from most notification pipe classes, as it's not used.
* Removed `INotificationSender.Send()`.
### Deprecated
* `INotificationSender.Subscribe()` and `.Unsubscribe()`
* `INotificationFilter.Handles(Type[])`
### Security

## [0.4.7] - 2026-05-21
### Added
### Fixed
* Use nodeId-compatible strings for commandId everywhere.
### Changed
* Enabled AOT-optimized JSON (de)serialization for delta messages.
* Delta message JSON are not formatted (pretty-printed) anymore.
* Enabled `<IsAotCompatible>`.
### Removed
* Removed `DeltaProtocolTypeResolver` (superseded by AOT-optimized `LionWebDeltaSerializerContext`)
### Deprecated
### Security

## [0.4.6] - 2026-05-05
### Added
* Added `INode.ReverseInPlace(containment)` and `INode.ReverseInPlace(reference)`.
### Fixed
* Indexes for `ChildMovedInSameContainmentNotification` were sometimes off. 
* `IWritableNode.DetachFromParent()` emits a notification.
* `UnresolvedReferencesManager` now handles deleted nodes and reference edits.
### Changed
* Made `Comparer.RegisterSurplusFeature()` accessible to customization.
### Removed
### Deprecated
* `IWritableNode.DetachChild(IWritableNode child)` -- use `DetachChild(IWritableNode child, bool notify)` instead.
### Security

## [0.4.5] - 2026-04-16
### Added
* Added `INotificationPipe.Disconnect()`, symmetric to `ConnectTo()`
### Fixed
* Reduced memory leakage from notification pipes.
### Changed
* Changed `Comparer.SetParent()` visibility to _protected_ to ease custom comparer implementations.
### Removed
### Deprecated
### Security

## [0.4.4] - 2026-04-10
### Added
### Fixed
* `LenientNode.DetachFromParent()` didn't work if parent had more than one containment [#194](https://github.com/LionWeb-io/lionweb-csharp/issues/194).
### Changed
* Bumped Utf8JsonAsyncStreamReader dependency to v2.1.0 [#193](https://github.com/LionWeb-io/lionweb-csharp/issues/193).
### Removed
### Deprecated
### Security

## [0.4.3] - 2026-03-24
### Added
* added deserializer builder option for references to M2 elements
### Fixed
### Changed
### Removed
### Deprecated
### Security

## [0.4.2] - 2026-03-17
### Added
### Fixed
### Changed
* renamed ProtocolMessage -> AdditionalInfo [#430](https://github.com/LionWeb-io/specification/issues/430)
* renamed properties xxxTarget -> xxxReference in Reference-related delta messages
* added ListPartitions parameters depthLimit + split
* renamed LionWeb 2025.1 -> 2026.1

### Removed
* removed SubscribeToChangingPartitions partitions parameter [#425](https://github.com/LionWeb-io/specification/issues/425)

### Deprecated
### Security

## [0.4.1] - 2026-02-19
### Added
### Fixed
* Generate proper Xdoc XML summary tags
### Changed
### Removed
### Deprecated
### Security

## [0.4.0] - 2026-01-21
### Added
* Introduced `NodeBuilder` to emit Roslyn AST that creates a LionWeb node instance. 
* Added Generator extension to mark non-specialized Classifiers as `sealed`.
* Added Generator extension to add annotations to generated M2 types.
* Enable attaching annotations to generated M2 types.
* Added `M1Extensions.WithAnnotation()` to fluently add an annotation to a node.
* Added `GeneratorFacade` extension `PersistFilePerType()` to generate one file per generated type.
* `INewNodeNotification` and `IDeletedNodeNotification` to mark notifications that add/remove nodes from the (notified) world.
* `GeneratorFacade` now exposes `Correlations` property. This correlates LionWeb language elements to their corresponding C# syntax nodes.
* Added the following check for a new node received via a delta event: If a delta event adds a new node, the node itself and its sub nodes have to be new (not present in the model) according to delta specification. If this is not the case, we warn the user by throwing an invalid notification exception. For the replacement logic, we allow replacing if a new node is a both existing and to be replaced node, we allow this because after replacement model is valid.  
* Moved `WebSocketServer` and `WebSocketClient` to separate project in core repo for reuse.
* Added generic add/insert/remove node api for multiple `link` (references and containments) features.
* Added `UnresolvedReferencesManager` to heal unresolved references once the target becomes available.
* Added generator configuration option `UnresolvedReferenceHandling`:
  * `Throw` (default) :: Throw `UnresolvedReferenceException` on access to unresolved references.
  * `ReturnAsNull`:: Return unresolved references as `null`.
* Added `DebuggerDisplay` with "NodeType[NodeId]" to most nodes.
* Add raw node api
  Not in separate interfaces as we expect every `IForest` / `IReadableNode` / `IWritableNode` to also implement raw api.
  Raw api is internal, but _can_ be used externally through opt-in (using `XxxRawExtensions`)
  The multiple mutators (`AddAnnotationsRaw()`, `InsertContainmentsRaw()`, `RemoveReferencesRaw()`, etc.) take only element instead of a list as most use cases work with single elements.
* Added test to assure changed base classes are compatible with previously generated language
### Fixed
* List Primitive datatypes as entities of generated languages. 
* Bug fix: Introduce check to validate that the deleted node's ID matches the actual node's ID during child deletion notification.
* Bug fix: Notification emitter now checks whether a moved node is part of partition of not. If the moved node is a floating node – i.e. not part of a partition – and it replaces another node, then `ChildReplacedNotification` is emitted. If there is no replacement, then `ChildAddedNotification` is emitted.
* Bugfix: `DeltaDeserializerHandler` is made public. This handler enables deserializer to accept node id that appears both in received delta(s) and local nodes. In the context of delta protocol, this enables replacing a node in a model with a new node with the same id, which results in a valid model.
* `a.InsertBefore(b)` / `a.InsertAfter(b)` work correctly if both `a` and `b` are siblings.
### Changed
* Generator now _requires_ `INames.PrimitiveTypeMappings` for each custom PrimitiveType.
* Make formatting optional during persisting generated classes.
* Escape feature names that have the same name as an implementing type during generation.
* Don't generate current namespace as fully qualified name. 
* Add `global::` prefix to `using` statements to support generating languages that contain `LionWeb` in their namespace.
* Generator escapes user language names conflicting with framework names.
* Use `IReferenceTarget` both as return and parameter type of `IDeserializerHandler.UnresolvableReferenceTarget()`.
* Factored out mutation code from generated classes into base class methods
  Simplifies changes and reduces the amount of generated code
* Updated `TestLanguage` to changes from _lionweb-integration-testing_
  mainly added `TestPartition`
* Move generated languages to separate project
  Separate project is required because `LionWeb.Core.Test` has access to `LionWeb.Core` internals, and thus sees raw api methods as `protected internal`.
  All regular generated languages see these methods as `protected`.
* Converted lots of tests to use `TestLanguage` instead of `Shapes`
  The tests are easier to read that way
### Removed
* Deleted notifications and delta messages for moving references and adding/changing/deleting reference parts:
  * `EntryMovedFromOtherReferenceNotification`
  * `EntryMovedFromOtherReferenceInSameParentNotification`
  * `EntryMovedInSameReferenceNotification`
  * `EntryMovedAndReplacedFromOtherReferenceNotification`
  * `EntryMovedAndReplacedFromOtherReferenceInSameParentNotification`
  * `EntryMovedAndReplacedInSameReferenceNotification`
  * `ReferenceResolveInfoAddedNotification`
  * `ReferenceResolveInfoDeletedNotification`
  * `ReferenceResolveInfoChangedNotification`
  * `ReferenceTargetAddedNotification`
  * `ReferenceTargetDeletedNotification`
  * `ReferenceTargetChangedNotification`
  * `MoveEntryFromOtherReference`
  * `MoveEntryFromOtherReferenceInSameParent`
  * `MoveEntryInSameReference`
  * `MoveAndReplaceEntryFromOtherReference`
  * `MoveAndReplaceEntryFromOtherReferenceInSameParent`
  * `MoveAndReplaceEntryInSameReference`
  * `AddReferenceResolveInfo`
  * `DeleteReferenceResolveInfo`
  * `ChangeReferenceResolveInfo`
  * `AddReferenceTarget`
  * `DeleteReferenceTarget`
  * `ChangeReferenceTarget`
  * `EntryMovedFromOtherReference`
  * `EntryMovedFromOtherReferenceInSameParent`
  * `EntryMovedInSameReference`
  * `EntryMovedAndReplacedFromOtherReference`
  * `EntryMovedAndReplacedFromOtherReferenceInSameParent`
  * `EntryMovedAndReplacedInSameReference`
  * `ReferenceResolveInfoAdded`
  * `ReferenceResolveInfoDeleted`
  * `ReferenceResolveInfoChanged`
  * `ReferenceTargetAdded`
  * `ReferenceTargetDeleted`
  * `ReferenceTargetChanged`
### Deprecated
* `M2Extensions.AsNodes(object?)` should always get another parameter: `M2Extensions.AsNodes(object?, Feature)`.
* Remove / obsolete `INotificationId` parameter from regular API
  Passing notificationIds never worked completely (e.g. if `AddAnnotations()` created multiple notifications, but only one id had been passed).
  For such functionality, use raw api and deal with notifications from outside.

### Security

## [0.3.0] - 2025-10-13

### Added
* Implemented delta protocol queries for both `LionWebClient` and `LionWebRepository`:
  * `SubscribeToChangingPartitions`
  * `SubscribeToPartitionContents`
  * `UnsubscribeFromPartitionContents`
  * `SignOff`
  * `Reconnect`
  * `ListPartitions`
* Added command line interface (CLI) for the LionWeb C# generator, published as `LionWebGenerator` dotnet tool.
* Added `JsonUtils.ReadNodesFromStream()` to load nodes from strings synchronously.
* Added benchmarking project.
* Introduced `INotifiableNode`. Represents nodes that support notifications.
* Introduced `INotification` to make a clear distinction between delta protocol-specific events and LionWeb internal event system.
* Introduced `INotificationId`. Represents globally unique id of a notification.
* Added `LionWebVersions` _2025.1_ and _2025.1-compatible_. No content differences to _2024.1_ so far.
* Added `EnumerationLiteralIdentityComparer` and `KeyedIdentityComparer`.
* Added `bool IReadableNode.TryGet(Feature, out object? value)`.
* `JsonUtils.ReadNodesFromStreamAsync()` provides access to the `serializationFormatVersion`.
* Introduced `SerializerBuilder`.
* Introduced `LanguageDeserializerBuilder`.
* Introduced delegating implementations for `SerializerHandler`, `DeserializerHandler`, `LanguageDeserializerHandler`.
* Added async variant `JsonUtils.WriteNodesToStreamAsync()`.
* Introduced `ComparerBehaviorConfig.CompareCompatibleClassifier` to configure whether 
  instances of C# `Annotation` and `Concept` should be considered different.
* Added `M2Extensions.FindByKey()` to search for arbitrary keyed elements in a language.
* Via `ReflectiveBaseNodeFactory.CreateEnumLiteral()` dynamically created C# enums 
  now have proper `LionCoreMetaPointer` attributes.
* Support for model migrations:
  * `IModelMigrator.Migrate()` takes a serialized model, runs all registered `IMigration`s, and serializes the result.
    It works completely with `LenientNode`s and `DynamicLanguage`s (handled by `ModelMigrator`). 
  * Implementations of `IMigration` provide the actual migrations.
  * `MigrationBase` provides a lot of infrastructure to migrate to a new version of a language.
  * `MigrationExtensions` provides static infrastructure methods.
  * `ILanguageRegistry`, available to all `IMigration`s, provides access to languages present during migration.
  * `DynamicLanguageCloner` creates a `DynamicLanguage` clone of any language.
  * We provide two built-in migrations:
    * `LionWebVersionMigration` migrates to a newer version of LionWeb standard.
    * `KeysMigration` migrates changed `IKeyed.Key`s.
  * Have a look at [plugin loading](https://learn.microsoft.com/en-us/dotnet/core/tutorials/creating-app-with-plugin-support)
    to load several versions of the same language in parallel.
* Added `GeneratorConfig` to adjust the supertype of generated interfaces (`INode` vs. `IReadableNode`).
* Added `FeatureClassifierIdentityComparer` distinct from `FeatureIdentityComparer`: The former takes a feature's classifier
  into account, the latter only the hosting language.
* Added `DynamicStructuredDataTypeInstance.TryGet()`
* Added external languages to `DynamicLanguageCloner`.
* Added convenience method `DynamicLanguageClonerExtensions.Clone(Language)`.
### Fixed
* Bug fix: local replicator now unregisters replaced node from shared node map when ChildMovedAndReplacedFromOtherContainmentInSameParent notification is received.
* Bug fix: `M1Extensions.ReplaceWith` method now handles node move and replacement operation in the same containment correctly.
* Bug fix: prevents emitting `ReferenceChangedNotification` when old and new targets of a reference are the same nodes.
* Bug fix: generator now generates correct type for features of builtin Node type
* `LenientNode` now works properly if keys of features change.
* Deserializer can now create instances of languages not registered beforehand.
* Use `[NotNullWhen]` instead of `[MaybeNullWhen]` attributes for _TryGet_-like out parameters.
* Made `M1Extensions.ReplaceWith()` work for annotation instances.
* Enabled replacing `DynamicLanguage.entities`.
* Aligned behavior of `DynamicStructuredDataTypeInstance.CollectAllSetFields()` and `Get()` with other implementations.
* Ensure stable results of `DynamicStructuredDataTypeInstance.Equals()` and `GetHashCode()`.
* `Cloner` can now deal with read-only external reference targets.
* Generator would create uncompilable code if a concept inherits `INamed` via an interface.
* If a node refers to one of its own children, the Serializer would write the reference as containment.
* During deserialization, `ModelMigrator` would add a feature to the wrong language if the node's concept is from a 
  different language as the feature.
* `Comparer` didn't recognize internal references to nodes that are children in single containments.
* `Hasher` would not recognize internal references if it encounters the reference before the target node.
* Deserializing languages with annotations that contain references works now.
* Fixed generating &lt;seealso&gt; tags pointing to case-mangled names.
### Changed
* `LionWebRepository` now adheres to delta spec regarding client's sign-on state. This means any interaction first needs a sign-on. 
* Pipe members following forests get all notifications of all partitions inside the forest.
* Made `DynamicStructuredDataTypeInstance.GetHashCode()` more stable.
* `DynamicLanguageCloner` doesn't change a language's factory anymore.
* `ILanguageRegistry` works on both registered and current round's languages.
* Separated `KeysMigration.languageVersionMapping` into new class `LanguageVersionMigration`.
* Improved naming within `MigrationBase`.
* Simplified `MigrationBase` constructor.
* Clear separation of `MigrationBase` lookup for _origin_ and _destination_.
### Removed
### Deprecated
### Security

## [0.2.4] - 2025-03-13

### Added
* Introduced optionally compressed ids during deserialization.
* Added option to skip serialization of unset features.
* Added Hasher to calculate the hash of a subtree.
* Generate `bool TryGetMyFeature(out MyFeatureType? myFeature)` methods for each feature.
* Added `KeyedDescription` annotation to `ISpecificLanguage` with features `Property documentation: string` and `Reference seeAlso: INode[]`. Generate them to Xdoc.
### Fixed
* Generator flaw when inheriting an interface both directly and through an intermediate classifier
### Changed
* Added explicit LionWebVersions parameter to DynamicIKeyed.
* Separated `Io.Lionweb.Mps.Specific.ISpecificLanguage` into its own project.
### Removed
### Deprecated
### Security

## [0.2.3] - 2025-01-13

### Added
* Introduced `LionWeb.Core.LionWebVersions` to support multiple versions of LionWeb specification in a controlled manner.
  Differences are implemented in specializations of `LionWeb.Core.IVersionSpecifics`:
  * `LionWeb.Core.M1.IDeserializerVersionSpecifics` for Deserializer
  * `LionWeb.Core.IDynamicNodeVersionSpecifics` for DynamicNode
  * `LionWeb.CSharp.Generator.IGeneratorVersionSpecifics` for Generator
* Introduced `LionWeb.Core.M1.IDeserializerHandler` to customize a deserializer's behaviour in non-regular situations.
* Introduced `LionWeb.Core.M1.ISerializerHandler` to customize a serializer's behaviour in non-regular situations.
* Introduced `DeserializerBuilder` to create M1 deserializers.
* Deserializer can resolve references by name / _resolveInfo_ (see `ReferenceResolveInfoHandling`).
* Deserializer supports selecting alternate language versions (see `DeserializerHandlerSelectOtherLanguageVersion`).
* Introduced `Language.LionWebVersion` and `Language.SetFactory()`.
* Introduced `LenientNode` to support migration scenarios.
* Introduced interfaces `IPartitionInstance`, `IAnnotationInstance`, and `IConceptInstance` for applicable nodes.
### Fixed
### Changed
* `LionWeb.Core.Serialization.JsonUtils`:
  * Don't pretty-print serialized JSON anymore.
  * Renamed `ReadNodesFromStreamAsync()` to adhere to C# conventions (added `Async` suffix). 
* Both serializer and deserializer are streaming-enabled, i.e. they can process streams with minimal memory overhead. This changed their API considerably.
* Merged Serializer and LanguageSerializer.
* Generic variants of `Descendants()`, `Children()`, and `Ancestors()` are now public in `M1Extensions`.
* `M2Extensions` methods use immutable collections instead of frozen ones (saves lots of memory).
* `ReflectiveBaseNodeFactory` does not emit warning anymore when creating a node.
* Generator orders all members by name, leading to more stable generation results.
* Generated Factory interfaces, language classes, and classifier types are now `partial`.
* Generated classifier types now _first_ contain all feature members, _then_ `INode` implementations.
### Removed
### Deprecated
* `LionWeb.Core.M2.BuiltInsLanguage`: Use `LionWeb.Core.M2.IBuiltInsLanguage` instead.
* `LionWeb.Core.M3.M3Language`: Use `LionWeb.Core.M3.ILionCoreLanguage` instead.
* `LionWeb.Core.ReleaseVersion`: Use `LionWeb.Core.LionWebVersions` instead.

### Security


## [0.2.2] - 2024-10-21

### Added

- Add following M1 extensions axes methods: `Ancestor`, `PrecedingSiblings`, `FollowingSiblings`.
- Generator adds descriptions to generated classes from model annotations.
- Language (de-)Serialization can handle annotations on languages.
- Generate interface for each factory; factory implementation methods are `virtual` now.
- Add utilities class `ReferenceUtils` (in namespace `LionWeb.Core.Utilities`) to deal with references:
	- `ReferenceValues(<nodes>)` finds all references within all the given `<nodes>`.
	- `FindIncomingReferences(<targetNode(s)>, <nodes>)` finds all references _to_ (all) the `<targetNode(s)>` within the given `<nodes>`.
    - `ReferencesToOutOfScopeNodes(<nodes>)` finds all references to nodes that are not withing the given `<nodes>`.
- Generate `[Obsolete]` attributes on all classes / members with the corresponding annotation `io-lionweb-mps-specific.Deprecated` in LionWeb.
- Generate all types as `partial` to ease customization.

### Fixed

- Fix bug ([issue #7](https://github.com/LionWeb-io/lionweb-csharp/issues/7)) in `Textualizer`: don't crash on unset `name` properties of `INamed`s.

### Changed

- Released as open source under the Apache-2.0 license.
- Set up CI using GitHub Actions.

(Both are infrastructural —i.e.: non-code— changes.)


## [0.2.1] - 2024-05-28

### Fixed

- Fix a small bug w.r.t. `DynamicNode.GetInternal(...)`.
- Update documentation.


## [0.2.0] - 2024-05-27

### Changed

The complete API and structure of the LionWeb C# core NuGet package, as well as the generator and the code it generates, was overhauled.
The generator now resides in its own package.
See [the documents in this directory](./docs) for more information.


## [0.1.10] - 2024-03-19

### Changed

- `Cloner` checks type expectations on features, and throws an exception if they don't hold.


## [0.1.9] - 2024-02-26

## Added

- Deep and detailed node comparer.
- `Annotates` field in the LionCore/M3 `Annotation` type (fixes bug #75989).

### Fixed

- (De-)serialization of `Annotates.Annotation` in language (de-)serializer.

### Changed

- Template-watching mode of code generator works again.
  (Also made various other improvements, such as fixing warnings.)

### Removed

- The `LionWeb-CSharp-Issues` package entirely, since it wasn't used/needed anymore.


## [0.1.8] - 2024-02-06

### Fixed

- Optional properties of type String are serialized correctly.

### Changed

- Required/mandatory (i.e.: non-optional) features generate to C# properties that are non-nullable.


## [0.1.7] - 2024-01-31

### Added

- An out parameter-version of the no-arg factory methods are now also generated.
- Added cloner functionality in the form of the `Cloner` class in the `LionWeb.Utils` namespace.
- Computed properties `AllChildren`, `GetThisAndAllChildren`, `AllDescendants`, `GetThisAndAllDescendants` (=an alias for `AllNodes`) on `Node`, to help with tree navigation.

### Changed

- Use the `INode` type instead of the `Node` type for all generic functionality – except for `SerializationChunk Serializer.Serialize(IEnumerable<Node> nodes)`.
	**Note**: this change _might_ break existing code, and _requires_ to regenerate C# types. 
- Generate nullable properties (and getters/setters) for optional features.


## [0.1.6] - 2024-01-19

### Added

- Added link to sources to published NuGet packages.

### Fixed

- Deserialization now also tries to resolve (references to) annotations in the current model, not just in the dependent models.

### Changed

- Annotations now also show up in the textualization of nodes.

### Removed
### Deprecated
### Security


## [0.1.5] - 2024-01-18

### Added

- With respect to the generated (/generation of) the “nice” factory methods:
	- A `.Create<feature>` method is always generated, even for concepts without features – in which case it's just an alias for the `.New<feature>` method.
	- An overload of the `.Create<feature>` is also generated.
		This overload has an extra `out` argument as _first_ argument.
		With that, you can write statements code like `var y = factory.CreateX(name: "foo", y: factory.CreateY(out var y "bar") );` and be able to use both the `x` and `y` values afterwards.
	- Parameters for the optional, single-valued features are also added to `.Create<feature>` methods – at the end of the method, and with a suitable default value.
		**Breaking change**: the order of parameters might have been changed!
- An extension method `Node.AsString()` that outputs an obvious textual representation of the given `Node`.
	It's useful – e.g. for debugging purposes – to call this from a `.ToString()` method.

### Fixed

- The C# properties that are generated from enumeration-typed properties now have the type of the C# `enum` generated from that enumeration.

### Changed

- With respect to the generated (generation of) the “nice” factory methods:
	- Drop the “To”-part in the names of the .AddTo<Feature>(..) methods.
	- The fluent setters are now used to implement the `.Create<feature>(..)` methods with an expression body.


## [0.1.4] - 2024-01-17

### Added

- Added generation of fluent setters `.Set<Feature>(..)` where the return type is narrowed to the actual type of `this`.
	This means that it's not necessary to downcast to while building trees.
	- Generation templates have been reorganized slightly which causes trivial/irrelevant differences in generated code.
- Added generation of “nice” factory methods that take values for all mandatory, single-valued (so: cardinality=1) features.

### Fixed

- Made the deserializer tolerant towards missing annotations: it now prints a message on the console, and simply ignores the missing annotation.


## [0.1.3] - 2024-01-16

### Added

- Deserialization now takes dependent nodes that can be referenced (as reference targets by ID) from/in the serialization chunk.
- Added generation of fluent `.Set<X>(...)` methods for properties.

### Fixed

- Made LionCore/M3 serialization compliant with specification w.r.t. `annotations` field.

### Changed

- **Breaking change** in the code generated by the generator: generated `.PutInto<X>(...)` methods have been renamed to `.Set<X>(...)` for single-valued features, and to `.AddTo<X>(...)` for multi-valued features (=links).


## [0.1.2] - 2024-01-16

### Added

- This changelog, back-populated to versions tagged as 0.1.1.

### Fixed

- Made the deserializer tolerant towards missing targets of links (=containments and references): it now prints a message on the console, and simply skips the missing link target.


## [0.1.1] - 2024-01-12

### Fixed

- Eagerness to fail in deserializer over missing parent.

### Changed

- Repository structure, and NuGet-related configuration.

