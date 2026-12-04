Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.GanttView.Scrolling

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesScrolling
        Inherits Window
        Private GanttView As RadGanttView
        Private task4 As GanttTask

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ScrollingExamples()
            ' >> radganttview-features-scrolling-example_1_calling_the_scrollintoview_method-vb
            GanttView.ScrollingService.ScrollIntoView(task4)
            ' << radganttview-features-scrolling-example_1_calling_the_scrollintoview_method-vb

            ' >> radganttview-features-scrolling-example_2_calling_scrollintoview_method_with_scrollsettings-vb
            Dim settings = New ScrollSettings() With {
                .HorizontalScrollPosition = HorizontalScrollPosition.Right,
                .VerticalScrollPosition = VerticalScrollPosition.Anywhere
            }
            GanttView.ScrollingService.ScrollIntoView(task4, settings)
            ' << radganttview-features-scrolling-example_2_calling_scrollintoview_method_with_scrollsettings-vb

            ' >> radganttview-features-scrolling-example_3_calling_scrolltodatetime_method-vb
            GanttView.ScrollingService.ScrollToDateTime(Date.Today.AddDays(3))
            ' << radganttview-features-scrolling-example_3_calling_scrolltodatetime_method-vb

            ' >> radganttview-features-scrolling-example_4_calling_scrolltocolumn_method-vb
            GanttView.ScrollingService.ScrollToColumn(2)
            ' << radganttview-features-scrolling-example_4_calling_scrolltocolumn_method-vb

            ' >> radganttview-features-scrolling-example_5_calling_scrolltorow_method-vb
            GanttView.ScrollingService.ScrollToRow(2)
            ' << radganttview-features-scrolling-example_5_calling_scrolltorow_method-vb

            ' >> radganttview-features-scrolling-example_6_calling_scrollhorizontalto_method-vb
            GanttView.ScrollingService.ScrollHorizontalTo(100, GanttScrollArea.TimeLineArea)
            ' << radganttview-features-scrolling-example_6_calling_scrollhorizontalto_method-vb

            ' >> radganttview-features-scrolling-example_7_calling_scrollverticalto_method-vb
            GanttView.ScrollingService.ScrollVerticalTo(50)
            ' << radganttview-features-scrolling-example_7_calling_scrollverticalto_method-vb

            ' >> radganttview-features-scrolling-example_8_setting_scrollsettings-vb
            GanttView.ScrollingService.ScrollSettings.HorizontalScrollPosition = HorizontalScrollPosition.Right
            GanttView.ScrollingService.ScrollSettings.VerticalScrollPosition = VerticalScrollPosition.Anywhere
            ' << radganttview-features-scrolling-example_8_setting_scrollsettings-vb

            ' >> radganttview-features-scrolling-example_9_disable_auto_scrolling-vb
            GanttView.ScrollingService.ScrollSettings.HorizontalScrollPosition = HorizontalScrollPosition.None
            GanttView.ScrollingService.ScrollSettings.VerticalScrollPosition = VerticalScrollPosition.None
            ' << radganttview-features-scrolling-example_9_disable_auto_scrolling-vb
        End Sub
    End Class
End Namespace
