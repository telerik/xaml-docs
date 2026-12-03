Imports System.Windows
Imports System
Imports System.ComponentModel
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class HowToIntegrateWithRadgridview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddataform-how-to-integrate-with-radgridview-example_1_creating_an_employee_class_that_implements_inotifypropertychanged-vb
        Public Class Employee
            Implements INotifyPropertyChanged
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
            Private firstNameField As String
            Private lastNameField As String
            Private ocupationField As String
            Private startingDateField As Date
            Private isMarriedField As Boolean
            Public Property FirstName As String
                Get
                    Return firstNameField
                End Get
                Set(value As String)
                    If Not Equals(value, firstNameField) Then
                        firstNameField = value
                        OnPropertyChanged("FirstName")
                    End If
                End Set
            End Property
            Public Property LastName As String
                Get
                    Return lastNameField
                End Get
                Set(value As String)
                    If Not Equals(value, lastNameField) Then
                        lastNameField = value
                        OnPropertyChanged("LastName")
                    End If
                End Set
            End Property
            Public Property Ocupation As String
                Get
                    Return ocupationField
                End Get
                Set(value As String)
                    If Not Equals(value, ocupationField) Then
                        ocupationField = value
                        OnPropertyChanged("Ocupation")
                    End If
                End Set
            End Property
            Public Property StartingDate As Date
                Get
                    Return startingDateField
                End Get
                Set(value As Date)
                    If value <> startingDateField Then
                        startingDateField = value
                        OnPropertyChanged("StartingDate")
                    End If
                End Set
            End Property
            Public Property IsMarried As Boolean
                Get
                    Return isMarriedField
                End Get
                Set(value As Boolean)
                    If isMarriedField <> value Then
                        isMarriedField = value
                        OnPropertyChanged("IsMarried")
                    End If
                End Set
            End Property
            Private salaryField As Integer
            Public Property Salary As Integer
                Get
                    Return salaryField
                End Get
                Set(value As Integer)
                    If salaryField <> value Then
                        salaryField = value
                        OnPropertyChanged("Salary")
                    End If
                End Set
            End Property
            Public Sub New()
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
            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
                employees.Add(New Employee() With {
                    .FirstName = "Sarah",
                    .LastName = "Blake",
                    .Ocupation = "Supplied Manager",
                    .StartingDate = New DateTime(2005, 04, 12),
                    .IsMarried = True,
                    .Salary = 3500
                })
                employees.Add(New Employee() With {
                    .FirstName = "Jane",
                    .LastName = "Simpson",
                    .Ocupation = "Security",
                    .StartingDate = New DateTime(2008, 12, 03),
                    .IsMarried = True,
                    .Salary = 2000
                })
                employees.Add(New Employee() With {
                    .FirstName = "John",
                    .LastName = "Peterson",
                    .Ocupation = "Consultant",
                    .StartingDate = New DateTime(2005, 04, 12),
                    .IsMarried = False,
                    .Salary = 2600
                })
                employees.Add(New Employee() With {
                    .FirstName = "Peter",
                    .LastName = "Bush",
                    .Ocupation = "Casheer",
                    .StartingDate = New DateTime(2005, 04, 12),
                    .IsMarried = True,
                    .Salary = 2300
                })
                Return employees
            End Function
        End Class
        ' << raddataform-how-to-integrate-with-radgridview-example_1_creating_an_employee_class_that_implements_inotifypropertychanged-vb

        Private Sub SetGridViewItemsSource()
            ' >> raddataform-how-to-integrate-with-radgridview-example_3_setting_the_radgridview_s_itemssource-vb
            Me.RadGridView1.ItemsSource = Employee.GetEmployees()
            ' << raddataform-how-to-integrate-with-radgridview-example_3_setting_the_radgridview_s_itemssource-vb
        End Sub
    End Class
End Namespace
