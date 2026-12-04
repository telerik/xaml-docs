Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders.Html

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportHtmlSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub IgnoreHtmlProperties()
            ' >> radrichtextbox-import-export-html-settings-block_1-vb

            Dim htmlExportSettings As HtmlExportSettings = New HtmlExportSettings()
            htmlExportSettings.PropertiesToIgnore("span").Add("color")
            htmlExportSettings.PropertiesToIgnore("span").Add("text-decoration")
            htmlExportSettings.PropertiesToIgnore("span").Add("font-weight")
            htmlExportSettings.PropertiesToIgnore("span").Add("font-style")
            htmlExportSettings.PropertiesToIgnore("span").Add("font-family")
            htmlExportSettings.PropertiesToIgnore("span").Add("font-size")
            htmlExportSettings.PropertiesToIgnore("span").Add("dir")

            htmlExportSettings.PropertiesToIgnore("p").Add("margin-top")
            htmlExportSettings.PropertiesToIgnore("p").Add("margin-bottom")
            htmlExportSettings.PropertiesToIgnore("p").Add("margin-left")
            htmlExportSettings.PropertiesToIgnore("p").Add("margin-right")
            htmlExportSettings.PropertiesToIgnore("p").Add("line-height")
            htmlExportSettings.PropertiesToIgnore("p").Add("text-indent")
            htmlExportSettings.PropertiesToIgnore("p").Add("text-align")
            htmlExportSettings.PropertiesToIgnore("p").Add("direction")

            htmlExportSettings.PropertiesToIgnore("table").Add("border-top")
            htmlExportSettings.PropertiesToIgnore("table").Add("border-bottom")
            htmlExportSettings.PropertiesToIgnore("table").Add("border-left")
            htmlExportSettings.PropertiesToIgnore("table").Add("border-right")
            htmlExportSettings.PropertiesToIgnore("table").Add("table-layout")
            htmlExportSettings.PropertiesToIgnore("table").Add("margin-left")
            htmlExportSettings.PropertiesToIgnore("table").Add("border-spacing")

            htmlExportSettings.PropertiesToIgnore("td").Add("border-top")
            htmlExportSettings.PropertiesToIgnore("td").Add("border-bottom")
            htmlExportSettings.PropertiesToIgnore("td").Add("border-left")
            htmlExportSettings.PropertiesToIgnore("td").Add("border-right")
            htmlExportSettings.PropertiesToIgnore("td").Add("padding")
            htmlExportSettings.PropertiesToIgnore("td").Add("vertical-align")
            ' << radrichtextbox-import-export-html-settings-block_1-vb
        End Sub

        Private Sub ConfigureHtmlExport()
            ' >> radrichtextbox-import-export-html-settings-block_2-vb
            Dim htmlExportSettings As HtmlExportSettings = New HtmlExportSettings()
            htmlExportSettings.ExportBoldAsStrong = True
            htmlExportSettings.SpanExportMode = SpanExportMode.AlwaysExport

            Dim htmlFormatProvider As HtmlFormatProvider = New HtmlFormatProvider()
            htmlFormatProvider.ExportSettings = htmlExportSettings
            ' << radrichtextbox-import-export-html-settings-block_2-vb
        End Sub

        Private Sub ConfigureHtmlImport()
            ' >> radrichtextbox-import-export-html-settings-block_3-vb
            Dim htmlImportSettings As HtmlImportSettings = New HtmlImportSettings()
            htmlImportSettings.UseDefaultStylesheetForFontProperties = True

            Dim htmlFormatProvider As HtmlFormatProvider = New HtmlFormatProvider()
            htmlFormatProvider.ImportSettings = htmlImportSettings
            ' << radrichtextbox-import-export-html-settings-block_3-vb
        End Sub

    End Class
End Namespace
