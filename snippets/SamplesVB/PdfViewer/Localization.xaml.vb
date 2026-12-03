Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Resources

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-localization-block_1-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = RadPdfViewerResources.ResourceManager
}
            ' << radpdfviewer-localization-block_1-vb
        End Sub


        Private Sub Test1()
            ' >> radpdfviewer-localization-block_2-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radpdfviewer-localization-block_2-vb
        End Sub



        ' >> radpdfviewer-localization-block_3-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    '----------------------
                    Case "BusyIndicatorLoading"
                        Return "Loading..."
                    Case "FixedDocumentViewers_BeginningOfDocumentReachedMessage"
                        Return "You have reached the beginning of the document."
                    Case "FixedDocumentViewers_CaseSensitive"
                        Return "Case Sensitive"
                    Case "FixedDocumentViewers_EndOfDocumentReachedMessage"
                        Return "You have reached the end of the document."
                    Case "FixedDocumentViewers_FindDialogHeader"
                        Return "Find"
                    Case "FixedDocumentViewers_FindNext"
                        Return "Find Next"
                    Case "FixedDocumentViewers_FindPrevious"
                        Return "Find Previous"
                    Case "FixedDocumentViewers_Options"
                        Return "Options"
                    Case "FixedDocumentViewers_SearchInTheDocument"
                        Return "Search in the document...dddddd"
                    Case "FixedDocumentViewers_UseRegularExpression"
                        Return "Use Regular Expression"
                    Case "FixedDocumentViewers_WholeWordsOnly"
                        Return "Whole Words Only"
                    Case "FixedDocumentViewers_FitWidth"
                        Return "Fit Width"
                    Case "FixedDocumentViewers_ZoomToPageLevel"
                        Return "Zoom to Page Level"
                        '----------------------
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radpdfviewer-localization-block_3-vb

        Private Class RadPdfViewerResources
            Private Shared _ResourceManager As System.Resources.ResourceManager

            Public Shared Property ResourceManager As ResourceManager
                Get
                    Return _ResourceManager
                End Get
                Friend Set(value As ResourceManager)
                    _ResourceManager = value
                End Set
            End Property
        End Class

    End Class
    ' >> radpdfviewer-localization-block_4-vb
    Public Class CustomLocalizationManager
        Inherits LocalizationManager
        Public Overrides Function GetStringOverride(key As String) As String
            Select Case key
                '----------------------
                Case "FixedDocumentViewers_BeginningOfDocumentReachedMessage"
                    Return MyRadPdfViewerResources.FixedDocumentViewers_BeginningOfDocumentReachedMessage
                    '----------------------
            End Select
            Return MyBase.GetStringOverride(key)
        End Function

        Private Class MyRadPdfViewerResources
            Private Shared _FixedDocumentViewers_BeginningOfDocumentReachedMessage As String

            Public Shared Property FixedDocumentViewers_BeginningOfDocumentReachedMessage As String
                Get
                    Return _FixedDocumentViewers_BeginningOfDocumentReachedMessage
                End Get
                Friend Set(value As String)
                    _FixedDocumentViewers_BeginningOfDocumentReachedMessage = value
                End Set
            End Property
        End Class
    End Class
    ' << radpdfviewer-localization-block_4-vb
End Namespace
