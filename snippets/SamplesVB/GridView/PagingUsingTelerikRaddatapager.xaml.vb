Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PagingUsingTelerikRaddatapager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-paging-using-telerik-raddatapager-block_2-vb
            Dim data As IEnumerable = New List(Of Integer)() From {
                1,
                2,
                3
            }
            Dim radDataPager As RadDataPager = New RadDataPager()
            radDataPager.Source = data
            ' << radgridview-paging-using-telerik-raddatapager-block_2-vb
        End Sub
    End Class
End Namespace
