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

namespace LionWeb.Core.Test.NodeApi.Dynamic.Reference.Unresolved.Throw;

[TestClass]
public class MultipleRequiredTests : DynamicTestLanguageTestsBase
{
    #region Set

    [TestMethod]
    public void Set_Reflective()
    {
        var parent = newLinkTestConcept("parent");
        var target = newLinkTestConcept("target");
        parent.Set(LinkTestConcept_reference_1_n, new List<IReadableNode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Set_Reflective_Target()
    {
        var parent = newLinkTestConcept("parent");
        var target = newLinkTestConcept("target");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", target) });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Add()
    {
        var parent = newLinkTestConcept("parent");
        var target = newLinkTestConcept("target");
        parent.Add(LinkTestConcept_reference_1_n, new List<DynamicNode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Add_Unresolved()
    {
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", null) });
        var target = newLinkTestConcept("target");
        parent.Add(LinkTestConcept_reference_1_n, new List<DynamicNode> { target });
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Insert()
    {
        var target = newLinkTestConcept("target");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        var insert = newLinkTestConcept("insert");
        parent.Insert(LinkTestConcept_reference_1_n, 0, [insert]);
        Assert.AreSame(insert, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).Last());
    }

    [TestMethod]
    public void Insert_Unresolved()
    {
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", null) });
        var insert = newLinkTestConcept("insert");
        parent.Insert(LinkTestConcept_reference_1_n, 0, [insert]);
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Reset_Reflective()
    {
        var target = newLinkTestConcept("target");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());

        var reset = newLinkTestConcept("reset");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", reset) });
        Assert.AreSame(reset, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Reset_Reflective_Unresolved()
    {
        var target = newLinkTestConcept("target");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());

        var reset = newLinkTestConcept("reset");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", null) });
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    #endregion

    #region Remove

    [TestMethod]
    public void Remove()
    {
        var target = newLinkTestConcept("target");
        var second = newLinkTestConcept("second");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target, second });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        parent.Remove(LinkTestConcept_reference_1_n, [target]);
        Assert.AreSame(second, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Remove_Last()
    {
        var target = newLinkTestConcept("target");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Remove(LinkTestConcept_reference_1_n, [target]));
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Remove_Mixed()
    {
        var parent = newLinkTestConcept("parent");
        var target = newLinkTestConcept("target");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new(null, "target", target), new(null, "unresolved", null) });
        parent.Remove(LinkTestConcept_reference_1_n, [target]);
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Remove_Reflective()
    {
        var target = newLinkTestConcept("target");
        var second = newLinkTestConcept("second");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target, second });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        parent.Set(LinkTestConcept_reference_1_n, new List<IReadableNode> { second });
        Assert.AreSame(second, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Remove_Reflective_Last()
    {
        var target = newLinkTestConcept("target");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(LinkTestConcept_reference_1_n, new List<IReadableNode> { }));
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Remove_Reflective_Target()
    {
        var target = newLinkTestConcept("target");
        var second = newLinkTestConcept("second");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target, second });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        parent.Set(LinkTestConcept_reference_1_n, new List<ReferenceTarget> { new (null, "second", second)});
        Assert.AreSame(second, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    [TestMethod]
    public void Remove_Last_Reflective_Target()
    {
        var target = newLinkTestConcept("target");
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n, new List<INode> { target });
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
        Assert.ThrowsExactly<InvalidValueException>(() => parent.Set(LinkTestConcept_reference_1_n, new List<ReferenceTarget> { }));
        Assert.AreSame(target, ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!).First());
    }

    #endregion

    #region Get

    [TestMethod]
    public void Get_Unassigned()
    {
        var parent = newLinkTestConcept("parent");
        Assert.ThrowsExactly<UnsetFeatureException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Get_OneUnresolved()
    {
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", null) });
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Get_OneResolved()
    {
        var parent = newLinkTestConcept("parent");
        var resolved = newLinkTestConcept("resolved");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { ReferenceTarget.FromNode(resolved) });
        AssertEqual([resolved], ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!));
    }

    [TestMethod]
    public void Get_AllUnresolved()
    {
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget>
            {
                new ReferenceTarget(null, "targetA", null), new ReferenceTarget(null, "targetB", null),
            });
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Get_PartialUnresolved()
    {
        var parent = newLinkTestConcept("parent");
        var resolved = newLinkTestConcept("resolved");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget>
            {
                new ReferenceTarget(null, "target", null), ReferenceTarget.FromNode(resolved),
            });
        Assert.ThrowsExactly<UnresolvedReferenceException>(() => parent.Get(LinkTestConcept_reference_1_n));
    }

    [TestMethod]
    public void Get_AllResolved()
    {
        var parent = newLinkTestConcept("parent");
        var resolvedA = newLinkTestConcept("resolvedA");
        var resolvedB = newLinkTestConcept("resolvedB");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { ReferenceTarget.FromNode(resolvedA), ReferenceTarget.FromNode(resolvedB) });
        AssertEqual([resolvedA, resolvedB], ((IEnumerable<IReadableNode>)parent.Get(LinkTestConcept_reference_1_n)!));
    }

    #endregion

    #region TryGet

    [TestMethod]
    public void TryGet_Unassigned()
    {
        var parent = newLinkTestConcept("parent");
        Assert.IsFalse(parent.TryGet(LinkTestConcept_reference_1_n, out _));
    }

    [TestMethod]
    public void TryGet_OneUnresolved()
    {
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { new ReferenceTarget(null, "target", null) });
        Assert.IsFalse(parent.TryGet(LinkTestConcept_reference_1_n, out _));
    }

    [TestMethod]
    public void TryGet_OneResolved()
    {
        var parent = newLinkTestConcept("parent");
        var resolved = newLinkTestConcept("resolved");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { ReferenceTarget.FromNode(resolved) });
        Assert.IsTrue(parent.TryGet(LinkTestConcept_reference_1_n, out var result));
        AssertEqual([resolved], (IEnumerable<object?>)result!);
    }

    [TestMethod]
    public void TryGet_AllUnresolved()
    {
        var parent = newLinkTestConcept("parent");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget>
            {
                new ReferenceTarget(null, "targetA", null), new ReferenceTarget(null, "targetB", null),
            });
        Assert.IsFalse(parent.TryGet(LinkTestConcept_reference_1_n, out _));
    }

    [TestMethod]
    public void TryGet_PartialUnresolved()
    {
        var parent = newLinkTestConcept("parent");
        var resolved = newLinkTestConcept("resolved");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget>
            {
                new ReferenceTarget(null, "target", null), ReferenceTarget.FromNode(resolved),
            });
        Assert.IsFalse(parent.TryGet(LinkTestConcept_reference_1_n, out _));
    }

    [TestMethod]
    public void TryGet_AllResolved()
    {
        var parent = newLinkTestConcept("parent");
        var resolvedA = newLinkTestConcept("resolvedA");
        var resolvedB = newLinkTestConcept("resolvedB");
        parent.Set(LinkTestConcept_reference_1_n,
            new List<ReferenceTarget> { ReferenceTarget.FromNode(resolvedA), ReferenceTarget.FromNode(resolvedB) });
        Assert.IsTrue(parent.TryGet(LinkTestConcept_reference_1_n, out var result));
        AssertEqual([resolvedA, resolvedB], (IEnumerable<object?>)result!);
    }

    #endregion

    private void AssertEqual(IList<object?> expected, IEnumerable<object?> actual) =>
        Assert.IsTrue(expected.SequenceEqual(actual));
}