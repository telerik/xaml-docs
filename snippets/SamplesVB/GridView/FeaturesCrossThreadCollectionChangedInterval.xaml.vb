Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesCrossThreadCollectionChangedInterval
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-features-cross-thread-collection-changed-interval-example_2_setting_crossthreadcollectionchangedinterval_to_3_seconds_in_code-vb
            radGridView.CrossThreadCollectionChangedInterval = TimeSpan.FromSeconds(3)
            ' << radgridview-features-cross-thread-collection-changed-interval-example_2_setting_crossthreadcollectionchangedinterval_to_3_seconds_in_code-vb
        End Sub
    End Class
End Namespace
