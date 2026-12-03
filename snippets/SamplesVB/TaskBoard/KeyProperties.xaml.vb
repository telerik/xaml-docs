Imports System.Windows

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class KeyProperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtaskboard-key-properties-block_3-vb
            Me.taskBoard.ColumnWidth = 300
            Me.taskBoard.CollapsedColumnWidth = 42
            ' << radtaskboard-key-properties-block_3-vb

            ' >> radtaskboard-key-properties-block_4-vb
            Me.taskBoard.ColumnHeaderHeight = 40
            ' << radtaskboard-key-properties-block_4-vb

            ' >> radtaskboard-key-properties-block_6-vb
            Me.taskBoard.ColumnOffset = 10
            ' << radtaskboard-key-properties-block_6-vb
        End Sub



    End Class
End Namespace
