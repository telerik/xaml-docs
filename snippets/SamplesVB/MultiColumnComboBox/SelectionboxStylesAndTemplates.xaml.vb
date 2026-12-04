Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.MultiColumnComboBox
    Public Partial Class SelectionboxStylesAndTemplates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radmulticolumncombobox-selectionbox-styles-and-templates-block_2-vb
    Public Class MySelectionBoxStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf item Is Club Then
                Dim club As Club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return BigStadiumStyle
                Else
                    Return SmallStadiumStyle
                End If
            End If
            Return Nothing
        End Function
        Public Property BigStadiumStyle As Style
        Public Property SmallStadiumStyle As Style
    End Class
    ' << radmulticolumncombobox-selectionbox-styles-and-templates-block_2-vb

    ' >> radmulticolumncombobox-selectionbox-styles-and-templates-block_5-vb
    Public Class MyCellTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If TypeOf item Is Club Then
                Dim club As Club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return bigStadium
                Else
                    Return smallStadium
                End If
            End If
            Return Nothing
        End Function
        Public Property bigStadium As DataTemplate
        Public Property smallStadium As DataTemplate
    End Class
    ' << radmulticolumncombobox-selectionbox-styles-and-templates-block_5-vb

    Friend Class Club
        Public Property StadiumCapacity As Integer
    End Class

End Namespace
