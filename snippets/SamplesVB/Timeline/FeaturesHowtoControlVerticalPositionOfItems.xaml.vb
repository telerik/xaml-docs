Imports System.Windows
Imports System
' >> radtimeline-features-howto-control-vertical-position-of-items-block_5-vb
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.Timeline

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesHowtoControlVerticalPositionOfItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline

    Public Class TimelineData
        Public Property [Date] As Date
        Public Property Time As TimeSpan
        Public Property RowIndex As Integer
    End Class

    Public Class NewLineRowIndexGenerator
        Implements IItemRowIndexGenerator
        Public Sub GenerateRowIndexes(dataItems As List(Of TimelineRowItem)) Implements IItemRowIndexGenerator.GenerateRowIndexes
            For Each item In dataItems
                item.RowIndex = TryCast(item.DataItem, TimelineData).RowIndex
            Next
        End Sub
    End Class
    ' << radtimeline-features-howto-control-vertical-position-of-items-block_5-vb
End Namespace
