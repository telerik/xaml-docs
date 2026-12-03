Imports System.Windows
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class HowToHowtoCustomizeItemsKeepVisualStates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtimeline-how-to-howto-customize-items-keep-visual-states-block_1-vb
        Public Class ItemModel
            Public Property Start As Date
            Public Property Duration As TimeSpan
            Public Property Title As String
        End Class
        ' << radtimeline-how-to-howto-customize-items-keep-visual-states-block_1-vb

        ' >> radtimeline-how-to-howto-customize-items-keep-visual-states-block_2-vb
        Public Sub SetDataSource()
            Dim startDate = New DateTime(2019, 6, 5)
            Dim source = New ObservableCollection(Of ItemModel)()
            source.Add(New ItemModel() With {
                .Title = "Item 1",
                .Start = startDate.AddDays(3),
                .Duration = TimeSpan.FromDays(5)
            })
            source.Add(New ItemModel() With {
                .Title = "Item 2",
                .Start = startDate.AddDays(14),
                .Duration = TimeSpan.FromDays(3)
            })
            source.Add(New ItemModel() With {
                .Title = "Instant Item",
                .Start = startDate.AddDays(23)
            })
            Me.timeline.ItemsSource = source
        End Sub
        ' << radtimeline-how-to-howto-customize-items-keep-visual-states-block_2-vb
    End Class
End Namespace
