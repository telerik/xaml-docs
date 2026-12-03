Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.ComponentModel.DataAnnotations

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class ValidationValidation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private DataForm1 As RadDataForm

        ' >> raddataform-validation-validation-example_1_handling_the_validatingitem_event-vb
        Private Sub DataForm1_ValidatingItem(sender As Object, e As ComponentModel.CancelEventArgs)
            Dim employer = TryCast(DataForm1.CurrentItem, Employee)
            If employer.Salary < 1000 Then
                e.Cancel = True
                RadWindow.Alert("You have to raise " & employer.LastName & " salary")
            End If
        End Sub
        ' << raddataform-validation-validation-example_1_handling_the_validatingitem_event-vb
        Private startingDateField As Date
        ' >> raddataform-validation-validation-example_2_perform_the_validation_inside_the_property_setter-vb
        Public Property StartingDate As Date
            Get
                Return startingDateField
            End Get
            Set(value As Date)
                If value <> startingDateField Then
                    If value > Date.Now Then
                        Throw New ValidationException("Starting date should not be earlier than 2011")
                    Else
                        startingDateField = value
                        OnPropertyChanged("StartingDate")
                    End If
                End If
            End Set
        End Property
        ' << raddataform-validation-validation-example_2_perform_the_validation_inside_the_property_setter-vb

        Private Sub OnPropertyChanged(name As String)
        End Sub
    End Class
End Namespace
