Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class ExpressionsLambdas
        Inherits Window
        Public Class TaskItem
            Public Property SubTasks As List(Of Object) = New List(Of Object)()
        End Class

        Public Class Employee
            Public Property Tasks As List(Of TaskItem) = New List(Of TaskItem)()
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowNestedLambda()
            ' >> radexpressioneditor-expressions-lambdas-block_1-vb

            ' << radexpressioneditor-expressions-lambdas-block_1-vb
            Dim nestedLambda As Func(Of Employee, IEnumerable(Of TaskItem)) = Function(item) item.Tasks.Where(Function(param0) param0.SubTasks.Count > 2)
        End Sub
    End Class
End Namespace
