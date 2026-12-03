Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.MultiColumnComboBox
    Public Partial Class FeaturesSearchAsYouType
        Inherits Window
        Private radMultiColumnComboBox As RadMultiColumnComboBox
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmulticolumncombobox-features-search-as-you-type-block_2-vb
            radMultiColumnComboBox.SearchStateManager.HighlightMatches = False
            ' << radmulticolumncombobox-features-search-as-you-type-block_2-vb
        End Sub



    End Class
End Namespace
