Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radcombobox-features-selection-block_1-vb
            Dim selectedItem As RadComboBoxItem = TryCast(Me.radComboBox.SelectedItem, RadComboBoxItem)
            ' << radcombobox-features-selection-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> radcombobox-features-selection-block_2-vb
            Dim agency As Agency = TryCast(Me.radComboBox.SelectedItem, Agency)
            ' << radcombobox-features-selection-block_2-vb
        End Sub

        ' >> radcombobox-features-selection-block_3-vb
        Public Class Agency
            Public Property Name As String
            Public Property Phone As String
        End Class
        ' << radcombobox-features-selection-block_3-vb

        Private Sub Block6Method()
            ' >> radcombobox-features-selection-block_6-vb
            Dim text As String = Me.radComboBox.Text
            ' << radcombobox-features-selection-block_6-vb
        End Sub
    End Class
End Namespace
