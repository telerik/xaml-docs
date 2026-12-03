Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Media
Imports System

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class HowtoHowtoBindTreemapitemsColors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreemap-howto-howto-bind-treemapitems-colors-block_1-vb
        Public Class ItemInfo
            Public Property Fill As Brush
            Public Property Label As String
            Public Property Value As Double
            Public Property Children As ObservableCollection(Of ItemInfo)

            Public Sub New()

                Children = New ObservableCollection(Of ItemInfo)()
            End Sub
        End Class
        ' << radtreemap-howto-howto-bind-treemapitems-colors-block_1-vb

        ' >> radtreemap-howto-howto-bind-treemapitems-colors-block_2-vb
        Public Class ViewModel
            Private rnd As Random = New Random()
            Public Property Data As ObservableCollection(Of ItemInfo)
            Public Sub New()
                Data = GetData()
            End Sub
            Private Function GetData() As ObservableCollection(Of ItemInfo)
                Dim source = New ObservableCollection(Of ItemInfo)()
                For i = 0 To 1
                    Dim level1Item = New ItemInfo() With {
    .Value = rnd.Next(10, 100),
    .Label = "Level 1 Item - " & i.ToString(),
    .Fill = New SolidColorBrush(Color.FromRgb(rnd.Next(1, 255), rnd.Next(1, 255), rnd.Next(1, 233)))
}

                    For y = 0 To 1
                        Dim level2Item = New ItemInfo() With {
    .Value = rnd.Next(10, 100),
    .Label = "Level 2 Item - " & y.ToString(),
    .Fill = New SolidColorBrush(Color.FromRgb(rnd.Next(1, 255), rnd.Next(1, 255), rnd.Next(1, 233)))
}

                        For k = 0 To 1
                            level2Item.Children.Add(New ItemInfo() With {
    .Value = rnd.Next(10, 100),
    .Label = "Level 3 Item - " & k.ToString(),
    .Fill = New SolidColorBrush(Color.FromRgb(rnd.Next(1, 255), rnd.Next(1, 255), rnd.Next(1, 233)))
})
                        Next
                        level1Item.Children.Add(level2Item)
                    Next
                    source.Add(level1Item)
                Next
                Return source
            End Function
        End Class
        ' << radtreemap-howto-howto-bind-treemapitems-colors-block_2-vb

        ' >> radtreemap-howto-howto-bind-treemapitems-colors-block_4-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub SetDataContext()
                DataContext = New ViewModel()
            End Sub
        End Class
        ' << radtreemap-howto-howto-bind-treemapitems-colors-block_4-vb

    End Class
End Namespace
