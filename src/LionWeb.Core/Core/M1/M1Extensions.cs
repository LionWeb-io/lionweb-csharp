// Copyright 2024 TRUMPF Laser SE and other contributors
// 
// Licensed under the Apache License, Version 2.0 (the "License");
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
using Notification.Partition;
using System.Collections;

/// <summary>
/// Extension methods for LionCore M2 types. 
/// </summary>
public static class M1Extensions
{
    /// <summary>
    /// Inserts <paramref name="newPredecessor"/> before <paramref name="self"/>.
    /// </summary>
    /// <param name="self">Base node, must be a child in a multiple containment.</param>
    /// <param name="newPredecessor">Node that will be inserted in the same containment, and before <paramref name="self"/>.</param>
    /// <exception cref="TreeShapeException">If <paramref name="self"/> has no parent, or is not a child in a multiple containment.</exception>
    public static void InsertBefore(this INode self, INode newPredecessor)
    {
        INode? parent = self.GetParent();
        if (parent == null)
            throw new TreeShapeException(self, "Cannot insert before a node with no parent");

        var containment = parent.GetContainmentOf(self);
        IReadOnlyList<IReadableNode> siblings;
        if (containment is null)
            siblings = parent.GetAnnotations();
        else if (!parent.TryGetContainmentsRaw(containment, out siblings))
            throw new TreeShapeException(self, "Cannot insert before a node in a single containment");

        var index = siblings.IndexOf(self);
        if (index < 0)
            // should not happen
            throw new TreeShapeException(self, "Node not contained in its parent");

        var predecessorIndex = siblings.IndexOf(newPredecessor);
        if (predecessorIndex >= 0)
        {
            if (predecessorIndex == index - 1)
                return;

            if (predecessorIndex < index)
                index--;
        }

        parent.Insert(containment, index, [newPredecessor]);
    }

    /// <summary>
    /// Inserts <paramref name="newSuccessor"/> after <paramref name="self"/>.
    /// </summary>
    /// <param name="self">Base node, must be a child in a multiple containment.</param>
    /// <param name="newSuccessor">Node that will be inserted in the same containment, and after <paramref name="self"/>.</param>
    /// <exception cref="TreeShapeException">If <paramref name="self"/> has no parent, or is not a child in a multiple containment.</exception>
    public static void InsertAfter(this INode self, INode newSuccessor)
    {
        INode? parent = self.GetParent();
        if (parent == null)
            throw new TreeShapeException(self, "Cannot insert after a node with no parent");

        var containment = parent.GetContainmentOf(self);
        IReadOnlyList<IReadableNode> siblings;
        if (containment is null)
            siblings = parent.GetAnnotations();
        else if (!parent.TryGetContainmentsRaw(containment, out siblings))
            throw new TreeShapeException(self, "Cannot insert before a node in a single containment");

        var index = siblings.IndexOf(self);
        if (index < 0)
            // should not happen
            throw new TreeShapeException(self, "Node not contained in its parent");

        var successorIndex = siblings.IndexOf(newSuccessor);
        if (successorIndex >= 0)
        {
            if (successorIndex == index + 1)
                return;

            if (successorIndex < index)
                index--;
        }

        parent.Insert(containment, index + 1, [newSuccessor]);
    }

    /// <summary>
    /// Adds <paramref name="annotation"/> to <paramref name="self"/>'s <see cref="IWritableNode.AddAnnotations">annotations</see>
    /// and returns <paramref name="self"/>.
    /// </summary>
    public static T WithAnnotation<T>(this T self, IAnnotationInstance annotation) where T : IWritableNode
    {
        self.AddAnnotations([(IWritableNode)annotation]);
        return self;
    }

    /// <summary>
    /// Returns all the preceding siblings of the base node <param name="self"></param>
    /// Optionally includes <paramref name="self"/>.
    /// 
    /// Starting from index 0 to the index of base node, includes the index of <param name="self"></param>
    /// if <paramref name="includeSelf"/> is set to true.  
    /// </summary>
    /// <param name="self">Base node to find preceding siblings of.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <returns>List of preceding siblings of <param name="self"></param>.</returns>
    /// <exception cref="TreeShapeException">If <paramref name="self"/> has no parent, or is not a child in a multiple containment.</exception>
    public static IEnumerable<INode> PrecedingSiblings(this INode self, bool includeSelf = false)
    {
        List<INode> list = GetContainmentNodes(self);
        var takeCount = includeSelf ? list.IndexOf(self) + 1 : list.IndexOf(self);
        return list.Take(takeCount);
    }

