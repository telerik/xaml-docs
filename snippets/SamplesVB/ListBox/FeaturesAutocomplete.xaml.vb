Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class FeaturesAutocomplete
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block3()
            ' >> radlistbox-features-autocomplete-block_3-vb
            Me.radListBox.IsTextSearchEnabled = False
            ' << radlistbox-features-autocomplete-block_3-vb
        End Sub

        Private Sub Block4()
            ' >> radlistbox-features-autocomplete-block_4-vb
            Primitives.AutocompleteBehavior.AutoCompleteTimeout = TimeSpan.FromSeconds(2)
            ' << radlistbox-features-autocomplete-block_4-vb
        End Sub

    End Class
End Namespace
