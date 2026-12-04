Imports System.Windows
Imports System.Collections.ObjectModel
Imports System

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class GettingStartedGettingStartedTreemap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreemap-getting-started-getting-started-treemap-block_1-vb
        Public Class Team
            Public Property Name As String
            Public Property Managers As ObservableCollection(Of Manager)
            Public ReadOnly Property ManagersCount As Integer
                Get
                    Return Managers.Count
                End Get
            End Property
        End Class

        Public Class Manager
            Public Property Name As String
            Public Property Employees As ObservableCollection(Of Employee)
            Public ReadOnly Property EmployeesCount As Integer
                Get
                    Return Employees.Count
                End Get
            End Property
        End Class

        Public Class Employee
            Public Property Name As String
            Public Property Salary As Double
        End Class
        ' << radtreemap-getting-started-getting-started-treemap-block_1-vb

        ' >> radtreemap-getting-started-getting-started-treemap-block_2-vb
        Public Function GetData() As ObservableCollection(Of Team)
            Dim r As Random = New Random()
            Dim teams = New ObservableCollection(Of Team)()
            For i = 0 To 2
                Dim team = New Team() With {
                    .Name = "Team " & i.ToString(),
                    .Managers = New ObservableCollection(Of Manager)()
                }
                For k = 0 To 1
                    Dim manager = New Manager() With {
                        .Name = "Manager " & k.ToString(),
                        .Employees = New ObservableCollection(Of Employee)()
                    }
                    Dim employeesCount = r.Next(3, 6)
                    For y = 0 To 2
                        manager.Employees.Add(New Employee() With {
                            .Name = "Employee " & y.ToString(),
                            .Salary = r.Next(3000, 10000)
                        })
                    Next
                    team.Managers.Add(manager)
                Next
                teams.Add(team)
            Next

            Return teams
        End Function
        ' << radtreemap-getting-started-getting-started-treemap-block_2-vb

    End Class
End Namespace
