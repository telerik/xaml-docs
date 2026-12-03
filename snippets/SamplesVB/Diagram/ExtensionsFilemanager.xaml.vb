Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ExtensionsFilemanager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class MainWindow
            Inherits Window
            Private diagram As RadDiagram
            ' >> raddiagram-extensions-filemanager-example_2_specify_filemanager_and_save_load_the_raddiagram-vb
            Private fileManager As FileManager
            Public Sub New()
                fileManager = New FileManager(diagram)
                fileManager.CurrentFile = "C:\Temp"
            End Sub

            Private Sub Load_Click(sender As Object, e As RoutedEventArgs)
                fileManager.LoadFromFile(FileLocation.Disk)
            End Sub

            Private Sub Save_Click(sender As Object, e As RoutedEventArgs)
                fileManager.SaveToFile(FileLocation.Disk)
            End Sub
        End Class
        ' << raddiagram-extensions-filemanager-example_2_specify_filemanager_and_save_load_the_raddiagram-vb
        Private Sub Load_Click(sender As Object, e As RoutedEventArgs)

        End Sub

        Private Sub Save_Click(sender As Object, e As RoutedEventArgs)

        End Sub
    End Class
End Namespace
