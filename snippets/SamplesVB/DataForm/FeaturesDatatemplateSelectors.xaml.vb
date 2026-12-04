Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class FeaturesDatatemplateSelectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class Employee
        Public Property FirstName As String
        Public Property LastName As String
        Public Property Salary As Double
        Public Property Gender As Gender


    End Class
    Public Enum Gender
        Female
        Male
    End Enum
    ' >> raddataform-features-datatemplate-selectors-example_2_defining_a_datatemplateselector-vb
    Public Class EmployeesEditTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim employee As Employee = TryCast(item, Employee)
            If employee Is Nothing Then
                Return Nothing
            ElseIf employee.Salary > 2500 Then
                Return BigSalaryTemplate
            Else
                Return SmallSalaryTemplate
            End If
        End Function
        Public Property BigSalaryTemplate As DataTemplate
        Public Property SmallSalaryTemplate As DataTemplate
    End Class
    ' << raddataform-features-datatemplate-selectors-example_2_defining_a_datatemplateselector-vb
End Namespace
