Imports System.Windows
Imports System.Windows.Controls
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Data.DataFilter

Namespace WpfApplication.SamplesCS.DataFilter
    Public Partial Class HowToCreateCustomFilterEditors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> raddatafilter-how-to-create-custom-filter-editors-block_2-vb
    Public Class EditorTemplateRule
        Private propertyNameField As String
        Private dataTemplateField As DataTemplate

        Public Property PropertyName As String
            Get
                Return propertyNameField
            End Get
            Set(value As String)
                propertyNameField = value
            End Set
        End Property
        Public Property DataTemplate As DataTemplate
            Get
                Return dataTemplateField
            End Get
            Set(value As DataTemplate)
                dataTemplateField = value
            End Set
        End Property
    End Class
    ' << raddatafilter-how-to-create-custom-filter-editors-block_2-vb

    ' >> raddatafilter-how-to-create-custom-filter-editors-block_3-vb
    Public Class MyEditorTemplateSelector
        Inherits DataTemplateSelector
        Private editorTemplateRulesField As List(Of EditorTemplateRule)

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim propertyDefinition = CType(item, ItemPropertyDefinition)

            For Each rule In EditorTemplateRules
                If Equals(rule.PropertyName, propertyDefinition.PropertyName) Then Return rule.DataTemplate
            Next

            Return MyBase.SelectTemplate(item, container)
        End Function

        Public ReadOnly Property EditorTemplateRules As List(Of EditorTemplateRule)
            Get
                If editorTemplateRulesField Is Nothing Then editorTemplateRulesField = New List(Of EditorTemplateRule)()

                Return editorTemplateRulesField
            End Get
        End Property
    End Class
    ' << raddatafilter-how-to-create-custom-filter-editors-block_3-vb

    Public Class EditorTemplateSelector
        Inherits MyEditorTemplateSelector
    End Class

    ' >> raddatafilter-how-to-create-custom-filter-editors-block_5-vb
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
    ' << raddatafilter-how-to-create-custom-filter-editors-block_5-vb

    Public Module SampleData
        Public Function GetEmployees() As ObservableCollection(Of Employee)
            Return New ObservableCollection(Of Employee)()
        End Function

        Public Function GetData() As ObservableCollection(Of Employee)
            Return New ObservableCollection(Of Employee)()
        End Function
    End Module

    Public Class HowToCreateCustomFilterEditorsHelper
        Private Sub CreateEmployeesExample()
            ' >> raddatafilter-how-to-create-custom-filter-editors-block_6-vb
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
            ' << raddatafilter-how-to-create-custom-filter-editors-block_6-vb
        End Sub
    End Class
End Namespace