    /// <summary>
    /// Returns all the following siblings of the base node <param name="self"></param>
    /// Optionally includes <paramref name="self"/>.
    ///
    /// Starting from the following index of <param name="self"></param>, includes the index of <paramref name="self"/>
    /// if <paramref name="includeSelf"/> is set to true.  
    /// </summary>
    ///
    /// <param name="self">Base node to find following siblings of.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <returns>List of following siblings of <param name="self"></param>.</returns>
    /// <exception cref="TreeShapeException">If <paramref name="self"/> has no parent, or is not a child in a multiple containment.</exception>
    public static IEnumerable<INode> FollowingSiblings(this INode self, bool includeSelf = false)
    {
        List<INode> list = GetContainmentNodes(self);
        var skipCount = includeSelf ? list.IndexOf(self) : list.IndexOf(self) + 1;
        return list.Skip(skipCount);
    }

    /// <inheritdoc cref="NodeReplacer{T}" />
    public static T ReplaceWith<T>(this INode self, T replacement) where T : INode =>
        new NotifyingNodeReplacer<T>(self, replacement).Replace();

    /// <summary>
    /// Reverses <paramref name="containmentToReverse"/> inside <paramref name="self"/> without ever detaching the contained children.
    /// </summary>
    /// <param name="self">Node that has feature <paramref name="containmentToReverse"/>.</param>
    /// <param name="containmentToReverse"><see cref="Link.Multiple"/> containment inside <paramref name="self"/>.</param>
    /// <exception cref="InvalidFeatureException">If <paramref name="containmentToReverse"/> is a single containment or doesn't exist inside <paramref name="self"/>.</exception>
    public static void ReverseInPlace(this INode self, Containment containmentToReverse)
    {
        if (!self.TryGetContainmentsRaw(containmentToReverse, out var children))
            throw new InvalidFeatureException(containmentToReverse);

        if (children.Count <= 1)
            return;

        var middleIndex = children.Count / 2;
        for (int i = 0, j = children.Count - 1; i < middleIndex; i++, j--)
        {
            var temp = children[i];
            var child = children[j];
            self.Insert(containmentToReverse, i, [child]);
            self.Insert(containmentToReverse, j, [temp]);
        }
    }

    /// <summary>
    /// Reverses <paramref name="referenceToReverse"/> inside <paramref name="self"/>.
    /// </summary>
    /// <param name="self">Node that has feature <paramref name="referenceToReverse"/>.</param>
    /// <param name="referenceToReverse"><see cref="Link.Multiple"/> reference inside <paramref name="self"/>.</param>
    /// <exception cref="InvalidFeatureException">If <paramref name="referenceToReverse"/> is a single reference or doesn't exist inside <paramref name="self"/>.</exception>
    public static void ReverseInPlace(this INode self, Reference referenceToReverse)
    {
        if (!self.TryGetReferencesRaw(referenceToReverse, out var targets))
            throw new InvalidFeatureException(referenceToReverse);

        if (targets.Count <= 1)
            return;

        var notificationProducer = self.GetPartition()?.GetNotificationProducer();
        var middleIndex = targets.Count / 2;
        for (int i = 0, j = targets.Count - 1; i < middleIndex; i++, j--)
        {
            var temp = (ReferenceTarget)targets[i];
            var target = (ReferenceTarget)targets[j];
            self.RemoveReferencesRaw(referenceToReverse, target);
            self.InsertReferencesRaw(referenceToReverse, i, target);
            if (notificationProducer is not null)
            {
                notificationProducer.ProduceNotification(new ReferenceDeletedNotification(self, referenceToReverse, j, target, notificationProducer.CreateNotificationId()));
                notificationProducer.ProduceNotification(new ReferenceAddedNotification(self, referenceToReverse, i, target, notificationProducer.CreateNotificationId()));
            }

            if (!self.TryGetReferencesRaw(referenceToReverse, out var currentTargets) || ReferenceEquals(currentTargets[j], temp))
                continue;

            self.RemoveReferencesRaw(referenceToReverse, temp);
            self.InsertReferencesRaw(referenceToReverse, j, temp);
            if (notificationProducer is not null)
            {
                notificationProducer.ProduceNotification(new ReferenceDeletedNotification(self, referenceToReverse, i + 1, temp, notificationProducer.CreateNotificationId()));
                notificationProducer.ProduceNotification(new ReferenceAddedNotification(self, referenceToReverse, j, temp, notificationProducer.CreateNotificationId()));
            }
        }
    }

