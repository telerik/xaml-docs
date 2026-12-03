Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.GridView
    Public Class MyViewModel
    End Class

    Public Partial Class HierarchicalGridviewSelfReferencingGrid
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class WrapperClass

        ' >> radgridview-hierarchical-gridview-self-referencing-grid-example_2_creating_the_viewmodel-vb
        Public Class MyViewModel
            Private employeesField As ObservableCollection(Of Employee)
            Public ReadOnly Property Employees As ObservableCollection(Of Employee)
                Get
                    If employeesField Is Nothing Then
                        employeesField = EmployeeService.GetEmployees()
                    End If

                    Return employeesField
                End Get
            End Property
        End Class

        Public Class EmployeeService
            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()

                employees.Add(New Employee() With {
    .Name = "Sarah Blake",
    .Title = "Supplied Manager",
    .Id = 1,
    .ManagerId = Nothing
})
                employees.Add(New Employee() With {
    .Id = 2,
    .ManagerId = 1,
    .Name = "Jane Simpson",
    .Title = "Security"
})
                employees.Add(New Employee() With {
    .Id = 3,
    .ManagerId = 1,
    .Name = "John Peterson",
    .Title = "Consultant"
})
                employees.Add(New Employee() With {
    .Id = 4,
    .ManagerId = 3,
    .Name = "Peter Bush",
    .Title = "Cashier"
})
                employees.Add(New Employee() With {
    .Id = 5,
    .ManagerId = 3,
    .Name = "Will Grigs",
    .Title = "Consultant"
})

                Return employees
            End Function
        End Class

        Public Class Employee
            Implements INotifyPropertyChanged
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Private idField As Integer
            Private managerIdField As Integer?
            Private nameField As String
            Private titleField As String

            Public Property Id As Integer
                Get
                    Return idField
                End Get
                Set(value As Integer)
                    If value <> idField Then
                        idField = value
                        OnPropertyChanged("Id")
                    End If
                End Set
            End Property

            Public Property ManagerId As Integer?
                Get
                    Return managerIdField
                End Get
                Set(value As Integer?)
                    If value <> managerIdField Then
                        managerIdField = value
                        OnPropertyChanged("ManagerId")
                    End If
                End Set
            End Property


            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(value, nameField) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Public Property Title As String
                Get
                    Return titleField
                End Get
                Set(value As String)
                    If Not Equals(value, titleField) Then
                        titleField = value
                        OnPropertyChanged("Title")
                    End If
                End Set
            End Property

            Public Sub New()

            End Sub

            Public Sub New(id As Integer, managerId As Integer, name As String, title As String)
                nameField = name
                idField = id
                managerIdField = managerId
                titleField = title
            End Sub

            Protected Overridable Sub OnPropertyChanged(args As PropertyChangedEventArgs)
                Dim handler = PropertyChangedEvent
                If handler IsNot Nothing Then
                    handler(Me, args)
                End If
            End Sub

            Private Sub OnPropertyChanged(propertyName As String)
                OnPropertyChanged(New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radgridview-hierarchical-gridview-self-referencing-grid-example_2_creating_the_viewmodel-vb
    End Class
End Namespace
