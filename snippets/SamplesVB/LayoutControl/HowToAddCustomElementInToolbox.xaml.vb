Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.LayoutControl

Namespace WpfApplication.SamplesCS.LayoutControl
    Public Partial Class HowToAddCustomElementInToolbox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Public Sub AddCustomElements()
            ' >> radlayoutcontrol-how-to-add-custom-element-in-toolbox-example_2_creat_item_proxies_and_add_them_in_the_newitems_collection-vb
            Dim buttonToolBoxProxy As LayoutControlHierarchicalNodeProxy = New LayoutControlHierarchicalNodeProxy()
            buttonToolBoxProxy.Header = "Button"
            buttonToolBoxProxy.OriginalItemType = GetType(Button)
            buttonToolBoxProxy.OriginalItem = New Button() With {
                .Content = "Button"
            }

            Dim textBoxToolBoxProxy As LayoutControlHierarchicalNodeProxy = New LayoutControlHierarchicalNodeProxy()
            textBoxToolBoxProxy.Header = "TextBox"
            textBoxToolBoxProxy.OriginalItemType = GetType(TextBox)
            textBoxToolBoxProxy.OriginalItem = New TextBox() With {
                .Text = "Your input.."
            }

            Me.toolBoxView.NewItems.Add(buttonToolBoxProxy)
            Me.toolBoxView.NewItems.Add(textBoxToolBoxProxy)
            ' << radlayoutcontrol-how-to-add-custom-element-in-toolbox-example_2_creat_item_proxies_and_add_them_in_the_newitems_collection-vb
        End Sub
    End Class
End Namespace
