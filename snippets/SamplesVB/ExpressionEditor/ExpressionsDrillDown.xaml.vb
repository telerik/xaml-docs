Imports System.Windows

Namespace WpfApplication.SamplesCS.ExpressionEditor
    Public Partial Class ExpressionsDrillDown
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub EnableDrillDown()
            ' >> radexpressioneditor-expressions-drill-down-example_2_enabling_drill_down_in_code_behind-vb
            Me.radExpressionEditor.IsFieldsDrillDownEnabled = True
            ' << radexpressioneditor-expressions-drill-down-example_2_enabling_drill_down_in_code_behind-vb
        End Sub
    End Class
End Namespace
