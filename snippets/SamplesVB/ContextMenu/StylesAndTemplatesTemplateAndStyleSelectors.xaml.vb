Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Partial Class StylesAndTemplatesTemplateAndStyleSelectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class MenuItem
        Public Property Text As String
    End Class

    ' >> radcontextmenu-styles-and-templates-template-and-style-selectors-define_the_itemtemplateselector-vb
    Public Class MyTemplateSelector
        Inherits DataTemplateSelector
        Public Property CutTemplate As DataTemplate
        Public Property DefaultTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If Equals(item.ToString(), "Cut") Then
                Return CutTemplate
            End If
            Return DefaultTemplate
        End Function
    End Class
    ' << radcontextmenu-styles-and-templates-template-and-style-selectors-define_the_itemtemplateselector-vb

    ' >> radcontextmenu-styles-and-templates-template-and-style-selectors-example_3_define_the_itemcontainerstyleselector-vb
    Public Class MyStyleSelector
        Inherits StyleSelector
        Public Property CutStyle As Style
        Public Property DefaultStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim menuItem = TryCast(item, MenuItem)
            If Equals(menuItem.Text, "Cut") Then
                Return CutStyle
            End If
            Return DefaultStyle
        End Function
    End Class
    ' << radcontextmenu-styles-and-templates-template-and-style-selectors-example_3_define_the_itemcontainerstyleselector-vb
End Namespace
