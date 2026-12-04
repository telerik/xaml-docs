Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesRaddiagramsShortcuts
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AddShortcut()
            ' >> raddiagram-features-raddiagrams-shortcuts-block_2-vb
            Me.diagram.InputBindings.Add(New KeyBinding(DiagramCommands.Layout, Key.L, ModifierKeys.Control))
            ' << raddiagram-features-raddiagrams-shortcuts-block_2-vb
        End Sub
    End Class
End Namespace
