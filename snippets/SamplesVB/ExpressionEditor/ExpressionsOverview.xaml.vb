Imports System.Windows
Imports System
Imports System.Linq.Expressions

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class ExpressionsOverview
        Inherits Window
        Public Class Club
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub HandleExpression()
            ' >> radexpressioneditor-expressions-overview-block_1-vb
            Dim expr = CType(Me.ExpressionEditor.Expression, LambdaExpression)
            If expr IsNot Nothing Then
                Dim newBody = Linq.Expressions.Expression.Convert(expr.Body, GetType(Integer))
                Dim expr2 = TryCast(Linq.Expressions.Expression.Lambda(newBody, expr.Parameters), Expression(Of Func(Of Club, Integer)))
                Dim func = expr2.Compile()
            End If
            ' << radexpressioneditor-expressions-overview-block_1-vb
        End Sub
    End Class
End Namespace
