Imports System.Collections.ObjectModel
Imports System.Threading
Imports System.Windows

Namespace WpfApplication.SamplesCS.BusyIndicator
    Public Partial Class HowToIntegrateWithServicesAndRadwindow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbusyindicator-how-to-integrate-with-services-and-radwindow-retrieved_sample_data-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Age As Integer
            Public Property Married As Boolean
        End Class
        ' << radbusyindicator-how-to-integrate-with-services-and-radwindow-retrieved_sample_data-vb

        ' >> radbusyindicator-how-to-integrate-with-services-and-radwindow-employeeservice_class-vb
        Public Class EmployeeService
            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
                Dim employee As Employee = New Employee()
                employee.FirstName = "Maria"
                employee.LastName = "Anders"
                employee.Married = True
                employee.Age = 24
                employees.Add(employee)        '...
                Thread.Sleep(employees.Count * 100)
                Return employees
            End Function
        End Class
        ' << radbusyindicator-how-to-integrate-with-services-and-radwindow-employeeservice_class-vb
        ' 
#If False Then
        ' >> radbusyindicator-how-to-integrate-with-services-and-radwindow-backgroundworker_usage-vb
        Public Partial Class RadWindow1
            Private worker As BackgroundWorker = New BackgroundWorker()

            Public Sub New()
                InitializeComponent()
                Me.radWindow.Show()
                AddHandler worker.DoWork, AddressOf WorkerDoWork
                AddHandler worker.RunWorkerCompleted, AddressOf WorkerRunWorkerCompleted
            End Sub

            Private Sub WorkerDoWork(sender As Object, e As DoWorkEventArgs)
                e.Result = EmployeeService.GetEmployees()
            End Sub

            Private Sub UpdateGridDataSource(employees As ObservableCollection(Of Employee))
                Me.radGridView.ItemsSource = employees
                Me.radBusyIndicator.IsBusy = False
            End Sub

            Private Sub WorkerRunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs)
                Dispatcher.BeginInvoke(New Action(Of ObservableCollection(Of Employee))(AddressOf Me.UpdateGridDataSource), e.Result)
            End Sub

            Private Sub LoadDataButton_Click(sender As Object, e As RoutedEventArgs)
                If Not worker.IsBusy Then
                    Me.radBusyIndicator.IsBusy = True
                    worker.RunWorkerAsync()
                End If
            End Sub
        End Class
        ' << radbusyindicator-how-to-integrate-with-services-and-radwindow-backgroundworker_usage-vb
#End If
        ' 
#If False Then
        ' >> radbusyindicator-how-to-integrate-with-services-and-radwindow-open_radwindow-vb
        Dim radWindow = New RadWindow1()
        radWindow.Show()
        ' << radbusyindicator-how-to-integrate-with-services-and-radwindow-open_radwindow-vb
#End If
        ' 
    End Class
End Namespace
