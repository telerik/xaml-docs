Imports Telerik.Windows.Controls
Imports System
Imports System.Windows
Imports System.Windows.Resources

Namespace WpfApplication.SamplesCS.Virtualkeyboard
    Public Partial Class KeysLayout
        Inherits System.Windows.Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private virtualKeyboard As RadVirtualKeyboard = New RadVirtualKeyboard()
        Private xmlString As String = String.Empty

        Private Sub LoadLayoutFromString()
            ' >> radvirtualkeyboard-keys-layout-block_2-vb
            virtualKeyboard.LoadLayout(xmlString)
            ' << radvirtualkeyboard-keys-layout-block_2-vb
        End Sub

        Private Sub LoadLayoutFromResource()
            ' >> radvirtualkeyboard-keys-layout-block_3-vb
            Dim info As StreamResourceInfo = Application.GetResourceStream(New Uri("/WpfApplication;component/keys-layout-file.xml", UriKind.Relative))
            virtualKeyboard.LoadLayout(info.Stream)
            ' << radvirtualkeyboard-keys-layout-block_3-vb
        End Sub

        Private Sub LoadLayoutFromFile()
            ' >> radvirtualkeyboard-keys-layout-block_4-vb
            virtualKeyboard.LoadLayout(filename:=Nothing)
            ' << radvirtualkeyboard-keys-layout-block_4-vb
        End Sub

    End Class
End Namespace
