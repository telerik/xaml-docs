Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class StyleSelectorsCellStyleSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-style-selectors-cell-style-selector-example_1_the_stadiumcapacitystyle_class-vb
        Public Class StadiumCapacityStyle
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
        ' << radgridview-style-selectors-cell-style-selector-example_1_the_stadiumcapacitystyle_class-vb
    End Class
End Namespace
