Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Controls
Imports System.Windows.Documents
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.GanttView

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesExportingsupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radganttview-features-exportingsupport-block_1-vb
        Public Class GanttPaginator
            Inherits DocumentPaginator
            Private exportImages As IList(Of BitmapSource)

            Public Sub New(exportImages As IEnumerable(Of BitmapSource))
                Me.exportImages = exportImages.ToList()
            End Sub

            Public Overrides Function GetPage(pageNumber As Integer) As DocumentPage
                Dim bitmap = exportImages(pageNumber)
                Dim imageSize = New Size(bitmap.Width, bitmap.Height)
                Dim image = New Image With {
                    .Source = bitmap
                }
                image.Measure(imageSize)
                image.Arrange(New Rect(imageSize))
                image.UpdateLayout()
                Return New DocumentPage(image)
            End Function

            Public Overrides ReadOnly Property IsPageCountValid As Boolean
                Get
                    Return True
                End Get
            End Property

            Public Overrides ReadOnly Property PageCount As Integer
                Get
                    Return exportImages.Count()
                End Get
            End Property

            Public Overrides Property PageSize As Size
                Get
                    Return New Size(796.8, 1123.2)
                End Get
                Set(value As Size)
                    Throw New NotImplementedException()
                End Set
            End Property

            Public Overrides ReadOnly Property Source As IDocumentPaginatorSource
                Get
                    Return Nothing
                End Get
            End Property
        End Class
        ' << radganttview-features-exportingsupport-block_1-vb

        ' >> radganttview-features-exportingsupport-block_2-vb
        Public NotInheritable Class PrintingService
            Public Shared Sub Print(ganttView As RadGanttView)
                Dim printDialog = New PrintDialog()
                If printDialog.ShowDialog() = True Then
                    Dim exportImages = Enumerable.Empty(Of BitmapSource)()
                    Dim printingSettings = New ImageExportSettings(New Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight), True, GanttArea.AllAreas)
                    Using export = ganttView.ExportingService.BeginExporting(printingSettings)
                        exportImages = export.ImageInfos.ToList().[Select](Function(info) info.Export())
                    End Using

                    Dim paginator = New GanttPaginator(exportImages)
                    printDialog.PrintDocument(paginator, "Print demo")
                End If
            End Sub
        End Class
        ' << radganttview-features-exportingsupport-block_2-vb

        ' >> radganttview-features-exportingsupport-block_4-vb
        Private Sub PrintButtonClick(sender As Object, e As RoutedEventArgs)
            PrintingService.Print(Me.GanttView)
        End Sub
        ' << radganttview-features-exportingsupport-block_4-vb
    End Class
End Namespace
