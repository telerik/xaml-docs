Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports System
Imports Telerik.Windows.Controls.ColorEditor

Namespace WpfApplication.SamplesCS.ColorEditor
    Public Partial Class OverviewGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example2()
            ' >> radcoloreditor-overview-getting-started-example_2_setting_the_selectedcolor_property_in_code_behind-vb
            Dim colorEditor As RadColorEditor = New RadColorEditor()
            colorEditor.SelectedColor = Colors.Red
            ' << radcoloreditor-overview-getting-started-example_2_setting_the_selectedcolor_property_in_code_behind-vb
        End Sub
        Private Sub colorEditor_SelectedColorChanged(sender As Object, e As ColorChangeEventArgs)
            Dim selectedColor = e.Color
        End Sub


        Private Class Example4
            Private colorEditor As RadColorEditor = New RadColorEditor()
            ' >> radcoloreditor-overview-getting-started-example_4_subscribing_to_selectedcolorchanged_event_in_code_behind-vb
            Private Sub SubscribeToSelectedColorChangedEvent()
                AddHandler colorEditor.SelectedColorChanged, New EventHandler(Of ColorChangeEventArgs)(AddressOf colorEditor1_SelectedColorChanged)
            End Sub
            Private Sub colorEditor1_SelectedColorChanged(sender As Object, e As ColorChangeEventArgs)
                Dim selectedColor = e.Color
            End Sub
            ' << radcoloreditor-overview-getting-started-example_4_subscribing_to_selectedcolorchanged_event_in_code_behind-vb
        End Class
    End Class
End Namespace
