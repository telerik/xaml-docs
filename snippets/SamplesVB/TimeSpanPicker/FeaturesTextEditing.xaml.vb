Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.TimeSpanPicker

Namespace WpfApplication.SamplesCS.TimeSpanPicker
    Public Partial Class FeaturesTextEditing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

        End Sub
        ' >> radtimespanpicker-features-text-editing-block_1-xaml
        Private Sub RadTimeSpanPicker_ValueEditing(sender As Object, e As ValueEditingEventArgs)
            If e.NewValue.HasValue Then
                If e.SpinAction <> SpinAction.None Then
                    Dim spinStepMultiplier = If(e.SpinAction = SpinAction.KeyUp OrElse e.SpinAction = SpinAction.MouseWheelUp, 1, -1)
                    Select Case e.SectionType
                        Case EditSectionType.Hours
                            e.NewValue = CType(e.CurrentValue, TimeSpan).Add(TimeSpan.FromHours(5 * spinStepMultiplier))
                        Case EditSectionType.Days
                            e.NewValue = CType(e.CurrentValue, TimeSpan).Add(TimeSpan.FromDays(2 * spinStepMultiplier))
                        Case Else
                            Return
                    End Select
                End If
            End If
        End Sub
        ' << radtimespanpicker-features-text-editing-block_1-xaml

        ' >> radtimespanpicker-features-text-editing-block_2-xaml
        Private Sub RadTimeSpanPicker_ValueEditing2(sender As Object, e As ValueEditingEventArgs)
            If e.NewValue.HasValue Then
                e.NewValue = CoerceTimeSpanValue(e.NewValue.Value)
            End If
        End Sub

        Private Function CoerceTimeSpanValue(newTimeSpan As TimeSpan) As TimeSpan
            Dim minValue As TimeSpan = New TimeSpan(2, 15, 20, 20, 100)
            Dim maxValue As TimeSpan = New TimeSpan(20, 25, 30, 35, 500)

            If newTimeSpan > maxValue Then
                Return maxValue
            ElseIf newTimeSpan < minValue Then
                Return minValue
            End If
            Return newTimeSpan
        End Function
        ' << radtimespanpicker-features-text-editing-block_2-xaml
    End Class
End Namespace
