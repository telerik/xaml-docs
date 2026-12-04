Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.ComponentModel.DataAnnotations

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesManagingDataValidation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-features-managing-data-validation-example_3_add_custom_logic_in_the_code_behind-vb
        Private Sub radGridView_CellValidating(sender As Object, e As GridViewCellValidatingEventArgs)
            If Equals(e.Cell.Column.UniqueName, "OrderNO") Then
                If e.NewValue.ToString().Length < 5 Then
                    e.IsValid = False
                    e.ErrorMessage = "OrderNO must be longer than five characters."
                End If
            End If
        End Sub
        ' << radgridview-features-managing-data-validation-example_3_add_custom_logic_in_the_code_behind-vb

        ' >> radgridview-features-managing-data-validation-example_4_set_validation_on_a_property_level-vb
        Public Class Order

            Private _Total As Integer
            Private orderNoField As String
            Public Property OrderNO As String
                Get
                    Return orderNoField
                End Get
                Set(value As String)
                    If value.Length < 5 Then
                        Throw New Exception("OrderNo should be longer than 5 characters.")
                    End If
                    orderNoField = value
                End Set
            End Property

            Public Property Total As Integer
                Get
                    Return _Total
                End Get
                Friend Set(value As Integer)
                    _Total = value
                End Set
            End Property
        End Class
        ' << radgridview-features-managing-data-validation-example_4_set_validation_on_a_property_level-vb

        ' >> radgridview-features-managing-data-validation-example_6_apply_custom_logic_in_the_rowvalidating_event-vb
        Private Sub radGridView_RowValidating(sender As Object, e As GridViewRowValidatingEventArgs)

            Dim order As Order = TryCast(e.Row.DataContext, Order)
            If String.IsNullOrEmpty(order.OrderNO) OrElse order.OrderNO.Length < 5 Then
                Dim validationResult As GridViewCellValidationResult = New GridViewCellValidationResult()
                validationResult.PropertyName = "OrderNO"
                validationResult.ErrorMessage = "OrderNO is required and must be at least five characters"
                e.ValidationResults.Add(validationResult)
                e.IsValid = False
            End If

            If order.Total < 0 Then
                Dim validationResult As GridViewCellValidationResult = New GridViewCellValidationResult()
                validationResult.PropertyName = "Total"
                validationResult.ErrorMessage = "Total must be positive"
                e.ValidationResults.Add(validationResult)
                e.IsValid = False
            End If
        End Sub
        ' << radgridview-features-managing-data-validation-example_6_apply_custom_logic_in_the_rowvalidating_event-vb

        Private orderNoField As String

        ' >> radgridview-features-managing-data-validation-example_7_set_validation_through_data_dataannotations-vb
        <Required>
        Public Property OrderNO As String
            Get
                Return orderNoField
            End Get
            Set(value As String)
                Dim validationContext As ValidationContext = New ValidationContext(Me, Nothing, Nothing)
                validationContext.MemberName = "OrderNO"
                Validator.ValidateProperty(value, validationContext)
                orderNoField = value
            End Set
        End Property
        ' << radgridview-features-managing-data-validation-example_7_set_validation_through_data_dataannotations-vb


    End Class
End Namespace
