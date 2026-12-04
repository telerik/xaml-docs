Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders.Xaml

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportXamlSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureXamlExport()
            ' >> radrichtextbox-import-export-xaml-settings-block_1-vb
            Dim xamlFormatProvider As XamlFormatProvider = New XamlFormatProvider()
            Dim settings As XamlExportSettings = New XamlExportSettings()
            settings.ImageExportMode = ImageExportMode.UriSource
            xamlFormatProvider.ExportSettings = settings
            ' << radrichtextbox-import-export-xaml-settings-block_1-vb
        End Sub

        Private Sub ConfigureXamlPreprocessing()
            ' >> radrichtextbox-import-export-xaml-settings-block_2-vb

            Dim provider As XamlFormatProvider = New XamlFormatProvider()

            AddHandler provider.ImportSettings.PreProcessingXaml, Sub(s, args) args.SkipXamlValidation = True

            ' << radrichtextbox-import-export-xaml-settings-block_2-vb
        End Sub


        ' >> radrichtextbox-import-export-xaml-settings-block_3-vb
        Private Sub ConfigureImageImport()
            Dim xamlFormatProvider As XamlFormatProvider = New XamlFormatProvider()
            Dim settings As XamlImportSettings = New XamlImportSettings()
            xamlFormatProvider.ImportSettings = settings
            AddHandler settings.ImageImported, AddressOf XamlImportSettings_ImageImported
        End Sub

        Private Sub XamlImportSettings_ImageImported(sender As Object, e As ImageImportedEventArgs)
            Dim img = e.Image
        End Sub
        ' << radrichtextbox-import-export-xaml-settings-block_3-vb
    End Class
End Namespace
