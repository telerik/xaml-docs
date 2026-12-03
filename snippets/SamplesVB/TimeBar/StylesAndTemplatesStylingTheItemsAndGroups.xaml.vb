Imports System
Imports System.Collections.Generic
Imports System.Windows

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class StylesAndTemplatesStylingTheItemsAndGroups
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
            ' >> radtimebar-styles-and-templates-styling-the-items-and-groups-block_3-vb
            Dim r As Random = New Random()
            Dim data As List(Of Integer) = New List(Of Integer)()
            Dim currentDate = Date.Today

            While currentDate < Date.Today.AddDays(100)
                data.Add(r.Next(0, 60))
                currentDate = currentDate.AddDays(1)
            End While
            Me.sparkline.ItemsSource = data
            ' << radtimebar-styles-and-templates-styling-the-items-and-groups-block_3-vb
        End Sub



    End Class
End Namespace
