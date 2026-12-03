Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesCustomDataprovider
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-custom-dataprovider-block_2-vb
        Public Class CustomDataProvider
            Inherits DataProvider
            Public Sub New(source As IEnumerable)
                MyBase.New(source)
            End Sub
        End Class
        ' << radvirtualgrid-features-custom-dataprovider-block_2-vb

        Private Sub Block3()
            ' >> radvirtualgrid-features-custom-dataprovider-block_4-vb
            VirtualGrid.DataProvider = New CustomDataProvider(Club.GetClubs())
            ' << radvirtualgrid-features-custom-dataprovider-block_4-vb
        End Sub

    End Class
End Namespace
