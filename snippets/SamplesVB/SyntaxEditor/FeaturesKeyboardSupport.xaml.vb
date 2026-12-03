Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.UI

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radsyntaxeditor-features-keyboard-support-block_1-vb
        Private Sub SyntaxEditor_PreviewSyntaxEditorKeyDown(sender As Object, e As PreviewSyntaxEditorKeyEventArgs)
            If e.Key = Key.S AndAlso KeyboardModifiers.IsControlDown Then
                e.OriginalArgs.Handled = True
            End If
        End Sub
        ' << radsyntaxeditor-features-keyboard-support-block_1-vb
    End Class
End Namespace
