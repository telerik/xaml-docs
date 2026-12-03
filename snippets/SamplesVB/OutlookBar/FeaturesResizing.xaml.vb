Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.OutlookBar
    Public Partial Class FeaturesResizing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radoutlookbar-features-resizing-block_7-xaml
        Private Sub RadOutlookBar_ItemPositionChanged(sender As Object, e As PositionChangedEventArgs)
            Dim outlookBarItem = CType(e.OriginalSource, RadOutlookBarItem)
            Dim oldPosition = e.OldPosition
            Dim newPosition = e.NewPosition
        End Sub
        '<< radoutlookbar-features-resizing-block_7-xaml

    End Class
End Namespace
