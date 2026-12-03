Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Virtualkeyboard
    Public Partial Class CultureSupport
        Inherits System.Windows.Window
        Private virtualKeyboard As RadVirtualKeyboard
        Public Sub New()
            Me.InitializeComponent()
            ' >> radvirtualkeyboard-culture-support-block_2-xaml
            virtualKeyboard.Culture = New CultureInfo("bg-BG")
            ' << radvirtualkeyboard-culture-support-block_2-xaml
        End Sub

    End Class
End Namespace
