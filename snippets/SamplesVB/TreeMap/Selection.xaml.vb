Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class Selection
        Inherits Window
        Private treeMap As RadTreeMap

        Public Sub New()
            Me.InitializeComponent()
            ' >> radtreemap-selection-block_3-vb
            treeMap.IsSelectionEnabled = True
            ' << radtreemap-selection-block_3-vb

            ' >> radtreemap-selection-block_6-vb
            treeMap.SelectionMode = Controls.SelectionMode.Extended
            ' << radtreemap-selection-block_6-vb
        End Sub



    End Class
End Namespace
