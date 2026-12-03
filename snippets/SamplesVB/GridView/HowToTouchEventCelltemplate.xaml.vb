Imports System.Windows
Imports Telerik.Windows.Input.Touch
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToTouchEventCelltemplate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-how-to-touch-event-celltemplate-block_2-vb
            Dim someButton = New Button()
            Telerik.Windows.Input.Touch.TouchManager.SetTouchMode(someButton, TouchMode.None)
            ' << radgridview-how-to-touch-event-celltemplate-block_2-vb
        End Sub
    End Class
End Namespace
