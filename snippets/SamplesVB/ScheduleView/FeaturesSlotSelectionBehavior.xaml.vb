Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesSlotSelectionBehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-slot-selection-behavior-block_1-vb
        Public Class CustomSlotSelectionBehavior
            Inherits SlotSelectionBehavior
        End Class
        ' << radscheduleview-features-slot-selection-behavior-block_1-vb



    End Class
    ' >> radscheduleview-features-slot-selection-behavior-block_2-vb
    Public Class CustomSlotSelectionBehavior
        Inherits SlotSelectionBehavior
        Protected Overrides Function GetSelectionOverride(state As SlotSelectionState, currentSlot As Slot) As Slot
            Dim newSlotSelection As Slot = New Slot(currentSlot.Start, currentSlot.End.AddMinutes(30))
            Return MyBase.GetSelectionOverride(state, newSlotSelection)
        End Function
    End Class
    ' << radscheduleview-features-slot-selection-behavior-block_2-vb
End Namespace
