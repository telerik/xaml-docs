Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.DataFilter
    Public Partial Class DatafilterGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatafilter-datafilter-getting-started-example_3_defining_the_employee_class-vb
        Public Class Employee
            Public Sub New(name As String, companyName As String, title As String)
                Me.Name = name
                Me.CompanyName = companyName
                Me.Title = title
            End Sub
            Public Property Name As String
            Public Property CompanyName As String
            Public Property Title As String
        End Class
        ' << raddatafilter-datafilter-getting-started-example_3_defining_the_employee_class-vb

        ' >> raddatafilter-datafilter-getting-started-example_5_creating_a_collection_of_employees-vb
        Private Sub CreateEmployeesCollection()
            Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
            employees.Add(New Employee("Maria Anders", "Alfreds Futterkiste", "Sales Representative"))
            employees.Add(New Employee("Ana Trujillo", "Ana Trujillo Emparedados y helados", "Owner"))
            employees.Add(New Employee("Antonio Moreno", "Antonio Moreno Taqueria", "Owner"))
            employees.Add(New Employee("Thomas Hardy", "Around the Horn", "Sales Representative"))
            employees.Add(New Employee("Hanna Moos", "Blauer See Delikatessen", "Sales Representative"))
            employees.Add(New Employee("Frederique Citeaux", "Blondesddsl pere et fils", "Marketing Manager"))
            employees.Add(New Employee("Martin Sommer", "Bolido Comidas preparadas", "Owner"))
            employees.Add(New Employee("Laurence Lebihan", "Bon app'", "Owner"))
            employees.Add(New Employee("Elizabeth Lincoln", "Bottom-Dollar Markets", "Accounting manager"))
            employees.Add(New Employee("Victoria Ashworth", "B's Beverages", "Sales representative"))
            Me.radDataFilter.Source = employees
        End Sub
        ' << raddatafilter-datafilter-getting-started-example_5_creating_a_collection_of_employees-vb
    End Class
End Namespace
