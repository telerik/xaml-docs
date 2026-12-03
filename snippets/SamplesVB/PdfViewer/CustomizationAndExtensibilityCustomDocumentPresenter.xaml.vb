Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Fixed.Layout
Imports System.Collections.Generic
Imports Telerik.Windows.Documents.UI
Imports Telerik.Windows.Documents.Fixed.UI.PointerHandlers
Imports Telerik.Documents.Fixed.Model
Imports System
Imports Telerik.Windows.Documents.Fixed
Imports Telerik.Documents.Fixed.Model.Navigation
Imports System.Runtime.InteropServices

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class CustomizationAndExtensibilityCustomDocumentPresenter
        Inherits Window
        Private pdfViewer As RadPdfViewer

        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-customization-and-extensibility-custom-document-presenter-block_3-vb
            pdfViewer.RegisterPresenter("CustomPresenterName", New CustomSinglePagePresenter())
            ' << radpdfviewer-customization-and-extensibility-custom-document-presenter-block_3-vb
        End Sub

        ' >> radpdfviewer-customization-and-extensibility-custom-document-presenter-block_1-vb
        Public Class SinglePageInfo
            Inherits FixedPageLayoutInfo
            Public Sub New(page As RadFixedPage, positionInView As Rect)
                MyBase.New(page, positionInView)
                '...
            End Sub
        End Class
        ' << radpdfviewer-customization-and-extensibility-custom-document-presenter-block_1-vb

        ' >> radpdfviewer-customization-and-extensibility-custom-document-presenter-block_2-vb
        Public Class SinglePageLayoutManager
            Inherits PagesLayoutManagerBase
            Private visiblePage As SinglePageInfo
            Private ReadOnly pageLayoutInfos As List(Of SinglePageInfo)

            Public Sub New(presenter As IFixedDocumentPresenter)
                MyBase.New(presenter)
                pageLayoutInfos = New List(Of SinglePageInfo)()
            End Sub

            Protected Overrides Function GetPagesLayoutInfos() As List(Of FixedPageLayoutInfo)
                Dim result As List(Of FixedPageLayoutInfo) = New List(Of FixedPageLayoutInfo)()
                For Each info In pageLayoutInfos
                    result.Add(info)
                Next

                Return result
            End Function

            Public Overrides Sub Release()
                ' Release pageLayoutInfos here.
            End Sub

            Public Overrides Sub UpdateLayout(viewportSize As Size)
                ' Update pageLayoutInfos here.
            End Sub
        End Class
        ' << radpdfviewer-customization-and-extensibility-custom-document-presenter-block_2-vb

        Public Class CustomSinglePagePresenter
            Implements IFixedDocumentPresenter
            Public ReadOnly Property Owner As IFixedDocumentViewer Implements IFixedDocumentPresenter.Owner
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property PointerHandlersController As PointerHandlersController Implements IFixedDocumentPresenter.PointerHandlersController
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property CurrentPage As RadFixedPage Implements IFixedDocumentPresenter.CurrentPage
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public Event CurrentPageChanged As EventHandler(Of CurrentPageChangedEventArgs) Implements IFixedDocumentPresenter.CurrentPageChanged

            Public Function GetLocationFromViewPoint(viewPoint As Point, <Out> ByRef page As RadFixedPage, <Out> ByRef location As Point) As Boolean Implements IFixedDocumentPresenter.GetLocationFromViewPoint
                Throw New NotImplementedException()
            End Function

            Public Function GetViewPointFromLocation(page As RadFixedPage, location As Point, <Out> ByRef viewPoint As Point) As Boolean Implements IFixedDocumentPresenter.GetViewPointFromLocation
                Throw New NotImplementedException()
            End Function

            Public Sub GoToDestination(destination As Destination) Implements IFixedDocumentPresenter.GoToDestination
                Throw New NotImplementedException()
            End Sub

            Public Sub GoToPage(pageNo As Integer) Implements IFixedDocumentPresenter.GoToPage
                Throw New NotImplementedException()
            End Sub

            Public Sub HideSelectionMarkers() Implements IFixedDocumentPresenter.HideSelectionMarkers
                Throw New NotImplementedException()
            End Sub

            Public Sub Initialize(owner As IFixedDocumentViewer) Implements IFixedDocumentPresenter.Initialize
                Throw New NotImplementedException()
            End Sub

            Public Sub Initialize(owner As IFixedDocumentViewer, presenter As IFixedDocumentPresenter) Implements IFixedDocumentPresenter.Initialize
                Throw New NotImplementedException()
            End Sub

            Public Sub InvalidateArrange() Implements IFixedDocumentPresenter.InvalidateArrange
                Throw New NotImplementedException()
            End Sub

            Public Sub InvalidateMeasure() Implements IFixedDocumentPresenter.InvalidateMeasure
                Throw New NotImplementedException()
            End Sub

            Public Sub PageDown() Implements IFixedDocumentPresenter.PageDown
                Throw New NotImplementedException()
            End Sub

            Public Sub PageUp() Implements IFixedDocumentPresenter.PageUp
                Throw New NotImplementedException()
            End Sub

            Public Sub Release() Implements IFixedDocumentPresenter.Release
                Throw New NotImplementedException()
            End Sub

            Public Sub ShowSelectionMarkers() Implements IFixedDocumentPresenter.ShowSelectionMarkers
                Throw New NotImplementedException()
            End Sub

            Public Sub UpdatePresenterLayout() Implements IFixedDocumentPresenter.UpdatePresenterLayout
                Throw New NotImplementedException()
            End Sub

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal throw statements")>
                Shared Function __Throw(Of T)(ByVal e As Exception) As T
                    Throw e
                End Function
            End Class
        End Class
    End Class
End Namespace
