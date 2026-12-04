Imports System.Windows
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddataform-getting-started-getting-started-example_2_creating_an_employee_class_with_some_exposed_properties-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Occupation As String
            Public Property StartingDate As Date
            Public Property IsMarried As Boolean
            Public Property Salary As Integer
            Public Property Gender As Gender
        End Class
        ' << raddataform-getting-started-getting-started-example_2_creating_an_employee_class_with_some_exposed_properties-vb

        ' >> raddataform-getting-started-getting-started-example_3_create_gender_enumeration-vb
        Public Enum Gender
            Female
            Male
        End Enum
        ' << raddataform-getting-started-getting-started-example_3_create_gender_enumeration-vb

        Private Sub BindSingleItem()
            ' >> raddataform-getting-started-getting-started-example_4_binding_a_single_item_to_raddataform-vb
            Dim employee As Employee = New Employee() With {
    .FirstName = "Sarah",
    .LastName = "Blake",
    .Occupation = "Supplied Manager",
    .StartingDate = New DateTime(2005, 04, 12),
    .IsMarried = True,
    .Salary = 3500,
    .Gender = Gender.Female
}
            Me.RadDataForm1.CurrentItem = employee
            ' << raddataform-getting-started-getting-started-example_4_binding_a_single_item_to_raddataform-vb
        End Sub

        ' >> raddataform-getting-started-getting-started-example_5_creating_an_employeeservice_class_with_a_static_getemployees_method-vb
        Public Class EmployeeService
            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
                employees.Add(New Employee() With {
    .FirstName = "Sarah",
    .LastName = "Blake",
    .Occupation = "Supplied Manager",
    .StartingDate = New DateTime(2005, 04, 12),
    .IsMarried = True,
    .Salary = 3500,
    .Gender = Gender.Female
})
                employees.Add(New Employee() With {
    .FirstName = "Jane",
    .LastName = "Simpson",
    .Occupation = "Security",
    .StartingDate = New DateTime(2008, 12, 03),
    .IsMarried = True,
    .Salary = 2000,
    .Gender = Gender.Female
})
                employees.Add(New Employee() With {
    .FirstName = "John",
    .LastName = "Peterson",
    .Occupation = "Consultant",
    .StartingDate = New DateTime(2005, 04, 12),
    .IsMarried = False,
    .Salary = 2600,
    .Gender = Gender.Male
})
                employees.Add(New Employee() With {
    .FirstName = "Peter",
    .LastName = "Bush",
    .Occupation = "Cashier",
    .StartingDate = New DateTime(2005, 04, 12),
    .IsMarried = True,
    .Salary = 2300,
    .Gender = Gender.Male
})
                Return employees
            End Function
        End Class
        ' << raddataform-getting-started-getting-started-example_5_creating_an_employeeservice_class_with_a_static_getemployees_method-vb

        Private Sub SetItemsSource()
            ' >> raddataform-getting-started-getting-started-example_6_set_the_itemssource_of_the_raddataform_to_the_observable_collection-vb
            Me.RadDataForm1.ItemsSource = EmployeeService.GetEmployees()
            ' << raddataform-getting-started-getting-started-example_6_set_the_itemssource_of_the_raddataform_to_the_observable_collection-vb
        End Sub
    End Class
End Namespace
