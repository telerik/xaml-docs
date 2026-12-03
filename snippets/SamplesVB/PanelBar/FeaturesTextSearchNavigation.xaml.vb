Imports System
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PanelBar
    Public Partial Class FeaturesTextSearchNavigation
        Inherits Window
        ' >> radpanelbar-features-text-search-navigation-block_3-xaml
        Public Sub New()
            TextSearch.AutoCompleteTimeout = New TimeSpan(1500)
            Me.InitializeComponent()
        End Sub
        '<< radpanelbar-features-text-search-navigation-block_3-xaml

    End Class
End Namespace
