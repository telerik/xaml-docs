Imports System.ComponentModel.DataAnnotations
Imports System.Windows
Imports Telerik.Windows.Controls.Data.CardView
Imports WpfApplication.SamplesCS.CardView.FeaturesFilteringWindow

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class FeaturesValidation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcardview-features-validation-example_1_validating_a_data_field-vb
        Private Sub RadCardView_CardDataFieldValidating(sender As Object, e As CardDataFieldValidatingEventArgs)
            If Equals(e.DataField.DataMemberBinding.Path.Path, "Number") Then
                Dim dataItem = CType(e.DataField.Item, CardInfo)
                If dataItem.Number < 0 Then
                    e.IsValid = False
                End If
            End If
        End Sub
        ' << radcardview-features-validation-example_1_validating_a_data_field-vb

        ' >> radcardview-features-validation-example_2_implementing_validation_logic_in_the_view_model-vb
        Private numberField As Integer
        Public Property Number As Integer
            Get
                Return numberField
            End Get
            Set(value As Integer)
                If value < 0 Then
                    Throw New ValidationException("Positive number required.")
                Else
                    numberField = value
                End If
            End Set
        End Property
        ' << radcardview-features-validation-example_2_implementing_validation_logic_in_the_view_model-vb


    End Class
    Friend Class [MyClass]

        ' >> radcardview-features-validation-example_4_using_data_annotations_in_the_view_model-vb
        Private numberField As Integer

        <Range(0, Integer.MaxValue, ErrorMessage:="Positive number required.")>
        Public Property Number As Integer
            Get
                Return numberField
            End Get
            Set(value As Integer)
                numberField = value
            End Set
        End Property
        ' << radcardview-features-validation-example_4_using_data_annotations_in_the_view_model-vb

    End Class
End Namespace
