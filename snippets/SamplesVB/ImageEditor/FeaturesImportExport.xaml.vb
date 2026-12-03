Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Forms
Imports Telerik.Windows.Media.Imaging.FormatProviders
Imports System.Text
Imports System.IO
Imports System.Collections.Generic
Imports Telerik.Windows.Media.Imaging

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class FeaturesImportExport
        Inherits Window
        Private imageEditor As RadImageEditor
        Private imageEditorUI As RadImageEditorUI
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-features-import-export-commit_a_change-vb
            imageEditorUI.ImageEditor.CommitTool()
            ' << radimageeditor-features-import-export-commit_a_change-vb

            ' >> radimageeditor-features-import-export-registering_a_format_provider-vb
            Call ImageFormatProviderManager.RegisterFormatProvider(New Jpeg2000FormatProvider())
            ' << radimageeditor-features-import-export-registering_a_format_provider-vb

            Dim formatProvider As Jpeg2000FormatProvider = New Jpeg2000FormatProvider()
            Dim stream As Stream = New FileStream("asd", FileMode.Open)
            ' >> radimageeditor-features-import-export-load_an_image-vb
            imageEditor.Image = formatProvider.Import(stream)
            ' << radimageeditor-features-import-export-load_an_image-vb
        End Sub
        Friend Class Jpeg2000FormatProvider
            Implements IImageFormatProvider
            Public ReadOnly Property FilesDescription As String Implements IImageFormatProvider.FilesDescription
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property SupportedExtensions As IEnumerable(Of String) Implements IImageFormatProvider.SupportedExtensions
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property CanImport As Boolean Implements IImageFormatProvider.CanImport
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property CanExport As Boolean Implements IImageFormatProvider.CanExport
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public Sub Export(image As RadBitmap, stream As Stream) Implements IImageFormatProvider.Export
                Throw New NotImplementedException()
            End Sub

            Public Function Export(image As RadBitmap) As Byte() Implements IImageFormatProvider.Export
                Throw New NotImplementedException()
            End Function

            Public Function Import(stream As Stream) As RadBitmap Implements IImageFormatProvider.Import
                Throw New NotImplementedException()
            End Function

            Public Function Import(bytes As Byte()) As RadBitmap Implements IImageFormatProvider.Import
                Throw New NotImplementedException()
            End Function

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal throw statements")>
                Shared Function __Throw(Of T)(ByVal e As Exception) As T
                    Throw e
                End Function
            End Class
        End Class


        ' >> radimageeditor-features-import-export-load_an_image_through_the_openfiledialog-vb
        Private Sub AddImageInEditor()
            Dim ofd As OpenFileDialog = New OpenFileDialog()
            ofd.Filter = "PNG Images (*.png)|*.png|JPEG Images (*.jpg,*.jpeg)|*.jpg;*.jpeg|All images|*.*"
            ofd.FilterIndex = 3
            If ofd.ShowDialog() = Forms.DialogResult.Yes Then
                Dim extension As String = Path.GetExtension(ofd.SafeFileName).ToLower()
                Dim stream As Stream = ofd.OpenFile()
                Dim formatProvider = ImageFormatProviderManager.GetFormatProviderByExtension(extension)
                If formatProvider Is Nothing Then
                    Dim sb As StringBuilder = New StringBuilder()
                    sb.Append("Unable to find format provider for extension: ").Append(extension).Append(" .")
                    Return
                Else
                    imageEditor.Image = formatProvider.Import(stream)
                End If
            End If
        End Sub
        ' << radimageeditor-features-import-export-load_an_image_through_the_openfiledialog-vb

        ' >> radimageeditor-features-import-export-save_an_image_through_the_savefiledialog-vb
        Private Sub ExportImageInEditor()
            Dim sfd As SaveFileDialog = New SaveFileDialog()
            sfd.Filter = "PNG Images (*.png)|*.png|BMP Images (*.bmp)|*.bmp;*|All images|*.*"
            sfd.FilterIndex = 3
            If sfd.ShowDialog() = Forms.DialogResult.Yes Then
                Dim extension As String = Path.GetExtension(sfd.FileName).ToLower()
                Dim stream As Stream = sfd.OpenFile()
                Dim formatProvider = ImageFormatProviderManager.GetFormatProviderByExtension(extension)
                If formatProvider Is Nothing Then
                    Dim sb As StringBuilder = New StringBuilder()
                    sb.Append("Unable to find format provider for extension: ").Append(extension).Append(" .")
                    Return
                Else
                    Using stream
                        formatProvider.Export(imageEditorUI.ImageEditor.Image, stream)
                    End Using
                End If
            End If
        End Sub
        ' << radimageeditor-features-import-export-save_an_image_through_the_savefiledialog-vb


    End Class
End Namespace