    #region Descendants

    /// <summary>
    /// Enumerates all direct and indirect children of <paramref name="self"/>.
    /// Optionally includes <paramref name="self"/> and/or directly and indirectly contained annotations.
    /// </summary>
    /// <param name="self">Base node to find descendants of.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <param name="includeAnnotations">If true, the result includes directly and indirectly contained annotations.</param>
    /// <returns>All directly and indirectly contained nodes of <paramref name="self"/>.</returns>
    /// <exception cref="TreeShapeException">If containment hierarchy contains cycles.</exception>
    public static IEnumerable<INode> Descendants(this INode self, bool includeSelf = false,
        bool includeAnnotations = false) =>
        Descendants<INode>(self, includeSelf, includeAnnotations);

    /// <inheritdoc cref="Descendants"/>
    /// <typeparam name="T">Common supertype of all returned nodes.</typeparam>
    public static IEnumerable<T> Descendants<T>(T self, bool includeSelf = false, bool includeAnnotations = false)
        where T : class, IReadableNode =>
        new ResettingEnumerable<T>(self, includeSelf, includeAnnotations);

    internal static IEnumerable<T> Descendants<T>(T self, HashSet<T> visited, bool includeSelf = false,
        bool includeAnnotations = false) where T : class, IReadableNode
    {
        if (!visited.Add(self))
            throw new TreeShapeException(self,
                $"{self.GetId()} contains itself as descendant: [{string.Join(",", visited.Select(a => a.GetId()))}]");

        var result = Children(self, false, includeAnnotations)
            .SelectMany(child =>
                Descendants(child, visited, includeSelf: true, includeAnnotations: includeAnnotations));

        if (includeSelf)
            result = result.Prepend(self);

        return result;
    }

    /// <summary>
    /// Resets the <c>visited</c> HashSet on each enumeration. 
    /// Without that, double enumeration leads to false positive <see cref="TreeShapeException"/>s. 
    /// </summary>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.CircularContainmentTests.NonCircularMultipleEnumerationDescendants()">Test Case</seealso>
    /// <inheritdoc cref="M1Extensions.Descendants"/>
    private class ResettingEnumerable<T>(T self, bool includeSelf, bool includeAnnotations)
        : IEnumerable<T> where T : class, IReadableNode
    {
        IEnumerator IEnumerable.GetEnumerator() =>
            GetEnumerator();

        public IEnumerator<T> GetEnumerator() =>
            Descendants<T>(self, [], includeSelf, includeAnnotations).GetEnumerator();
    }

    /// <summary>
    /// Enumerates all direct and indirect children of <paramref name="self"/> matching <paramref name="filter"/>.
    /// Optionally includes <paramref name="self"/> and/or directly and indirectly contained annotations.
    /// </summary>
    /// <param name="self">Base node to find descendants of.</param>
    /// <param name="filter">Filter whether to include a node and all its descendants. <i>Not</i> applied to <paramref name="self"/>.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <param name="includeAnnotations">If true, the result includes directly and indirectly contained annotations.</param>
    /// <returns>All directly and indirectly contained nodes of <paramref name="self"/> that match <paramref name="filter"/>.</returns>
    /// <exception cref="TreeShapeException">If containment hierarchy contains cycles.</exception>
    public static IEnumerable<IReadableNode> Descendants(this IReadableNode self, Func<IReadableNode, bool> filter, bool includeSelf = false, bool includeAnnotations = false) =>
        new ResettingFilteringEnumerable(self, filter, includeSelf, includeAnnotations);

