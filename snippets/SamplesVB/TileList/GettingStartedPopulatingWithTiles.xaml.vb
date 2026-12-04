Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TileList
    Public Partial Class GettingStartedPopulatingWithTiles
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radtilelist-getting-started-populating-with-tiles-block_7-vb
            Me.RadTileList.ItemsSource = EmployeeService.GetEmployees()
            ' << radtilelist-getting-started-populating-with-tiles-block_7-vb
        End Sub

        ' >> radtilelist-getting-started-populating-with-tiles-block_2-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Occupation As String
            Public Property Salary As Integer
        End Class
        ' << radtilelist-getting-started-populating-with-tiles-block_2-vb

        ' >> radtilelist-getting-started-populating-with-tiles-block_4-vb
        Public Class EmployeeService
            Public Sub New()
            End Sub

            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
                employees.Add(New Employee() With {
                    .FirstName = "Sarah",
                    .LastName = "Blake",
                    .Occupation = "Suppliess Manager",
                    .Salary = 3500
                })
                employees.Add(New Employee() With {
                    .FirstName = "Jane",
                    .LastName = "Simpson",
                    .Occupation = "Security",
                    .Salary = 2000
                })
                employees.Add(New Employee() With {
                    .FirstName = "John",
                    .LastName = "Peterson",
                    .Occupation = "Consultant",
                    .Salary = 2600
                })
                employees.Add(New Employee() With {
                    .FirstName = "Peter",
                    .LastName = "Bush",
                    .Occupation = "Cashier",
                    .Salary = 2300
                })
                Return employees
            End Function
        End Class
        ' << radtilelist-getting-started-populating-with-tiles-block_4-vb



    End Class
End Namespace
