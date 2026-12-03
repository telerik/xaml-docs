Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.TabControl
Imports Telerik.Windows.Controls.TabbedWindow.DragDrop

Namespace WpfApplication.SamplesCS.TabbedWindow
    Public Partial Class KeyProperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private tabbedWindow As RadTabbedWindow = New RadTabbedWindow()

        Private Sub Block5Method()
            ' >> radtabbedwindow-key-properties-block_5-vb
            tabbedWindow.ItemWidth = 120
            tabbedWindow.ItemMinWidth = 80
            ' << radtabbedwindow-key-properties-block_5-vb
        End Sub

        Private Sub Block7Method()
            ' >> radtabbedwindow-key-properties-block_7-vb
            tabbedWindow.DragDropMode = DragDropMode.Reorder
            ' << radtabbedwindow-key-properties-block_7-vb
        End Sub

        Private Sub Block9Method()
            ' >> radtabbedwindow-key-properties-block_9-vb
            tabbedWindow.ScrollMode = TabControlScrollMode.Viewport
            ' << radtabbedwindow-key-properties-block_9-vb
        End Sub

        Private Sub Block11Method()
            ' >> radtabbedwindow-key-properties-block_11-vb
            tabbedWindow.AddButtonVisibility = Visibility.Collapsed
            ' << radtabbedwindow-key-properties-block_11-vb
        End Sub

        Private Sub Block13Method()
            ' >> radtabbedwindow-key-properties-block_13-vb
            tabbedWindow.SelectedItemRemoveBehaviour = SelectedItemRemoveBehaviour.SelectLast
            ' << radtabbedwindow-key-properties-block_13-vb
        End Sub

        Private Sub Block15Method()
            ' >> radtabbedwindow-key-properties-block_15-vb
            tabbedWindow.IsContentPreserved = True
            ' << radtabbedwindow-key-properties-block_15-vb
        End Sub

    End Class
End Namespace
