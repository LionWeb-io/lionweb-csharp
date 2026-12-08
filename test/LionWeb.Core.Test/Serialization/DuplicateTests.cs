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

namespace LionWeb.Core.Test.Serialization;

using Languages.Generated.V2024_1.TestLanguage;
using M1;
using M3;

[TestClass]
public class DuplicateTests : SerializationTestsBase
{
    [TestMethod]
    public void DuplicateId()
    {
        var materialGroup = new LinkTestConcept("duplicate") { Containment_1 = new LinkTestConcept("duplicate") };

        var exception = Assert.ThrowsExactly<SerializerException>(() =>
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().SerializeToChunk([materialGroup]));
        Assert.AreEqual("nodes have same id 'duplicate': LionWeb.Core.Test.Languages.Generated.V2024_1.TestLanguage.LinkTestConcept", exception.Message);
    }

    [TestMethod]
    public void DuplicateId_M2()
    {
        var lang = new DynamicLanguage("myLang", _lionWebVersion);
        lang.Concept("duplicate", "keyA", "nameA");
        lang.Concept("duplicate", "keyB", "nameB");

        var exception = Assert.ThrowsExactly<SerializerException>(() =>
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().SerializeToChunk([lang]));
        Assert.AreEqual("nodes have same id 'duplicate': LionWeb.Core.M3.DynamicConcept", exception.Message);
    }

    [TestMethod]
    public void DuplicateId_M2_Annotations()
    {
        var lang = new DynamicLanguage("myLang", _lionWebVersion);
        lang.Concept("idA", "keyA", "nameA").WithAnnotation(new TestAnnotation("duplicate"));
        lang.Concept("idB", "keyB", "nameB").WithAnnotation(new TestAnnotation("duplicate"));
        ;

        var exception = Assert.ThrowsExactly<SerializerException>(() =>
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().SerializeToChunk([lang]));
        Assert.AreEqual("nodes have same id 'duplicate': LionWeb.Core.Test.Languages.Generated.V2024_1.TestLanguage.TestAnnotation", exception.Message);
    }

    [TestMethod]
    public void DuplicateNode()
    {
        var b = new LinkTestConcept("b");
        var a = new LinkTestConcept("a") { Containment_1 = b };
        var b2 = new LinkTestConcept("b");

        Assert.ThrowsExactly<SerializerException>(() =>
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().Serialize([a, b, b]).ToList());
        var exception = Assert.ThrowsExactly<SerializerException>(() =>
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().Serialize([a, b, b2]).ToList());
        Assert.AreEqual("nodes have same id 'b': LionWeb.Core.Test.Languages.Generated.V2024_1.TestLanguage.LinkTestConcept", exception.Message);
    }

    [TestMethod]
    public void DuplicateUsedLanguage()
    {
        var lang = new DynamicLanguage("abc", _lionWebVersion) { Key = TestLanguageLanguage.Instance.Key, Version = TestLanguageLanguage.Instance.Version };
        var materialGroup = lang.Concept("efg", TestLanguageLanguage.Instance.LinkTestConcept.Key,
            TestLanguageLanguage.Instance.LinkTestConcept.Name);
        var defaultShape = materialGroup.Containment("ijk",
            TestLanguageLanguage.Instance.LinkTestConcept_containment_1.Key,
            TestLanguageLanguage.Instance.LinkTestConcept_containment_1.Name);

        var a = lang.GetFactory().CreateNode("a", materialGroup);
        var b = new LinkTestConcept("b");
        a.Set(defaultShape, b);

        var exception = Assert.ThrowsExactly<SerializerException>(() =>
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().SerializeToChunk([a]));
        Assert.AreEqual("different languages with same key 'TestLanguage' / version '0': LionWeb.Core.M3.DynamicLanguage, LionWeb.Core.Test.Languages.Generated.V2024_1.TestLanguage.TestLanguageLanguage", exception.Message);
    }

    [TestMethod]
    public void DuplicateUsedLanguage_DifferentVersion()
    {
        var lang = new DynamicLanguage("abc", _lionWebVersion) { Key = TestLanguageLanguage.Instance.Key, Version = TestLanguageLanguage.Instance.Version + "hello" };
        var materialGroup = lang.Concept("efg", TestLanguageLanguage.Instance.LinkTestConcept.Key,
            TestLanguageLanguage.Instance.LinkTestConcept.Name);
        var defaultShape = materialGroup.Containment("ijk",
            TestLanguageLanguage.Instance.LinkTestConcept_containment_1.Key,
            TestLanguageLanguage.Instance.LinkTestConcept_containment_1.Name);

        var a = lang.GetFactory().CreateNode("a", materialGroup);
        var b = new LinkTestConcept("b");
        a.Set(defaultShape, b);

        var serializationChunk =
            new SerializerBuilder().WithLionWebVersion(_lionWebVersion).Build().SerializeToChunk([a]);
        Assert.AreEqual(2, serializationChunk.Languages.Length);
    }
}