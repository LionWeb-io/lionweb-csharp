// Copyright 2026 TRUMPF Laser SE and other contributors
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
// SPDX-FileCopyrightText: 2026 TRUMPF Laser SE and other contributors
// SPDX-License-Identifier: Apache-2.0

namespace LionWeb.Core.Test.NodeApi.Generated.StructuredDataType;

using Languages.Generated.V2024_1.SDTLang;
using M2;
using M3;

[TestClass]
public class StructuredDataTypeInstanceForTests
{
    private readonly SDTLangLanguage _language = SDTLangLanguage.Instance;
    private readonly SdtInstanceFactory _factory = new(SDTLangLanguage.Instance);

    [TestMethod]
    public void AllFields()
    {
        var fieldValues = new FieldValues([
            (_language.B_b2d, new D { Name = "d" }),
            (_language.B_name, "b")
        ]);

        var instance = (B)_factory.Create(typeof(B), fieldValues);

        Assert.AreEqual("d", instance.B2d.Name);
        Assert.AreEqual("b", instance.Name);
    }

    [TestMethod]
    public void SomeUnset()
    {
        var fieldValues = new FieldValues([
            (_language.A_name, "a")
        ]);

        var instance = (A)_factory.Create(typeof(A), fieldValues);

        Assert.AreEqual("a", instance.Name);
        Assert.Throws<UnsetFieldException>(() => _ = instance.A2b);
        Assert.Throws<UnsetFieldException>(() => _ = instance.A2c);
    }

    [TestMethod]
    public void Nested()
    {
        var nested = new B { B2d = new D { Name = "d" }, Name = "b" };
        var fieldValues = new FieldValues([
            (_language.A_a2b, nested)
        ]);

        var instance = (A)_factory.Create(typeof(A), fieldValues);

        Assert.AreEqual("d", instance.A2b.B2d.Name);
    }

    [TestMethod]
    public void NotSdt()
    {
        Assert.ThrowsExactly<UnsupportedStructuredDataTypeException>(() =>
            _factory.Create(typeof(string), new FieldValues()));
    }

    [TestMethod]
    public void NotCreatable()
    {
        Assert.ThrowsExactly<UnsupportedStructuredDataTypeException>(() =>
            _factory.Create(typeof(IStructuredDataTypeInstance), new FieldValues()));
    }

    [TestMethod]
    public void UnknownKey()
    {
        var fieldValues = new FieldValues([
            (_language.B_name, "b")
        ]);

        Assert.ThrowsExactly<UnsupportedStructuredDataTypeException>(() =>
            _factory.Create(typeof(A), fieldValues));
    }

    private class SdtInstanceFactory(Language language) : AbstractBaseNodeFactory(language)
    {
        public override INode CreateNode(NodeId id, Classifier classifier) => throw new NotSupportedException();

        public override Enum GetEnumerationLiteral(EnumerationLiteral literal) => throw new NotSupportedException();

        public override IStructuredDataTypeInstance CreateStructuredDataTypeInstance(
            StructuredDataType structuredDataType,
            IFieldValues fieldValues) => throw new NotSupportedException();

        public IStructuredDataTypeInstance Create(Type sdtType, IFieldValues fieldValues) =>
            StructuredDataTypeInstanceFor(sdtType, fieldValues);
    }
}