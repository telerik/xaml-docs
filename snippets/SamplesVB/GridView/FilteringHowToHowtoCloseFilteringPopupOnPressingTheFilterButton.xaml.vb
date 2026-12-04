Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Controls.Primitives

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoCloseFilteringPopupOnPressingTheFilterButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_2_apply_the_custom_filter_to_the_column-vb
            Me.radGridView.Columns("Name").FilteringControl = New MyFilteringControl(Me.radGridView.Columns("Name"))
            ' << radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_2_apply_the_custom_filter_to_the_column-vb
        End Sub
    End Class

    ' >> radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_1_overriding_onapplyfilter_method-vb
    Public Class MyFilteringControl
        Inherits FilteringControl
        Public Sub New(column As GridViewColumn)
            MyBase.New(column)
        End Sub
        Protected Overrides Sub OnApplyFilter()
            MyBase.OnApplyFilter()

            Dim popup = ParentOfType(Of Popup)()
            If popup IsNot Nothing Then
                popup.IsOpen = False
            End If
        End Sub
    End Class
    ' << radgridview-filtering-how-to-howto-close-filtering-popup-on-pressing-the-filter-button-example_1_overriding_onapplyfilter_method-vb
End Namespace
