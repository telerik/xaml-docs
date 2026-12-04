Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class PopulatingWithDataDeclaratively
        Inherits Window
        Private hostPanel As Grid
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcombobox-populating-with-data-declaratively-block_2-vb
            Dim comboBox = New RadComboBox()
            comboBox.Items.Add(New RadComboBoxItem() With {
                .Content = "Alapattah"
            })
            comboBox.Items.Add(New RadComboBoxItem() With {
                .Content = "Homestead"
            })
            comboBox.Items.Add(New RadComboBoxItem() With {
                .Content = "Medley"
            })
            comboBox.Items.Add(New RadComboBoxItem() With {
                .Content = "Kendall"
            })
            comboBox.Items.Add(New RadComboBoxItem() With {
                .Content = "Pinecrest"
            })

            hostPanel.Children.Add(comboBox)
            ' << radcombobox-populating-with-data-declaratively-block_2-vb
        End Sub


    End Class
End Namespace
