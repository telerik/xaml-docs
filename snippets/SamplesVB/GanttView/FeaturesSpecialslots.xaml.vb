Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Scheduling

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesSpecialslots
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.GanttView.FeaturesSpecialslotsNS
    ' >> radganttview-features-specialslots-block_3-vb
    Public Class CustomRangeGenerator
        Inherits ViewModelBase
        Implements IRangeGenerator
        Public Iterator Function GetRanges(visibleRange As IDateRange) As IEnumerable(Of IDateRange) Implements IRangeGenerator.GetRanges
            Dim current = visibleRange.Start

            While current < visibleRange.End
                Dim addDays As Integer = current.DayOfWeek
                If addDays < 7 AndAlso current.DayOfWeek Mod 2 <> 0 Then
                    Yield New DateRange(current, current.AddDays(1))
                    addDays = addDays + 1
                End If

                current += TimeSpan.FromDays(1)
            End While
        End Function
    End Class
    ' << radganttview-features-specialslots-block_3-vb
End Namespace
