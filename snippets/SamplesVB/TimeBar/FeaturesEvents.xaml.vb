Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.TimeBar
Imports System

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class FeaturesEvents
        Inherits Window
        Private radTimeBar1 As RadTimeBar
        ' >> radtimebar-features-events-block_2-vb
        Public Sub New()
            Me.InitializeComponent()
            AddHandler radTimeBar1.ItemIntervalChanged, New EventHandler(Of DrillEventArgs)(AddressOf radTimeBar1_ItemIntervalChanged)
        End Sub

        Private Sub radTimeBar1_ItemIntervalChanged(sender As Object, e As DrillEventArgs)
            If TypeOf radTimeBar1.CurrentItemInterval Is MonthInterval Then
                radTimeBar1.SelectionStart = New DateTime(2012, 05, 1)
                radTimeBar1.SelectionEnd = New DateTime(2012, 07, 1)
            End If
        End Sub
        ' << radtimebar-features-events-block_2-vb

    End Class
End Namespace
