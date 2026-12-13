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

namespace LionWeb.Core.Test.NodeApi.Dynamic;

using Languages.Generated.V2024_1.TestLanguage;
using M2;
using M3;
using Core.Migration;

/// Base for tests on <see cref="DynamicNode">dynamic nodes</see> of <c>TestLanguage</c>.
/// <para>
/// The dynamic language is a <see cref="DynamicLanguageCloner">clone</see> of the generated <see cref="TestLanguageLanguage"/>.
/// Members are named like their counterparts in <see cref="TestLanguageLanguage"/>,
/// so tests copied from <c>NodeApi/Generated</c> can use the same names.
/// </para>
public abstract class DynamicTestLanguageTestsBase
{
    private static readonly TestLanguageLanguage _generated = TestLanguageLanguage.Instance;

    protected static readonly DynamicLanguage Lang =
        new DynamicLanguageCloner(_generated.LionWebVersion).Clone(_generated);

    #region Node creation

    protected static DynamicNode newDataTypeTestConcept(string id) => (DynamicNode)Create(id, DataTypeTestConcept);
    protected static DynamicNode newLinkTestConcept(string id) => (DynamicNode)Create(id, LinkTestConcept);
    protected static DynamicPartitionInstance newTestPartition(string id) => (DynamicPartitionInstance)Create(id, TestPartition);
    protected static DynamicAnnotationInstance newTestAnnotation(string id) => (DynamicAnnotationInstance)Create(id, TestAnnotation);
    protected static DynamicAnnotationInstance newRestrictedTestAnnotation(string id) => (DynamicAnnotationInstance)Create(id, RestrictedTestAnnotation);

    private static INode Create(string id, Classifier classifier) =>
        Lang.GetFactory().CreateNode(id, classifier);

    #endregion

    #region Language elements

    protected static Concept DataTypeTestConcept => (Concept)Lang.ClassifierByKey(_generated.DataTypeTestConcept.Key);
    protected static M3.Property DataTypeTestConcept_booleanValue_0_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_booleanValue_0_1.Key);
    protected static M3.Property DataTypeTestConcept_booleanValue_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_booleanValue_1.Key);
    protected static M3.Property DataTypeTestConcept_enumValue_0_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_enumValue_0_1.Key);
    protected static M3.Property DataTypeTestConcept_enumValue_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_enumValue_1.Key);
    protected static M3.Property DataTypeTestConcept_integerValue_0_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_integerValue_0_1.Key);
    protected static M3.Property DataTypeTestConcept_integerValue_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_integerValue_1.Key);
    protected static M3.Property DataTypeTestConcept_stringValue_0_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_stringValue_0_1.Key);
    protected static M3.Property DataTypeTestConcept_stringValue_1 => (M3.Property)DataTypeTestConcept.FeatureByKey(_generated.DataTypeTestConcept_stringValue_1.Key);
    protected static Concept LinkTestConcept => (Concept)Lang.ClassifierByKey(_generated.LinkTestConcept.Key);
    protected static M3.Containment LinkTestConcept_containment_0_1 => (M3.Containment)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_containment_0_1.Key);
    protected static M3.Containment LinkTestConcept_containment_0_n => (M3.Containment)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_containment_0_n.Key);
    protected static M3.Containment LinkTestConcept_containment_1 => (M3.Containment)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_containment_1.Key);
    protected static M3.Containment LinkTestConcept_containment_1_n => (M3.Containment)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_containment_1_n.Key);
    protected static M3.Containment LinkTestConcept_otherContainment_0_1 => (M3.Containment)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_otherContainment_0_1.Key);
    protected static M3.Reference LinkTestConcept_reference_0_1 => (M3.Reference)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_reference_0_1.Key);
    protected static M3.Reference LinkTestConcept_reference_0_n => (M3.Reference)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_reference_0_n.Key);
    protected static M3.Reference LinkTestConcept_reference_1 => (M3.Reference)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_reference_1.Key);
    protected static M3.Reference LinkTestConcept_reference_1_n => (M3.Reference)LinkTestConcept.FeatureByKey(_generated.LinkTestConcept_reference_1_n.Key);
    protected static M3.Annotation RestrictedTestAnnotation => (M3.Annotation)Lang.ClassifierByKey(_generated.RestrictedTestAnnotation.Key);
    protected static Enumeration SecondTestEnumeration => Lang.Enumerations().Single(e => e.Key == _generated.SecondTestEnumeration.Key);
    protected static Enum SecondTestEnumeration_literal1 => Lang.GetFactory().GetEnumerationLiteral(SecondTestEnumeration.Literals.Single(l => l.Key == _generated.SecondTestEnumeration_literal1.Key));
    protected static Enum SecondTestEnumeration_literal2 => Lang.GetFactory().GetEnumerationLiteral(SecondTestEnumeration.Literals.Single(l => l.Key == _generated.SecondTestEnumeration_literal2.Key));
    protected static Enum SecondTestEnumeration_literal3 => Lang.GetFactory().GetEnumerationLiteral(SecondTestEnumeration.Literals.Single(l => l.Key == _generated.SecondTestEnumeration_literal3.Key));
    protected static M3.Annotation TestAnnotation => (M3.Annotation)Lang.ClassifierByKey(_generated.TestAnnotation.Key);
    protected static M3.Containment TestAnnotation_containment => (M3.Containment)TestAnnotation.FeatureByKey(_generated.TestAnnotation_containment.Key);
    protected static M3.Reference TestAnnotation_ref => (M3.Reference)TestAnnotation.FeatureByKey(_generated.TestAnnotation_ref.Key);
    protected static Enumeration TestEnumeration => Lang.Enumerations().Single(e => e.Key == _generated.TestEnumeration.Key);
    protected static Enum TestEnumeration_literal1 => Lang.GetFactory().GetEnumerationLiteral(TestEnumeration.Literals.Single(l => l.Key == _generated.TestEnumeration_literal1.Key));
    protected static Enum TestEnumeration_literal2 => Lang.GetFactory().GetEnumerationLiteral(TestEnumeration.Literals.Single(l => l.Key == _generated.TestEnumeration_literal2.Key));
    protected static Enum TestEnumeration_literal3 => Lang.GetFactory().GetEnumerationLiteral(TestEnumeration.Literals.Single(l => l.Key == _generated.TestEnumeration_literal3.Key));
    protected static Concept TestPartition => (Concept)Lang.ClassifierByKey(_generated.TestPartition.Key);
    protected static M3.Containment TestPartition_data => (M3.Containment)TestPartition.FeatureByKey(_generated.TestPartition_data.Key);
    protected static M3.Containment TestPartition_links => (M3.Containment)TestPartition.FeatureByKey(_generated.TestPartition_links.Key);

    #endregion
}
