Imports System.Windows
' >> raddataform-validation-item-level-example_1_including_system_componentmodel_dataannotations-vb
Imports System.ComponentModel.DataAnnotations
' << raddataform-validation-item-level-example_1_including_system_componentmodel_dataannotations-vb

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class ValidationItemLevel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub OnPropertyChanged(propertyName As String)
        End Sub

        ' >> raddataform-validation-item-level-example_2_creating_an_employee_class_with_validation_attributes-vb
        Public Class Employee
            <Required>
            Public Property FirstName As String
            <Required(ErrorMessage:="LastName is required")>
            Public Property LastName As String
            <Range(21, 70)>
            Public Property Age As Integer
            <RegularExpression("[a-z]#[0-9]*")>
            Public Property EmployeeID As String
        End Class
        ' << raddataform-validation-item-level-example_2_creating_an_employee_class_with_validation_attributes-vb

        ' >> raddataform-validation-item-level-example_3_set_validation_through_data_dataannotations-vb
        Private firstNameField As String

        <Required>
        Public Property FirstName As String
            Get
                Return firstNameField
            End Get
            Set(value As String)
                If Not Equals(value, firstNameField) Then
                    Dim validationContext As ValidationContext = New ValidationContext(Me, Nothing, Nothing)
                    validationContext.MemberName = "FirstName"
                    Validator.ValidateProperty(value, validationContext)
                    firstNameField = value
                    OnPropertyChanged("FirstName")
                End If
            End Set
        End Property
        ' << raddataform-validation-item-level-example_3_set_validation_through_data_dataannotations-vb
    End Class
End Namespace