    internal static IEnumerable<IReadableNode> Descendants(IReadableNode self, HashSet<IReadableNode> visited, Func<IReadableNode, bool> filter, bool includeSelf, bool includeAnnotations)
    {
        if (!visited.Add(self))
            throw new TreeShapeException(self,
                $"{self.GetId()} contains itself as descendant: [{string.Join(",", visited.Select(a => a.GetId()))}]");

        var result = Children(self, false, includeAnnotations)
            .Where(filter)
            .SelectMany(child =>
                Descendants(child, visited, filter, includeSelf: true, includeAnnotations: includeAnnotations));

        if (includeSelf)
            result = result.Prepend(self);

        return result;
    }

    /// <summary>
    /// Resets the <c>visited</c> HashSet on each enumeration. 
    /// Without that, double enumeration leads to false positive <see cref="TreeShapeException"/>s. 
    /// </summary>
    /// <seealso cref="LionWeb.Core.Test.NodeApi.CircularContainmentTests.NonCircularMultipleEnumerationDescendants()">Test Case</seealso>
    /// <inheritdoc cref="M1Extensions.Descendants(IReadableNode,Func{IReadableNode,bool},bool,bool)"/>
    private class ResettingFilteringEnumerable(IReadableNode self, Func<IReadableNode, bool> filter, bool includeSelf, bool includeAnnotations)
        : IEnumerable<IReadableNode>
    {
        IEnumerator IEnumerable.GetEnumerator() =>
            GetEnumerator();

        public IEnumerator<IReadableNode> GetEnumerator() =>
            Descendants(self, [], filter, includeSelf, includeAnnotations).GetEnumerator();
    }

    #endregion

    #region Children

    /// <summary>
    /// Enumerates all direct children of <paramref name="self"/>.
    /// Optionally includes <paramref name="self"/> and/or directly contained annotations.
    /// </summary>
    /// <param name="self">Base node to find children of.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <param name="includeAnnotations">If true, the result includes directly contained annotations.</param>
    /// <returns>All directly contained nodes of <paramref name="self"/>.</returns>
    /// <exception cref="TreeShapeException">If containment hierarchy contains cycles.</exception>
    public static IEnumerable<INode> Children(this INode self, bool includeSelf = false,
        bool includeAnnotations = false) =>
        Children<INode>(self, includeSelf, includeAnnotations);

    /// <inheritdoc cref="Children"/>
    /// <typeparam name="T">Common supertype of all returned nodes.</typeparam>
    public static IEnumerable<T> Children<T>(T self, bool includeSelf = false, bool includeAnnotations = false)
        where T : class, IReadableNode
    {
        List<T> result = [];

        if (includeSelf)
            result.Add(self);

        foreach (Feature feature in self.CollectAllSetFeatures())
        {
            if (feature is not Containment containment)
                continue;

            switch (containment)
            {
                case Containment { Multiple: true } when self.TryGetContainmentsRaw(containment, out var children):
                    result.EnsureCapacity(result.Count + children.Count);
                    foreach (T ch in M2Extensions.AsNodes<T>(children, containment))
                    {
                        CheckTreeShape(ch);
                        result.Add(ch);
                    }

                    break;
                case Containment { Multiple: false } when self.TryGetContainmentRaw(containment, out var child):
                    T typedChild = child as T ?? throw new InvalidValueException(feature, child);
                    CheckTreeShape(typedChild);
                    result.Add(typedChild);
                    break;
                default:
                    if (self.TryGetRaw(containment, out var value))
                    {
                        if (value is T typedValue)
                        {
                            CheckTreeShape(typedValue);
                            result.Add(typedValue);
                        }
                    }

                    break;
            }
        }

        if (includeAnnotations)
            result.AddRange(M2Extensions.AsAnnotations<T>(self.GetAnnotations()));

        return result;

        void CheckTreeShape(T typedChild)
        {
            if (typedChild == self)
                throw new TreeShapeException(self, $"{self.GetId()} contains itself as child");
        }
    }

    #endregion

    #region Ancestors

    /// <summary>
    /// Enumerates all direct and indirect parents of <paramref name="self"/>.
    /// Optionally includes <paramref name="self"/>.
    /// </summary>
    /// <param name="self">Base node to find ancestors of.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <returns>All direct and indirect parents of <paramref name="self"/> in bottom-to-top order.</returns>
    /// <exception cref="TreeShapeException">If containment hierarchy contains cycles.</exception>
    public static IEnumerable<INode> Ancestors(this INode self, bool includeSelf = false) =>
        Ancestors<INode>(self, includeSelf);

