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

namespace LionWeb.Core.Test.NodeApi.Generated.Derived;

using Languages.Generated.V2024_1.TestLanguage;
using M1.Derived;

[TestClass]
public class DerivedTests
{
    [TestMethod]
    public void Base_Empty()
    {
        var baseNode = new LinkTestConcept("baseNode");
        Assert.IsEmpty(baseNode.GetBaseNodes());
    }

    #region Derived

    #region Empty

    [TestMethod]
    public void Derived_Empty()
    {
        var baseNode = new LinkTestConcept("baseNode");
        Assert.IsEmpty(baseNode.GetDerivedNodes());
    }
    
    [TestMethod]
    public void Derived_Empty_Untyped()
    {
        var baseNode = new LinkTestConcept("baseNode");
        Assert.IsEmpty(baseNode.GetDerivedNodes(new UntypedDerivation("typesystem", "cs")));
    }
    
    [TestMethod]
    public void Derived_Empty_Typed()
    {
        var baseNode = new LinkTestConcept("baseNode");
        Assert.IsEmpty(baseNode.GetDerivedNodes(new TypesystemCs()));
        Assert.IsInstanceOfType<IEnumerable<TestAnnotation>>(baseNode.GetDerivedNodes(new TypesystemCs()));
    }
    
    #endregion

    #region Single

    [TestMethod]
    public void Derived_Single()
    {
        var baseNode = new LinkTestConcept("baseNode");
        var derived = new  LinkTestConcept("derived");
        baseNode.AddDerived(derived, new GenericDerivation("typesystem", "cs"));
        Assert.ContainsSingle(n => n == derived, baseNode.GetDerivedNodes());
    }
    
    [TestMethod]
    public void Derived_Single_Untyped_Equal()
    {
        var baseNode = new LinkTestConcept("baseNode");
        var derived = new  LinkTestConcept("derived");
        baseNode.AddDerived(derived, new UntypedDerivation("typesystem", "cs"));
        Assert.ContainsSingle(n => n == derived, baseNode.GetDerivedNodes(new UntypedDerivation("typesystem", "cs")));
    }
    
    [TestMethod]
    public void Derived_Single_Untyped_Same()
    {
        var baseNode = new LinkTestConcept("baseNode");
        var derived = new  LinkTestConcept("derived");
        var derivation = new UntypedDerivation("typesystem", "cs");
        baseNode.AddDerived(derived, derivation);
        Assert.ContainsSingle(n => n == derived, baseNode.GetDerivedNodes(derivation));
    }
    
    [TestMethod]
    public void Derived_Single_Typed_Equal()
    {
        var baseNode = new LinkTestConcept("baseNode");
        var derived = new  TestAnnotation("derived");
        baseNode.AddDerived(derived, new TypesystemCs());
        Assert.ContainsSingle(n => n == derived, baseNode.GetDerivedNodes(new TypesystemCs()));
    }
    
    [TestMethod]
    public void Derived_Single_Typed_Same()
    {
        var baseNode = new LinkTestConcept("baseNode");
        var derived = new  TestAnnotation("derived");
        var derivation = new TypesystemCs();
        baseNode.AddDerived(derived, derivation);
        Assert.ContainsSingle(n => n == derived, baseNode.GetDerivedNodes(derivation));
    }
    
    [TestMethod]
    public void Derived_Single_Typed_Different()
    {
        var baseNode = new LinkTestConcept("baseNode");
        var derived = new  TestAnnotation("derived");
        var derivation = new TypesystemCs();
        baseNode.AddDerived(derived, derivation);
        Assert.IsEmpty(baseNode.GetDerivedNodes(new TypesystemJava()));
    }
    
    #endregion

    #endregion
}