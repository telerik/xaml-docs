using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Fields;
using Telerik.Windows.Documents.Model.Fields.CodeExpressions;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesFieldsAndDocumentVariablesCustomFields : Window
    {
        public FeaturesFieldsAndDocumentVariablesCustomFields()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_1-cs

        public class CustomField : CodeBasedField
        // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_1-cs
        {

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_2-cs

            private static readonly string FieldType = "CUSTOMFIELD";
            public override string FieldTypeName
            {
                get
                {
                    return CustomField.FieldType;
                }
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_2-cs

            public static void RegisterFieldType()
            {
                // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_3-cs

                CodeBasedFieldFactory.RegisterFieldType(CustomField.FieldType, () => new CustomField());
                // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_3-cs
            }

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_4-cs

            public override Field CreateInstance()
            {
                return new CustomField();
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_4-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_5-cs
            private readonly FieldProperty myProperty;
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_5-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_6-cs

            [XamlSerializable]
            public string MyProperty
            {
                get
                {
                    return this.myProperty.GetValue();
                }
                set
                {
                    if (!this.myProperty.IsNestedField && this.myProperty.GetValue() == value)
                    {
                        return;
                    }

                    this.myProperty.SetValue(value);
                    this.InvalidateCode();
                }
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_6-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_7-cs

            public static readonly FieldPropertyDefinition MyPropertyProperty = new FieldPropertyDefinition("MyProperty");
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_7-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_8-cs

            public CustomField()
            {
                this.myProperty = new FieldProperty(this, CustomField.MyPropertyProperty);
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_8-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_9-cs

            protected override void CopyPropertiesFromCodeExpression(FieldCodeExpression fieldCodeExpression)
            {
                base.CopyPropertiesFromCodeExpression(fieldCodeExpression);
                this.myProperty.SetValue(fieldCodeExpression.FieldArgumentNode);
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_9-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_10-cs

            protected override void BuildCodeOverride()
            {
                base.BuildCodeOverride();
                this.CodeBuilder.SetFieldArgument(this.myProperty);
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_10-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_11-cs

            public override void CopyPropertiesFrom(Field fromField)
            {
                base.CopyPropertiesFrom(fromField);
                CustomField customField = (CustomField)fromField;
                this.myProperty.CopyPropertiesFrom(customField.myProperty);
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_11-cs

            // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_12-cs

            protected override DocumentFragment GetResultFragment()
            {
                return DocumentFragment.CreateFromInline(new Span(this.MyProperty));
            }
            // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_12-cs

            public static void RegisterFieldUpdateInfo()
            {
                // >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_13-cs

                FieldsUpdateManager.RegisterFieldUpdateInfo(typeof(CustomField), new FieldTypeUpdateInfo() { Priority = -1000 });
                // << radrichtextbox-features-fields-and-document-variables-custom-fields-block_13-cs
            }
        }

    }
}