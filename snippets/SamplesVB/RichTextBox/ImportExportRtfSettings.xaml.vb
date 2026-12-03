Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders
Imports Telerik.Windows.Documents.FormatProviders.Rtf
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportRtfSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureRtfExport()
            ' >> radrichtextbox-import-export-rtf-settings-block_1-vb
            Dim exportSettings As RtfExportSettings = New RtfExportSettings()
            exportSettings.ExportImagesInCompatibilityMode = True
            exportSettings.FieldResultMode = FieldDisplayMode.DisplayName

            Dim rtfFormatProvider As RtfFormatProvider = New RtfFormatProvider()
            rtfFormatProvider.ExportSettings = exportSettings
            ' << radrichtextbox-import-export-rtf-settings-block_1-vb
        End Sub

        Private Sub ConfigureRtfImport()
            ' >> radrichtextbox-import-export-rtf-settings-block_2-vb
            Dim rtfFormatProvider As RtfFormatProvider = TryCast(DocumentFormatProvidersManager.GetProviderByExtension("rtf"), RtfFormatProvider)
            Dim rtfImportSettings As RtfImportSettings = New RtfImportSettings()
            AddHandler rtfImportSettings.FontSubstituting, AddressOf rtfImportSettings_FontSubstituting
            rtfFormatProvider.ImportSettings = rtfImportSettings
        End Sub

        Private Sub rtfImportSettings_FontSubstituting(sender As Object, e As Telerik.Windows.Documents.FormatProviders.FontSubstitutingEventArgs)
            If e.OriginalFontName.Equals("Cambria") Then
                e.SubstitutionFontFamily = New System.Windows.Media.FontFamily("Calibri")
            End If
        End Sub
        ' << radrichtextbox-import-export-rtf-settings-block_2-vb

    End Class
End Namespace
