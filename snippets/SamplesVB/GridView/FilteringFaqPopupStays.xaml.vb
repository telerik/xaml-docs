Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls.Primitives
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringFaqPopupStays
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-filtering-faq-popup-stays-example_1_closing_the_filtering_popup_from_the_deactivated_event-vb
            Dim FilterDialogs = radGridView.ChildrenOfType(Of Popup)().Where(Function(p) Equals(p.Name, "PART_DropDownPopup"))
            If FilterDialogs IsNot Nothing Then
                For Each FilterDialog In FilterDialogs
                    If FilterDialog.IsOpen Then FilterDialog.IsOpen = False
                Next
            End If
            ' << radgridview-filtering-faq-popup-stays-example_1_closing_the_filtering_popup_from_the_deactivated_event-vb
        End Sub
    End Class
End Namespace
