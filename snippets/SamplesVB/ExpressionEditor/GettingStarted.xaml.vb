Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Expressions
Imports Telerik.Windows.Documents.RichTextBoxCommands

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radexpressioneditor-getting-started-example_2-vb
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Occupation As String
            Public Property StartingDate As Date
            Public Property IsMarried As Boolean
            Public Property Salary As Integer
            Public Sub New()
            End Sub
            Public Shared Function GetEmployees() As ObservableCollection(Of Employee)
                Dim employees As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()
                employees.Add(New Employee() With {
                    .FirstName = "Sarah",
                    .LastName = "Blake",
                    .Occupation = "Supplied Manager",
                    .StartingDate = New DateTime(2005, 04, 12),
                    .IsMarried = True,
                    .Salary = 3500
                })
                employees.Add(New Employee() With {
                    .FirstName = "Jane",
                    .LastName = "Simpson",
                    .Occupation = "Security",
                    .StartingDate = New DateTime(2008, 12, 03),
                    .IsMarried = True,
                    .Salary = 2000
                })
                employees.Add(New Employee() With {
                    .FirstName = "John",
                    .LastName = "Peterson",
                    .Occupation = "Consultant",
                    .StartingDate = New DateTime(2005, 04, 12),
                    .IsMarried = False,
                    .Salary = 2600
                })
                employees.Add(New Employee() With {
                    .FirstName = "Peter",
                    .LastName = "Bush",
                    .Occupation = "Cashier",
                    .StartingDate = New DateTime(2005, 04, 12),
                    .IsMarried = True,
                    .Salary = 2300
                })
                Return employees
            End Function
        End Class
        ' << radexpressioneditor-getting-started-example_2-vb

        ' >> radexpressioneditor-getting-started-example_3-vb
        Public Class MyViewModel
            Private employeesField As ObservableCollection(Of Employee)
            Public ReadOnly Property Employees As ObservableCollection(Of Employee)
                Get
                    If employeesField Is Nothing Then
                        employeesField = Employee.GetEmployees()
                    End If
                    Return employeesField
                End Get
            End Property
        End Class
        ' << radexpressioneditor-getting-started-example_3-vb

        ' >> radexpressioneditor-getting-started-example_7-vb
        Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs)
            Me.expressionEditor.OnApplyTemplate()

            Dim expressionTextBox = CType(Me.expressionEditor.Template.FindName("PART_ExpressionNodeEditor", Me.expressionEditor), ExpressionTextBox)
            Dim radRichTextBox = CType(expressionTextBox.Template.FindName("RichTextBox", expressionTextBox), RadRichTextBox)

            AddHandler radRichTextBox.CommandExecuting, AddressOf radRichTextBox_CommandExecuting
        End Sub

        Private Sub radRichTextBox_CommandExecuting(sender As Object, e As CommandExecutingEventArgs)
            Dim radRichTextBox = CType(sender, RadRichTextBox)

            If TypeOf e.Command Is PasteCommand Then
                e.Cancel = True
                radRichTextBox.Insert(Clipboard.GetText())
            End If
        End Sub
        ' << radexpressioneditor-getting-started-example_7-vb
    End Class
End Namespace
