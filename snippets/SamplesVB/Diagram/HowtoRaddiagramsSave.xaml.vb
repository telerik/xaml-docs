Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Forms
Imports System.IO

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoRaddiagramsSave
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private Sub LoadButton_Click(sender As Object, e As RoutedEventArgs)

        End Sub

        Private Sub SaveButton_Click(sender As Object, e As RoutedEventArgs)

        End Sub

        Public Partial Class MainWindow
            Inherits Window
            Private diagram As RadDiagram

            ' >> raddiagram-howto-raddiagrams-save-example_2_the_save_and_load_handlers-vb
            Private fileName As String
            Private Sub SaveButton_Click(sender As Object, e As RoutedEventArgs)
                Dim dialog = New SaveFileDialog()
                dialog.Filter = "XML Files|*.xml|All Files|*.*"
                If dialog.ShowDialog() = Forms.DialogResult.OK Then
                    Using stream As Stream = dialog.OpenFile()
                        fileName = dialog.FileName
                        Dim serializationString = diagram.Save()
                        Dim writer = New StreamWriter(stream)
                        writer.Write(serializationString)
                        writer.Flush()
                    End Using
                End If
            End Sub

            Private Sub LoadButton_Click(sender As Object, e As RoutedEventArgs)
                Dim dialog = New OpenFileDialog()
                dialog.Filter = "XML Files|*.xml|All Files|*.*"
                dialog.ShowDialog()
                Using stream As Stream = dialog.OpenFile()
                    Using reader As StreamReader = New StreamReader(stream)
                        Dim serializedString As String = reader.ReadToEnd()
                        diagram.Load(serializedString)
                    End Using
                End Using
            End Sub
            ' << raddiagram-howto-raddiagrams-save-example_2_the_save_and_load_handlers-vb
        End Class





    End Class
End Namespace
