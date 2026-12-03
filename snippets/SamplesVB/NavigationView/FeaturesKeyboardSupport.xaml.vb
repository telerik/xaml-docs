Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnavigationview-features-keyboard-support-block_1-vb
        Public Class CustomNavigationView
            Inherits RadNavigationView
            Protected Overrides Function HandleKeyDown(key As Key) As Boolean
                If key = Key.Escape Then
                    Return False
                End If

                Return MyBase.HandleKeyDown(key)
            End Function
        End Class
        ' << radnavigationview-features-keyboard-support-block_1-vb

    End Class
End Namespace
