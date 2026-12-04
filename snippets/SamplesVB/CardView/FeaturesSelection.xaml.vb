Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcardview-features-selection-example_1_setting_selecteditem_in_code-vb
            Dim itemsSource = CType(Me.cardView.ItemsSource, ObservableCollection(Of MyDataItem))
            Dim firstItem = itemsSource(0)
            Me.cardView.SelectedItem = firstItem
            ' << radcardview-features-selection-example_1_setting_selecteditem_in_code-vb
        End Sub


    End Class
End Namespace
