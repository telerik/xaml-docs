Imports Telerik.Windows.Controls
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DataPager
    Public Partial Class FeaturesUnboundMode
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub radDataPager_PageIndexChanged(sender As Object, e As PageIndexChangedEventArgs)
        End Sub

        Public Partial Class UnboundModeSample
            Private Shared Sub InitializeComponent()
            End Sub
            Private radDataPager As RadDataPager
            Private listBox As RadListBox
        End Class

        ' >> raddatapager-features-unbound-mode-block_2-vb

        Public Partial Class UnboundModeSample
            Inherits UserControl
            Private data As List(Of Integer)
            Public Sub New()
                Call InitializeComponent()
                data = Enumerable.Range(0, 100).ToList()
                radDataPager.ItemCount = data.Count
                listBox.ItemsSource = data.Take(radDataPager.PageSize).ToList()
            End Sub
            Private Sub radDataPager_PageIndexChanged(sender As Object, e As PageIndexChangedEventArgs)
                If data IsNot Nothing Then
                    listBox.ItemsSource = data.Skip(e.NewPageIndex * radDataPager.PageSize).Take(radDataPager.PageSize).ToList()
                End If
            End Sub
        End Class
        ' << raddatapager-features-unbound-mode-block_2-vb
    End Class
End Namespace
