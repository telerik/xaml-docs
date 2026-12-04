Imports System.Windows
Imports System.Windows.Controls
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.OfficeNavigationBar
    Public Partial Class CustomContent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.OfficeNavigationBar.CustomContentModels
    ' >> radofficenavigationbar-custom-content-block_3-vb
    Public Class ItemModel
        Public Property Name As String
        Public Property GlyphString As String
    End Class
    ' << radofficenavigationbar-custom-content-block_3-vb

    ' >> radofficenavigationbar-custom-content-block_4-vb
    Public Class ItemsViewModel
        Public Sub New()
            ItemModels = New ObservableCollection(Of ItemModel) From {
    New ItemModel() With {
        .Name = "Mail",
        .GlyphString = "xe809"
    },
    New ItemModel() With {
        .Name = "Calendar",
        .GlyphString = "No glyph"
    }
}
        End Sub

        Public Property ItemModels As ObservableCollection(Of ItemModel)
    End Class
    ' << radofficenavigationbar-custom-content-block_4-vb

    ' >> radofficenavigationbar-custom-content-block_5-vb
    Public Class GlyphContentTemplateSelector
        Inherits DataTemplateSelector
        Public Property GlyphDataTemplate As DataTemplate
        Public Property DefaultDataTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim itemModel = CType(item, ItemModel)

            If Equals(itemModel.GlyphString, "No glyph") Then
                Return DefaultDataTemplate
            End If

            Return GlyphDataTemplate
        End Function
    End Class
    ' << radofficenavigationbar-custom-content-block_5-vb
End Namespace