    /// <inheritdoc cref="Ancestors"/>
    /// <typeparam name="T">Common supertype of all returned nodes.</typeparam>
    public static IEnumerable<T> Ancestors<T>(T self, bool includeSelf = false)
        where T : class, IReadableNode =>
        Ancestors<T>(self, [], includeSelf);

    internal static IEnumerable<T> Ancestors<T>(T self, HashSet<T> visited, bool includeSelf = false)
        where T : class, IReadableNode
    {
        if (!visited.Add(self))
            throw new TreeShapeException(self,
                $"{self.GetId()} contains itself as ancestor: [{string.Join(",", visited.Select(a => a.GetId()))}]");

        var result = Enumerable.Empty<T>();
        var parent = (T?)self.GetParent();
        if (parent != null)
            result = Ancestors(parent, visited, true);

        if (includeSelf)
            result = result.Prepend(self);

        return result;
    }

    #endregion

    /// <summary>
    /// Returns the first ancestor of <paramref name="self"/> that matches with type <typeparamref name="T"/>
    /// Optionally includes <paramref name="self"/>.
    /// </summary>
    /// <param name="self">Base node to find ancestor of.</param>
    /// <param name="includeSelf">If true, the result includes <paramref name="self"/>.</param>
    /// <typeparam name="T"></typeparam>
    /// <returns>The first ancestor of <paramref name="self"/> that matches with type <typeparamref name="T"/> or <c>null</c> </returns>
    /// <exception cref="TreeShapeException">If containment hierarchy contains cycles.</exception>
    public static T? Ancestor<T>(this INode self, bool includeSelf = false) where T : INode =>
        self.Ancestors(includeSelf)
            .OfType<T>()
            .FirstOrDefault();

    /// <summary>
    /// Returns the name of the node if it is set, <c>null</c> otherwise.
    /// </summary>
    /// <param name="self">Base node to get name of.</param>
    public static string? GetNodeName(this IReadableNode self)
    {
        try
        {
            var iNamedName = self.GetClassifier().GetLanguage().LionWebVersion.BuiltIns.INamed_name;
            if (self.CollectAllSetFeatures().Contains(iNamedName))
                return self.Get(iNamedName) as string ?? null;

            return null;
        } catch (UnsetFeatureException)
        {
            return null;
        }
    }

    /// <summary>
    /// Returns the nearest ancestor that's a <see cref="IPartitionInstance"/>, might be <paramref name="self"/>.
    /// It's NOT guaranteed that the returned node is also the root,
    /// i.e. the returned node MAY have a <see cref="IReadableNode.GetParent">parent</see>.
    /// </summary>
    /// <param name="self">Base node to get partition of.</param>
    /// <exception cref="TreeShapeException">If containment hierarchy contains cycles.</exception>
    public static IPartitionInstance? GetPartition(this IReadableNode self)
    {
        HashSet<IReadableNode> visited = [];
        var currentParent = self;
        while (currentParent is not null and not IPartitionInstance)
        {
            if (!visited.Add(currentParent))
            {
                throw new TreeShapeException(self,
                    $"{self.GetId()} ancestors form a containment cycle: [{string.Join(",", visited.Select(a => a.GetId()))}]");
            }

            currentParent = currentParent.GetParent();
        }

        return currentParent as IPartitionInstance;
    }

    private static List<INode> GetContainmentNodes(INode self)
    {
        INode? parent = self.GetParent();
        if (parent == null)
            throw new TreeShapeException(self, "Cannot get siblings of a node with no parent");

        Containment containment = parent.GetContainmentOf(self)!;
        if (!parent.TryGetContainmentsRaw(containment, out var nodes))
            throw new TreeShapeException(self, "Cannot insert before a node in a single containment");

        return nodes.Cast<INode>().ToList();
    }

    private static Index GetIndexOf<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate)
    {
        var index = 0;
        foreach (var item in enumerable)
        {
            if (predicate(item))
                return index;
            index++;
        }

        return -1;
    }
}