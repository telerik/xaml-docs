Imports Telerik.Windows.Controls
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesColumnTypesMulticolumncomboboxcolumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-columntypes-column-types-multicolumncomboboxcolumn-example_1_defining_the_models_and_viewmodel-vb
        Public Class Employee
            Public Property ID As Integer
            Public Property Name As String
            Public Property Title As String
            Public Property City As String
            Public Property Country As String
        End Class

        Public Class Department
            Public Property ID As Integer
            Public Property EmployeeID As Integer
            Public Property Name As String

            Public ReadOnly Property Employees As ObservableCollection(Of Employee)
                Get
                    Dim countries = New ObservableCollection(Of Employee)()
                    For i = 0 To 9
                        Dim employee As Employee = New Employee()
                        employee.ID = i
                        employee.Name = "Name " & i.ToString()
                        employee.Title = "Title " & i.ToString()
                        employee.City = "City " & i.ToString()
                        employee.Country = "Country " & i.ToString()

                        countries.Add(employee)
                    Next

                    Return countries
                End Get
            End Property
        End Class

        Public Class MyViewModel
            Inherits ViewModelBase
            Public ReadOnly Property Departments As ObservableCollection(Of Department)
                Get
                    Dim locations = New ObservableCollection(Of Department)()
                    For i = 0 To 9
                        Dim department As Department = New Department()
                        department.ID = i
                        department.EmployeeID = i
                        department.Name = "Department " & i.ToString()
                        locations.Add(department)
                    Next

                    Return locations
                End Get
            End Property
        End Class
        ' << radgridview-columns-columntypes-column-types-multicolumncomboboxcolumn-example_1_defining_the_models_and_viewmodel-vb
    End Class
End Namespace
