Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class FeaturesIconAndIcontemplate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub





    End Class
    ' >> radnavigationview-features-icon-and-icontemplate-block_2-vb
    Public Class MainViewModel
        Private ReadOnly glyphStrings As String() = New String() {"&#xe501;", "&#xe13d;", "&#xe500;"}

        Public Property Items As ObservableCollection(Of NavigationItemModel)

        Public Sub New()
            Items = New ObservableCollection(Of NavigationItemModel)()

            For i = 1 To 3
                Dim glyphString = glyphStrings(i - 1)
                Items.Add(New NavigationItemModel() With {
                    .Title = "Item " & i.ToString(),
                    .IconGlyph = glyphString
                })
            Next
        End Sub
    End Class

    Public Class NavigationItemModel
        Public Property Title As String
        Public Property IconGlyph As String
    End Class
    ' << radnavigationview-features-icon-and-icontemplate-block_2-vb
    ' >> radnavigationview-features-icon-and-icontemplate-block_4-vb
    Public Class IconTemplateSelector
        Inherits DataTemplateSelector
        Public Property TelerikWebUITemplate As DataTemplate
        Public Property WingdingsTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim icon = item.ToString()
            If icon.StartsWith("&#xe") Then
                Return TelerikWebUITemplate
            Else
                Return WingdingsTemplate
            End If
        End Function
    End Class
    ' << radnavigationview-features-icon-and-icontemplate-block_4-vb
End Namespace
