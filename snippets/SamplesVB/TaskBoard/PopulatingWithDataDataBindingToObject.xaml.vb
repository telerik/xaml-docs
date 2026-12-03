Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class PopulatingWithDataDataBindingToObject
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtaskboard-populating-with-data-data-binding-to-object-block_1-vb
        Public Class Task
            Public Property Assignee As Employee
            Public Property Header As String
            Public Property Description As String
            Public Property State As String
            Public Property ShowIndicator As Boolean
            Public Property CategoryName As String
            Public Property Tags As List(Of Object)
        End Class
        Public Class Employee
            Public Property Id As Integer
            Public Property IconPath As String
            Public Property Name As String
        End Class
        Public Class MainViewModel
            Private _employees As List(Of Employee)
            Public Property Tasks As ObservableCollection(Of Task)
            Public Sub New()
                Tasks = GetCustomTasks2()
            End Sub
            Public ReadOnly Property Employess As List(Of Employee)
                Get
                    If _employees Is Nothing Then
                        _employees = New List(Of Employee) From {
    New Employee() With {
            .Id = 1,
            .Name = "Bella",
            .IconPath = "/Project_NameSpace;component/Images/Bella.jpg"
        },
    New Employee() With {
            .Id = 2,
            .Name = "Smith",
            .IconPath = "/Project_NameSpace;component/Images/Smith.jpg"
        },
    New Employee() With {
            .Id = 3,
            .Name = "John",
            .IconPath = "/Project_NameSpace;component/Images/John.jpg"
        }
}
                    End If
                    Return _employees
                End Get
            End Property
            Private Function GetCustomTasks2() As ObservableCollection(Of Task)
                Dim tasks As ObservableCollection(Of Task) = New ObservableCollection(Of Task) From {
                    New Task() With {
        .Assignee = Employess(0),
        .Header = "RadDocking: Create Unit Test ",
        .Description = "Add Unit Tests",
        .State = "Done",
        .CategoryName = "Low",
        .ShowIndicator = True,
        .Tags = New List(Of Object)() From {
                ".Net Core",
                "R3"
            }
    },
                    New Task() With {
        .Assignee = Employess(1),
        .Header = "RadPanelBar: IsExpanded property is not respected",
        .Description = "Fix Bug",
        .State = "Not Done",
        .CategoryName = "Medium",
        .ShowIndicator = True,
        .Tags = New List(Of Object)() From {
                "Important",
                "R2"
            }
    },
                    New Task() With {
        .Assignee = Employess(2),
        .Header = "RadChartView: Implement Animation Feature",
        .Description = "Implement animations for all series in RadChartView",
        .State = "In Progress",
        .CategoryName = "High",
        .ShowIndicator = True,
        .Tags = New List(Of Object)() From {
                "R1",
                Date.Now
            }
    }
}
                Return tasks
            End Function
        End Class
        ' << radtaskboard-populating-with-data-data-binding-to-object-block_1-vb

    End Class
End Namespace
