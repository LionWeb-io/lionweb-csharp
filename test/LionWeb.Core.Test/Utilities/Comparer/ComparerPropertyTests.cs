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

// ReSharper disable InconsistentNaming

namespace LionWeb.Core.Test.Utilities.Comparer;

using Build.Languages;
using Core.Utilities;
using Languages.Generated.V2024_1.CustomPrimitiveTypeLang;
using Languages.Generated.V2024_1.SDTLang;
using Languages.Generated.V2024_1.Shapes.M2;
using M3;

[TestClass]
public class ComparerPropertyTests : ComparerTestsBase
{
    #region String

    [TestMethod]
    public void Same_String_Null()
    {
        var left = lF.NewDocumentation("a");
        left.Text = null;
        var right = rF.NewDocumentation("b");
        right.SetText(null);
        AreEqual(left, right);
    }

    [TestMethod]
    public void Same_String_Empty()
    {
        var left = lF.NewDocumentation("a");
        left.Text = "";
        var right = rF.NewDocumentation("b");
        right.SetText("");
        AreEqual(left, right);
    }

    [TestMethod]
    public void Same_String()
    {
        var left = lF.NewLine("a");
        left.Name = "hi";
        var right = rF.NewLine("b");
        right.SetName("hi");
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_String()
    {
        var left = lF.NewLine("a");
        left.Name = "hi";
        var right = rF.NewLine("b");
        right.SetName("bye");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, "hi", _builtIns.INamed_name, right, "bye") { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_String_LeftUnset()
    {
        var left = lF.NewLine("a");
        var right = rF.NewLine("b");
        right.SetName("bye");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, _builtIns.INamed_name, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_String_LeftNull()
    {
        var left = lF.NewDocumentation("a");
        left.Text = null;
        var right = rF.NewDocumentation("b");
        right.SetText("bye");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, rightDocumentationText, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_String_LeftEmpty()
    {
        var left = lF.NewDocumentation("a");
        left.Text = "";
        var right = rF.NewDocumentation("b");
        right.SetText("bye");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, "", leftDocumentationText, right, "bye") { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_String_RightUnset()
    {
        var left = lF.NewLine("a");
        left.Name = "hi";
        var right = rF.NewLine("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, _builtIns.INamed_name, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_String_RightNull()
    {
        var left = lF.NewDocumentation("a");
        left.Text = "hi";
        var right = rF.NewDocumentation("b");
        right.SetText(null);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, leftDocumentationText, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_String_RightEmpty()
    {
        var left = lF.NewDocumentation("a");
        left.Text = "hi";
        var right = rF.NewDocumentation("b");
        right.SetText("");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, "hi", leftDocumentationText, right, "") { Parent = parent }
        );
    }

    #endregion

    #region Int

    [TestMethod]
    public void Same_Int()
    {
        var left = lF.NewCoord("a");
        left.X = 10;
        var right = rF.NewCoord("b");
        right.SetX(10);
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_Int()
    {
        var left = lF.NewCoord("a");
        left.X = 10;
        var right = rF.NewCoord("b");
        right.SetX(20);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, 10, leftCoordX, right, 20) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Int_LeftUnset()
    {
        var left = lF.NewCoord("a");
        var right = rF.NewCoord("b");
        right.SetX(20);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, rightCoordX, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Int_RightUnset()
    {
        var left = lF.NewCoord("a");
        left.X = 10;
        var right = rF.NewCoord("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, leftCoordX, right) { Parent = parent }
        );
    }

    #endregion

    #region Bool

    [TestMethod]
    public void Same_Bool()
    {
        var left = lF.NewDocumentation("a");
        left.Technical = true;
        var right = rF.NewDocumentation("b");
        right.SetTechnical(true);
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_Bool()
    {
        var left = lF.NewDocumentation("a");
        left.Technical = true;
        var right = rF.NewDocumentation("b");
        right.SetTechnical(false);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, true, leftDocumentationTechnical, right, false) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Bool_LeftUnset()
    {
        var left = lF.NewDocumentation("a");
        var right = rF.NewDocumentation("b");
        right.SetTechnical(false);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, rightDocumentationTechnical, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Bool_RightUnset()
    {
        var left = lF.NewDocumentation("a");
        left.Technical = true;
        var right = rF.NewDocumentation("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, leftDocumentationTechnical, right) { Parent = parent }
        );
    }

    #endregion

    #region Enum

    [TestMethod]
    public void Same_Enum()
    {
        // we construct both sides from _leftFactory_, otherwise we have different enum literals, and they are not equal.
        var left = lF.NewMaterialGroup("a");
        left.MatterState = MatterState.liquid;
        var pseudoRight = lF.NewMaterialGroup("b");
        pseudoRight.SetMatterState(lF.GetMatterState("liquid"));
        AreEqual(left, pseudoRight);
    }

    [TestMethod]
    public void Different_Enum_Type()
    {
        var left = lF.NewMaterialGroup("a");
        left.MatterState = MatterState.liquid;
        var right = rF.NewMaterialGroup("b");
        right.SetMatterState(rF.GetMatterState("liquid"));

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyEnumTypeDifference(left, MatterState.liquid, leftMaterialGroupMatterState, right,
                rF.GetMatterState("liquid")) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Enum_Value()
    {
        var left = lF.NewMaterialGroup("a");
        left.MatterState = MatterState.liquid;
        var right = rF.NewMaterialGroup("b");
        right.SetMatterState(rF.GetMatterState("gas"));

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, MatterState.liquid, leftMaterialGroupMatterState, right,
                rF.GetMatterState("gas")) { Parent = parent },
            new PropertyEnumTypeDifference(left, MatterState.liquid, leftMaterialGroupMatterState, right,
                rF.GetMatterState("gas")) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Enum_LeftUnset()
    {
        var left = lF.NewMaterialGroup("a");
        var right = rF.NewMaterialGroup("b");
        right.SetMatterState(rF.GetMatterState("liquid"));

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, rightMaterialGroupMatterState, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Enum_RightUnset()
    {
        var left = lF.NewMaterialGroup("a");
        left.MatterState = MatterState.liquid;
        var right = rF.NewMaterialGroup("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, leftMaterialGroupMatterState, right) { Parent = parent }
        );
    }

    #endregion

    #region SDT

    private static readonly Property sdtProperty = SDTLangLanguage.Instance.SDTConcept_decimal;

    [TestMethod]
    public void Same_Sdt()
    {
        var left = new SDTConcept("a");
        left.Decimal = new() { Int = 10, Frac = 1 };
        var right = new SDTConcept("b");
        right.Decimal = new() { Int = 10, Frac = 1 };
        AreEqual(right, right);
    }

    [TestMethod]
    public void Different_Sdt_Value()
    {
        var left = new SDTConcept("a");
        left.Decimal = new() { Int = 10, Frac = 1 };
        var right = new SDTConcept("b");
        right.Decimal = new() { Int = 20, Frac = 1 };

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, new Decimal { Int = 10, Frac = 1 }, sdtProperty, right,
                new Decimal { Int = 20, Frac = 1 }) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Sdt_LeftUnset()
    {
        var left = new SDTConcept("a");
        var right = new SDTConcept("b");
        right.Decimal = new() { Int = 20, Frac = 1 };

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, sdtProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Sdt_RightUnset()
    {
        var left = new SDTConcept("a");
        left.Decimal = new() { Int = 10, Frac = 1 };
        var right = new SDTConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, sdtProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region Custom

    #region CustomType

    private static readonly Property customTypeProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_customTypeOptional;

    [TestMethod]
    public void Same_CustomType()
    {
        var left = new PrimitiveConcept("a");
        left.CustomTypeOptional = new("x", 1);
        var right = new PrimitiveConcept("b");
        right.CustomTypeOptional = new("x", 1);
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_CustomType()
    {
        var left = new PrimitiveConcept("a");
        left.CustomTypeOptional = new("x", 1);
        var right = new PrimitiveConcept("b");
        right.CustomTypeOptional = new("y", 1);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, new CustomType("x", 1), customTypeProperty, right, new CustomType("y", 1)) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomType_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.CustomTypeOptional = new("y", 1);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, customTypeProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomType_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.CustomTypeOptional = new("x", 1);
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, customTypeProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region CustomEqualityType

    private static readonly Property customEqualityTypeProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_customEqualityTypeOptional;

    [TestMethod]
    public void Same_CustomEqualityType()
    {
        var left = new PrimitiveConcept("a");
        left.CustomEqualityTypeOptional = new(10);
        var right = new PrimitiveConcept("b");
        right.CustomEqualityTypeOptional = new(10);
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_CustomEqualityType()
    {
        var left = new PrimitiveConcept("a");
        left.CustomEqualityTypeOptional = new(10);
        var right = new PrimitiveConcept("b");
        right.CustomEqualityTypeOptional = new(20);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, new CustomEqualityType(10), customEqualityTypeProperty, right, new CustomEqualityType(20)) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomEqualityType_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.CustomEqualityTypeOptional = new(20);
        

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, customEqualityTypeProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomEqualityType_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.CustomEqualityTypeOptional = new(10);
        
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, customEqualityTypeProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region CustomReferenceType

    private static readonly Property customReferenceTypeProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_customReferenceTypeOptional;

    [TestMethod]
    public void Same_CustomReferenceType()
    {
        var value = new CustomReferenceType { Value = "x" };

        var left = new PrimitiveConcept("a");
        left.CustomReferenceTypeOptional = value;
        var right = new PrimitiveConcept("b");
        right.CustomReferenceTypeOptional = value;
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_CustomReferenceType()
    {
        var leftValue = new CustomReferenceType { Value = "x" };
        var rightValue = new CustomReferenceType { Value = "x" };

        var left = new PrimitiveConcept("a");
        left.CustomReferenceTypeOptional = leftValue;
        var right = new PrimitiveConcept("b");
        right.CustomReferenceTypeOptional = rightValue;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, leftValue, customReferenceTypeProperty, right, rightValue) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomReferenceType_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.CustomReferenceTypeOptional = new CustomReferenceType { Value = "y" };

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, customReferenceTypeProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomReferenceType_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.CustomReferenceTypeOptional = new CustomReferenceType { Value = "x" };
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, customReferenceTypeProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region String

    private static readonly Property customStringProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_stringOptional;

    [TestMethod]
    public void Same_CustomString()
    {
        var left = new PrimitiveConcept("a");
        left.StringOptional = "x";
        var right = new PrimitiveConcept("b");
        right.StringOptional = "x";
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_CustomString()
    {
        var left = new PrimitiveConcept("a");
        left.StringOptional = "x";
        var right = new PrimitiveConcept("b");
        right.StringOptional = "y";

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, "x", customStringProperty, right, "y") { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomString_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.StringOptional = "y";

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, customStringProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_CustomString_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.StringOptional = "x";
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, customStringProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region Integer

    private static readonly Property customIntegerProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_integerOptional;

    [TestMethod]
    public void Same_Integer()
    {
        var left = new PrimitiveConcept("a");
        left.IntegerOptional = 10;
        var right = new PrimitiveConcept("b");
        right.IntegerOptional = 10;
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_Integer()
    {
        var left = new PrimitiveConcept("a");
        left.IntegerOptional = 10;
        var right = new PrimitiveConcept("b");
        right.IntegerOptional = 20;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, 10, customIntegerProperty, right, 20) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Integer_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.IntegerOptional = 20;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, customIntegerProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Integer_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.IntegerOptional = 10;
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, customIntegerProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region Boolean

    private static readonly Property customBooleanProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_booleanOptional;

    [TestMethod]
    public void Same_Boolean()
    {
        var left = new PrimitiveConcept("a");
        left.BooleanOptional = true;
        var right = new PrimitiveConcept("b");
        right.BooleanOptional = true;
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_Boolean()
    {
        var left = new PrimitiveConcept("a");
        left.BooleanOptional = true;
        var right = new PrimitiveConcept("b");
        right.BooleanOptional = false;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, true, customBooleanProperty, right, false) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Boolean_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.BooleanOptional = false;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, customBooleanProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Boolean_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.BooleanOptional = true;
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, customBooleanProperty, right) { Parent = parent }
        );
    }

    #endregion

    #region Decimal

    private static readonly Property decimalProperty = CustomPrimitiveTypeLangLanguage.Instance.PrimitiveConcept_decimalOptional;

    [TestMethod]
    public void Same_Decimal()
    {
        var left = new PrimitiveConcept("a");
        left.DecimalOptional = 10;
        var right = new PrimitiveConcept("b");
        right.DecimalOptional = 10;
        AreEqual(left, right);
    }

    [TestMethod]
    public void Different_Decimal()
    {
        var left = new PrimitiveConcept("a");
        left.DecimalOptional = 10;
        var right = new PrimitiveConcept("b");
        right.DecimalOptional = 20;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new PropertyValueDifference(left, 10m, decimalProperty, right, 20m) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Decimal_LeftUnset()
    {
        var left = new PrimitiveConcept("a");
        var right = new PrimitiveConcept("b");
        right.DecimalOptional = 20;

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureLeftDifference(left, decimalProperty, right) { Parent = parent }
        );
    }

    [TestMethod]
    public void Different_Decimal_RightUnset()
    {
        var left = new PrimitiveConcept("a");
        left.DecimalOptional = 10;
        var right = new PrimitiveConcept("b");

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, decimalProperty, right) { Parent = parent }
        );
    }

    #endregion

    #endregion

    [TestMethod]
    public void Different_Disjoint()
    {
        var left = lF.NewCoord("a");
        left.X = 10;
        var right = rF.NewCoord("b");
        right.SetY(10);

        var parent = new NodeDifference(left, right);
        AreDifferent(left, right,
            parent,
            new UnsetFeatureRightDifference(left, leftCoordX, right) { Parent = parent },
            new UnsetFeatureLeftDifference(left, rightCoordY, right) { Parent = parent }
        );
    }
}