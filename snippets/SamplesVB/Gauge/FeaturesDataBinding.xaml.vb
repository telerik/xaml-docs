Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Gauge
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.Gauge
    Public Partial Class FeaturesDataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgauge-features-data-binding-block_2-vb
        Public Sub DataBindingSample()
            Dim values As ObservableCollection(Of Double) = New ObservableCollection(Of Double)() From {
    10,
    15,
    25,
    17,
    40,
    50,
    60,
    70,
    25,
    15,
    5,
    10,
    12,
    18,
    29,
    37,
    92
}
            Me.radialBar.ValueSource = values
        End Sub
        ' << radgauge-features-data-binding-block_2-vb

        ' >> radgauge-features-data-binding-block_3-vb
        Private Sub StartPlayback()
            Me.radialBar.StartPlayback()
        End Sub
        ' << radgauge-features-data-binding-block_3-vb

        ' >> radgauge-features-data-binding-block_4-vb
        Private Sub StopPlayback()
            Me.radialBar.StopPlayback()
        End Sub
        ' << radgauge-features-data-binding-block_4-vb

        ' >> radgauge-features-data-binding-block_5-vb
        Private Sub MoveNext()
            Me.radialBar.MoveNext()
        End Sub
        ' << radgauge-features-data-binding-block_5-vb

        ' >> radgauge-features-data-binding-block_6-vb
        Private Sub MovePrevious()
            Me.radialBar.MovePrevious()
        End Sub
        ' << radgauge-features-data-binding-block_6-vb

        ' >> radgauge-features-data-binding-block_7-vb
        Public Sub SetDataBindingSample()
            Dim values As List(Of PlaybackData) = New List(Of PlaybackData) From {
    New PlaybackData() With {
        .Value = 10,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    },
    New PlaybackData() With {
        .Value = 15,
        .Duration = TimeSpan.FromMilliseconds(1000.0)
    },
    New PlaybackData() With {
        .Value = 25,
        .Duration = TimeSpan.FromMilliseconds(250.0)
    },
    New PlaybackData() With {
        .Value = 17,
        .Duration = TimeSpan.FromMilliseconds(250.0)
    },
    New PlaybackData() With {
        .Value = 40,
        .Duration = TimeSpan.FromMilliseconds(250.0)
    },
    New PlaybackData() With {
        .Value = 50,
        .Duration = TimeSpan.FromMilliseconds(250.0)
    },
    New PlaybackData() With {
        .Value = 60,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    },
    New PlaybackData() With {
        .Value = 70,
        .Duration = TimeSpan.FromMilliseconds(125.0)
    },
    New PlaybackData() With {
        .Value = 25,
        .Duration = TimeSpan.FromMilliseconds(125.0)
    },
    New PlaybackData() With {
        .Value = 15,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    },
    New PlaybackData() With {
        .Value = 5,
        .Duration = TimeSpan.FromMilliseconds(1000.0)
    },
    New PlaybackData() With {
        .Value = 10,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    },
    New PlaybackData() With {
        .Value = 12,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    },
    New PlaybackData() With {
        .Value = 18,
        .Duration = TimeSpan.FromMilliseconds(250.0)
    },
    New PlaybackData() With {
        .Value = 93,
        .Duration = TimeSpan.FromMilliseconds(250.0)
    },
    New PlaybackData() With {
        .Value = 66,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    },
    New PlaybackData() With {
        .Value = 30,
        .Duration = TimeSpan.FromMilliseconds(500.0)
    }
}
            Me.radialBar.ValueSource = values
        End Sub
        ' << radgauge-features-data-binding-block_7-vb
    End Class
End Namespace
