Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.RichTextBoxUI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class UiForApplyingRichTextFormattingFeaturesSelectionMiniToolbar
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureMiniToolbar()
            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-selection-mini-toolbar-block_1-vb

            Dim miniToolbar = TryCast(radRichTextBox.SelectionMiniToolBar, SelectionMiniToolBar)
            miniToolbar.IsTransparencyEnabled = False

            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-selection-mini-toolbar-block_1-vb
        End Sub

    End Class
End Namespace
