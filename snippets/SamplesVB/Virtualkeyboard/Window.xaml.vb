Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Virtualkeyboard
    Public Partial Class Window
        Inherits System.Windows.Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowKeyboardWindow()
            ' >> radvirtualkeyboard-window-block_1-vb
            Dim keyboardWindow = New RadVirtualKeyboardWindow(New RadVirtualKeyboard())
            keyboardWindow.Show()
            ' << radvirtualkeyboard-window-block_1-vb
        End Sub

    End Class
End Namespace
