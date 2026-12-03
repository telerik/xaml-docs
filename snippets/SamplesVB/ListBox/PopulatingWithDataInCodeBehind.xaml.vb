Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class PopulatingWithDataInCodeBehind
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radlistbox-populating-with-data-in-code-behind-block_2-vb


            Dim item1 = New RadListBoxItem() With {
                .Content = "Australia"
            }
            Me.radListBox.Items.Add(item1)
            Dim item2 = New RadListBoxItem() With {
                .Content = "Brazil"
            }
            Me.radListBox.Items.Add(item2)

            ' << radlistbox-populating-with-data-in-code-behind-block_2-vb
        End Sub



        ' >> radlistbox-populating-with-data-in-code-behind-block_3-vb
        Private Sub RemoveFirstItem()
            Me.radListBox.Items.Remove(Me.radListBox.Items(0))
        End Sub
        ' << radlistbox-populating-with-data-in-code-behind-block_3-vb

    End Class
End Namespace
