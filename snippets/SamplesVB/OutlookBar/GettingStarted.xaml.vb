Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.OutlookBar
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radoutlookbar-getting-started-block_4-vb
        Private Sub RadOutlookBar1_SelectionChanged(sender As Object, e As RoutedEventArgs)
            Dim newSelectedItem As RadOutlookBarItem = TryCast(TryCast(sender, RadOutlookBar).SelectedItem, RadOutlookBarItem)
        End Sub
        ' << radoutlookbar-getting-started-block_4-vb

    End Class
End Namespace
