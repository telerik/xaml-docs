Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class FeaturesSelection
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
            ' >> radlistbox-features-selection-block_1-vb
            Dim selectedItem = TryCast(Me.radListBox.SelectedItem, RadListBoxItem)
            ' << radlistbox-features-selection-block_1-vb

            ' >> radlistbox-features-selection-block_2-vb
            Dim customer = TryCast(Me.radListBox.SelectedItem, Customer)
            ' << radlistbox-features-selection-block_2-vb
            ' >> radlistbox-features-selection-block_6-vb
            Dim selection As IList = Me.radListBox.SelectedItems
            ' << radlistbox-features-selection-block_6-vb
        End Sub



        ' >> radlistbox-features-selection-block_3-vb
        Public Class Customer
            Public Property Name As String
            Public Property City As String
        End Class
        ' << radlistbox-features-selection-block_3-vb



    End Class
End Namespace
