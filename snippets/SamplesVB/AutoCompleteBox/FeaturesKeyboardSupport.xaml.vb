Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-features-keyboard-support-example_1_overriding_the_handlekeydown_method-vb
        Public Class CustomAutoCompleteBox
            Inherits RadAutoCompleteBox
            Protected Overrides Function HandleKeyDown(systemKey As Key) As Boolean
                If systemKey = Key.Tab Then
                    MyBase.HandleKeyDown(systemKey)
                    Return False
                End If

                Return MyBase.HandleKeyDown(systemKey)
            End Function
        End Class
        ' << radautocompletebox-features-keyboard-support-example_1_overriding_the_handlekeydown_method-vb


    End Class
    ' >> radautocompletebox-features-keyboard-support-example_2_using_the_highlightedindex_property_in_the_handlekeydown_method-vb
    Public Class CustomAutoCompleteBox
        Inherits RadAutoCompleteBox
        Protected Overrides Function HandleKeyDown(systemKey As Key) As Boolean
            If systemKey = Key.PageDown Then
                HighlightedIndex += 10
                Return True
            End If

            If systemKey = Key.PageUp Then
                HighlightedIndex -= 10
                Return True
            End If

            Return MyBase.HandleKeyDown(systemKey)
        End Function
    End Class
    ' << radautocompletebox-features-keyboard-support-example_2_using_the_highlightedindex_property_in_the_handlekeydown_method-vb
End Namespace
