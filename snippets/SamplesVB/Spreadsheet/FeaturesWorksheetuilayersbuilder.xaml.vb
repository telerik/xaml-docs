Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Spreadsheet
Imports Telerik.Windows.Controls.Spreadsheet.Layers
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets.Layers
Imports Telerik.Documents.Spreadsheet.Layout
Imports Telerik.Documents.Spreadsheet.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesWorksheetuilayersbuilder
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Private NotInheritable Class Constants
            Public Const ButtonColumnIndex As Integer = 0
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-features-worksheetuilayersbuilder-block_1-vb
        Public Class CustomCellEditUILayer
            Inherits WorksheetUILayerBase
#Region "Constants"

            Public Const CustomCellEditUILayerName As String = "CustomCellButtonUILayer"

#End Region


#Region "Properties"

            Public Overrides ReadOnly Property Name As String
                Get
                    Return CustomCellEditUILayerName
                End Get
            End Property

#End Region


#Region "Constructors"

            Public Sub New(sheet As RadSpreadsheet)
                ContainerManager.UILayerContainer.IsHitTestVisible = True
            End Sub

#End Region


#Region "Methods"

            Private Sub CalculateCellEditorSize(button As RadButton, activeCellBox As CellLayoutBox)
                If activeCellBox Is Nothing Then
                    Return
                End If

                If button IsNot Nothing Then
                    button.Width = activeCellBox.Width
                    button.Height = activeCellBox.Height

                    Canvas.SetLeft(button, activeCellBox.Left)
                    Canvas.SetTop(button, activeCellBox.Top)
                End If
            End Sub

            Public Overrides Sub UpdateUIOverride(updateContext As WorksheetUIUpdateContextBase)
                Clear()

                Dim worksheetUIUpdateContext As WorksheetUIUpdateContext = TryCast(updateContext, WorksheetUIUpdateContext)

                If worksheetUIUpdateContext Is Nothing OrElse Not worksheetUIUpdateContext.WorksheetEditor.Selection.IsCellSelection Then
                    Return
                End If

                Dim viewport = updateContext.SheetViewport

                For paneIndex = 0 To viewport.ViewportPanesCount - 1
                    Dim pane = viewport.ViewportPanes(paneIndex)
                    Dim visibleRange = pane.VisibleRange

                    For i = visibleRange.FromIndex.RowIndex To visibleRange.ToIndex.RowIndex
                        Dim cellIndex As CellIndex = New CellIndex(i, Constants.ButtonColumnIndex)
                        If Worksheet.UsedCellRange.Contains(cellIndex) Then
                            Dim button = GetElementFromPool(Of RadButton)(pane.ViewportPaneType)
                            button.Content = "Show age"
                            AddHandler button.Click, AddressOf Button_Click
                            button.Tag = cellIndex

                            CalculateCellEditorSize(button, updateContext.GetVisibleCellBox(cellIndex))
                        End If
                    Next
                Next
            End Sub

            Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
                Dim cellIndex As CellIndex = TryCast(TryCast(sender, Button).Tag, CellIndex)
                Dim cellValue As ICellValue = Owner.Worksheet.Cells(cellIndex).GetValue().Value
                MessageBox.Show("Age: " & cellValue.RawValue)
            End Sub

            Protected Overrides Sub TranslateAndScale(updateContext As UIUpdateContext)
                Dim scaleTransform As ScaleTransform = New ScaleTransform With {
    .ScaleX = updateContext.ScaleFactor.Width,
    .ScaleY = updateContext.ScaleFactor.Height
}

                ContainerManager.SetRenderTransform(updateContext, scaleTransform)
            End Sub

            Protected Overrides Sub ResetPooledElementProperties(element As Object)
                Dim button As RadButton = TryCast(element, RadButton)
                If button IsNot Nothing Then
                    RemoveHandler button.Click, AddressOf Button_Click
                    button.Tag = Nothing
                End If
            End Sub

#End Region
        End Class
        ' << radspreadsheet-features-worksheetuilayersbuilder-block_1-vb

        ' >> radspreadsheet-features-worksheetuilayersbuilder-block_2-vb
        Public Class CustomLayersBuilder
            Inherits WorksheetUILayersBuilder
            Private ReadOnly radSpreadsheetField As RadSpreadsheet
            Private cellEditorLayer As CustomCellEditUILayer

            Public Sub New(radSpreadsheet As RadSpreadsheet)
                radSpreadsheetField = radSpreadsheet
            End Sub

            Public Overrides Sub BuildUILayers(uiLayers As UILayerStack(Of WorksheetUILayerBase))
                cellEditorLayer = New CustomCellEditUILayer(radSpreadsheetField)
                MyBase.BuildUILayers(uiLayers)
                uiLayers.Remove(cellEditorLayer)
                uiLayers.AddLast(cellEditorLayer)
            End Sub

            Public ReadOnly Property RadSpreadsheet As RadSpreadsheet
                Get
                    Return radSpreadsheetField
                End Get
            End Property
        End Class
        ' << radspreadsheet-features-worksheetuilayersbuilder-block_2-vb

        Private Sub Block3Method()
            ' >> radspreadsheet-features-worksheetuilayersbuilder-block_3-vb
            radSpreadsheet.WorksheetUILayersBuilder = New CustomLayersBuilder(radSpreadsheet)
            ' << radspreadsheet-features-worksheetuilayersbuilder-block_3-vb
        End Sub
    End Class
End Namespace
