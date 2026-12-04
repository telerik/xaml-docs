Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TileList
    Public Partial Class FeaturesItemtemplateselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



    End Class
    ' >> radtilelist-features-itemtemplateselector-block_1-vb
    Public Class MyTileTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If TypeOf item Is Club Then
                Dim club As Club = TryCast(item, Club)
                If club.StadiumCapacity > 50000 Then
                    Return BigStadium
                Else
                    Return SmallStadium
                End If
            End If
            Return Nothing
        End Function
        Public Property BigStadium As DataTemplate
        Public Property SmallStadium As DataTemplate
    End Class
    ' << radtilelist-features-itemtemplateselector-block_1-vb
    Friend Class Club
        Public Property Name As String
        Public Property StadiumCapacity As Integer
    End Class
End Namespace
