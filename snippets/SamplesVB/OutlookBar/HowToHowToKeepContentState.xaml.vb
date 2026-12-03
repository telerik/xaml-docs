Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.OutlookBar
    Public Partial Class HowToHowToKeepContentState
        Inherits Window
        Private outlookBar As RadOutlookBar
        Public Sub New()
            Me.InitializeComponent()
            ' >> radoutlookbar-how-to-how-to-keep-content-state-block_2-vb
            outlookBar.IsContentPreserved = True
            ' << radoutlookbar-how-to-how-to-keep-content-state-block_2-vb
        End Sub



    End Class
End Namespace
