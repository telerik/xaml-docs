Imports System
Imports System.Linq.Expressions
Imports System.Windows
Imports Telerik.Windows.Data
Imports Employee = WpfApplication.SamplesCS.ExpressionEditor.GettingStarted.Employee

Namespace RadExpressionEditor_WPF
    Public Class MyViewModel
    End Class

    Public Partial Class MainPage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radexpressioneditor-getting-started-example_5-vb
        Private genericFilterDescriptor As FilterDescriptor(Of Employee) = New FilterDescriptor(Of Employee)()
        Private Sub ExpressionEditor_ExpressionChanged(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            If Me.ExpressionEditor.Expression IsNot Nothing AndAlso Me.ExpressionEditor.Expression.GetType() Is GetType(Expression(Of Func(Of Employee, Boolean))) Then
                genericFilterDescriptor.FilteringExpression = CType(Me.ExpressionEditor.Expression, Expression(Of Func(Of Employee, Boolean)))
                If Not Me.GridView.FilterDescriptors.Contains(genericFilterDescriptor) Then
                    Me.GridView.FilterDescriptors.Add(genericFilterDescriptor)
                End If
            ElseIf Me.ExpressionEditor.Expression Is Nothing Then
                If Me.GridView.FilterDescriptors.Contains(genericFilterDescriptor) Then
                    Me.GridView.FilterDescriptors.Remove(genericFilterDescriptor)
                End If
            End If
        End Sub
        ' << radexpressioneditor-getting-started-example_5-vb
    End Class
End Namespace
