Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Fields
Imports Telerik.Windows.Documents.Model.Fields.CodeExpressions

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesFieldsAndDocumentVariablesCustomFields
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_1-vb

        ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_1-vb
        Public Class CustomField
            Inherits CodeBasedField

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_2-vb

            Private Shared ReadOnly FieldType As String = "CUSTOMFIELD"
            Public Overrides ReadOnly Property FieldTypeName As String
                Get
                    Return FieldType
                End Get
            End Property
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_2-vb

            Public Shared Sub RegisterFieldType()
                ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_3-vb

                Call CodeBasedFieldFactory.RegisterFieldType(FieldType, Function() New CustomField())
                ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_3-vb
            End Sub

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_4-vb

            Public Overrides Function CreateInstance() As Field
                Return New CustomField()
            End Function
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_4-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_5-vb
            Private ReadOnly myPropertyField As FieldProperty
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_5-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_6-vb

            <XamlSerializable>
            Public Property MyProperty As String
                Get
                    Return myPropertyField.GetValue()
                End Get
                Set(value As String)
                    If Not myPropertyField.IsNestedField AndAlso Equals(myPropertyField.GetValue(), value) Then
                        Return
                    End If

                    myPropertyField.SetValue(value)
                    InvalidateCode()
                End Set
            End Property
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_6-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_7-vb

            Public Shared ReadOnly MyPropertyProperty As FieldPropertyDefinition = New FieldPropertyDefinition("MyProperty")
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_7-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_8-vb

            Public Sub New()
                myPropertyField = New FieldProperty(Me, MyPropertyProperty)
            End Sub
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_8-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_9-vb

            Protected Overrides Sub CopyPropertiesFromCodeExpression(fieldCodeExpression As FieldCodeExpression)
                MyBase.CopyPropertiesFromCodeExpression(fieldCodeExpression)
                myPropertyField.SetValue(fieldCodeExpression.FieldArgumentNode)
            End Sub
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_9-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_10-vb

            Protected Overrides Sub BuildCodeOverride()
                MyBase.BuildCodeOverride()
                CodeBuilder.SetFieldArgument(myPropertyField)
            End Sub
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_10-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_11-vb

            Public Overrides Sub CopyPropertiesFrom(fromField As Field)
                MyBase.CopyPropertiesFrom(fromField)
                Dim customField = CType(fromField, CustomField)
                myPropertyField.CopyPropertiesFrom(customField.myPropertyField)
            End Sub
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_11-vb

            ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_12-vb

            Protected Overrides Function GetResultFragment() As DocumentFragment
                Return DocumentFragment.CreateFromInline(New Span(MyProperty))
            End Function
            ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_12-vb

            Public Shared Sub RegisterFieldUpdateInfo()
                ' >> radrichtextbox-features-fields-and-document-variables-custom-fields-block_13-vb

                Call FieldsUpdateManager.RegisterFieldUpdateInfo(GetType(CustomField), New FieldTypeUpdateInfo() With {
                    .Priority = -1000
                })
                ' << radrichtextbox-features-fields-and-document-variables-custom-fields-block_13-vb
            End Sub
        End Class

    End Class
End Namespace
