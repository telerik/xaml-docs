Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ItemsManipulationRaddiagramsFeaturesDelete
        Inherits Window
        Private diagram As RadDiagram
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-items-manipulation-raddiagrams-features-delete-block_1-vb
            diagram.Items.RemoveAt(3)
            diagram.Items.Remove(diagram.SelectedItems)
            ' << raddiagram-items-manipulation-raddiagrams-features-delete-block_1-vb
        End Sub


    End Class
End Namespace
