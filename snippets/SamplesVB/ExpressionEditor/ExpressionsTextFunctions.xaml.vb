Imports System.Windows

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class ExpressionsTextFunctions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetExpressionText()
            ' >> radexpressioneditor-expressions-text-functions-example_1_creating_the_expression_in_code_behind-vb
            Me.ExpressionEditor.ExpressionText = "Name.EndsWith(""l"")"
            ' << radexpressioneditor-expressions-text-functions-example_1_creating_the_expression_in_code_behind-vb
        End Sub
    End Class
End Namespace
