Imports System
Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView
Imports WpfApplication.SamplesCS.ScheduleView.FeaturesCustomslots

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesCustomslots
        Inherits Window
        Private SpecialSlots As ObservableCollection(Of Slot)
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-features-customslots-block_3-vb
            SpecialSlots = New ObservableCollection(Of Slot)() From {
    New BreakSlot(New DateTime(2012, 1, 23, 12, 0, 0), New DateTime(2012, 1, 23, 13, 0, 0)) With {
        .RecurrencePattern = New RecurrencePattern(Nothing, RecurrenceDays.WeekDays, RecurrenceFrequency.Weekly, 1, Nothing, Nothing),
        .ImageSource = "meal_icon.png",
        .Description = "lunch time"
    },
    New BreakSlot(New DateTime(2012, 1, 23, 16, 0, 0), New DateTime(2012, 1, 23, 16, 30, 0)) With {
        .RecurrencePattern = New RecurrencePattern(Nothing, RecurrenceDays.WeekDays, RecurrenceFrequency.Weekly, 1, Nothing, Nothing),
        .ImageSource = "coffee_icon.png",
        .Description = "coffee break"
    }
}
            ' << radscheduleview-features-customslots-block_3-vb

        End Sub

        ' >> radscheduleview-features-customslots-block_2-vb
        Public Class BreakSlot
            Inherits Slot
            Public Property ImageSource As String
            Public Property Description As String

            Public Sub New(start As Date, [end] As Date)
                MyBase.New(start, [end])
                Resources.Add(New Resource("My Calendar", "Calendar"))
            End Sub

            Public Overrides Function Copy() As Slot
                Dim slot As Slot = New BreakSlot(Start, [End])
                slot.CopyFrom(Me)
                Return slot
            End Function

            Public Overrides Sub CopyFrom(other As Slot)
                Dim otherSlot = TryCast(other, BreakSlot)
                If otherSlot IsNot Nothing Then
                    ImageSource = otherSlot.ImageSource
                    Description = otherSlot.Description
                    MyBase.CopyFrom(otherSlot)
                End If
            End Sub
        End Class
        ' << radscheduleview-features-customslots-block_2-vb




    End Class

    ' >> radscheduleview-features-customslots-block_4-vb
    Public Class SpecialSlotStyleSelector
        Inherits ScheduleViewStyleSelector
        Private breakSlotStyleField As Style

        Public Property BreakSlotStyle As Style
            Get
                Return breakSlotStyleField
            End Get
            Set(value As Style)
                breakSlotStyleField = value
            End Set
        End Property

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDefinition As ViewDefinitionBase) As Style
            Dim slot As Slot = TryCast(item, Slot)

            If TypeOf item Is BreakSlot Then Return BreakSlotStyle

            Return MyBase.SelectStyle(item, container, activeViewDefinition)
        End Function
    End Class
    ' << radscheduleview-features-customslots-block_4-vb
End Namespace
