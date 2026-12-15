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

namespace LionWeb.Core.M1;

using Derived;
using Notification;
using Notification.Partition;
using Notification.Pipe;
using System.Diagnostics;

/// <summary>
/// Collects unresolved references, and updates them once a fitting node has been <see cref="Receive">received</see>.
///
/// <para/>
/// Usage:
/// <list type="number">
/// <item><description>
/// Call <see cref="RegisterUnresolvedDerivations"/> in <see cref="IDeserializerHandler.UnresolvableReferenceTarget"/>
/// </description></item>
/// <item><description>
/// <see cref="INotificationSender.ConnectTo">Connect</see>
/// a <see cref="IForest"/> or <see cref="IPartitionInstance"/>
/// to <c>this</c>.
/// </description></item>
/// </list> 
/// </summary>
/// <param name="registerAddedUnresolvedDerivations">
/// Whether unresolved references inside added nodes should be registered; defaults to <c>false</c>.
/// Enabling this is useful if we want to explicitly create unresolved references in this instance
/// (via <c>node.Set(myReference, new ReferenceTarget("resolveInfo", "targetId", null))</c>).
/// </param>
public class UnresolvedDerivationsManager(bool registerAddedUnresolvedDerivations = false) : INotificationReceiver
{
    private readonly HashSet<IDerivedRelation> _unresolvedDerivations = [];

    /// Updates unresolved reference to nodes newly added in <paramref name="notification"/>.
    public void Receive(INotificationSender correspondingSender, INotification notification)
    {
        if (notification is INewNodeNotification newNodeNotification)
        {
            var allDescendants = M1Extensions.Descendants(newNodeNotification.NewNode, true, true).ToDictionary(n => n.GetId());

            if (registerAddedUnresolvedDerivations)
                ProcessDerivationRelations(allDescendants.Values, RegisterUnresolvedDerivations);

            _unresolvedDerivations.RemoveWhere(e => ResolveMatchingReferences(allDescendants, e) is not null);
        }

        if (notification is IDeletedNodeNotification deletedNodeNotification)
        {
            ProcessDerivationRelations(deletedNodeNotification.DeletedNodes, UnregisterUnresolvedDerivation);
        }

        switch (notification)
        {
            case DerivationDeletedNotification derivationDeletedNotification:
                var deletedRelation = derivationDeletedNotification.DerivedNode.GetDerivationRelations().FirstOrDefault(r => r.Base is null && r.Derivation.Equals(derivationDeletedNotification.Derivation));
                if (deletedRelation != null)
                    UnregisterUnresolvedDerivation(deletedRelation);
                return;
        }
    }

    private static void ProcessDerivationRelations(IEnumerable<IReadableNode> nodes, Func<IDerivedRelation, IDerivedRelation> action)
    {
        foreach (var node in nodes.OfType<IWritableNode>())
        {
            foreach (IDerivedRelation relation in node.GetDerivationRelations())
            {
                action(relation);
            }
        }
    }

    private IDerivedRelation? ResolveMatchingReferences(Dictionary<NodeId, IReadableNode> allDescendants,
        IDerivedRelation relation)
    {
        if (relation.Base is not null || relation.BaseId is null || !allDescendants.TryGetValue(relation.BaseId, out var baseNode))
            return null;

        LogResolve(relation);
        relation.Base = baseNode;

        return relation;
    }

    /// Registers unresolved <paramref name="target"/> in <paramref name="reference"/> of <paramref name="parent"/>,
    /// to be resolved later.
    public IDerivedRelation? RegisterUnresolvedDerivations(IDerivedRelation relation)
    {
        LogRegister(relation);
        _unresolvedDerivations.Add(relation);

        return relation;
    }

    /// Unregisters unresolved <paramref name="target"/> in <paramref name="reference"/> of <paramref name="parent"/>.
    public IDerivedRelation? UnregisterUnresolvedDerivation(IDerivedRelation relation)
    {
        LogUnregister(relation);
        _unresolvedDerivations.Remove(relation);
        
        return relation;
    }

    protected virtual void LogRegister(IDerivedRelation relation) =>
        Log($"Registering {relation}");

    protected virtual void LogUnregister(IDerivedRelation relation) =>
        Log($"Unregistering {relation}");

    protected virtual void LogResolve(IDerivedRelation relation) =>
        Log($"Resolving {relation}");

    protected virtual void Log(string message) =>
        Debug.WriteLine(message);
}