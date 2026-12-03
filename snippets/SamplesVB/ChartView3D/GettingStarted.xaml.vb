Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-getting-started-example_5_set_up_the_datacontext_of_the_view-vb
            Dim source = New ObservableCollection(Of PlotInfo)() From {
    New PlotInfo() With {
            .XValue = 66,
            .YValue = 48,
            .ZValue = 81
        },
    New PlotInfo() With {
            .XValue = 94,
            .YValue = 15,
            .ZValue = 67
        },
    New PlotInfo() With {
            .XValue = 26,
            .YValue = 32,
            .ZValue = 21
        },
    New PlotInfo() With {
            .XValue = 25,
            .YValue = 72,
            .ZValue = 59
        },
    New PlotInfo() With {
            .XValue = 15,
            .YValue = 73,
            .ZValue = 24
        },
    New PlotInfo() With {
            .XValue = 65,
            .YValue = 32,
            .ZValue = 17
        },
    New PlotInfo() With {
            .XValue = 20,
            .YValue = 44,
            .ZValue = 29
        },
    New PlotInfo() With {
            .XValue = 31,
            .YValue = 10,
            .ZValue = 43
        },
    New PlotInfo() With {
            .XValue = 17,
            .YValue = 55,
            .ZValue = 39
        },
    New PlotInfo() With {
            .XValue = 52,
            .YValue = 40,
            .ZValue = 94
        },
    New PlotInfo() With {
            .XValue = 98,
            .YValue = 60,
            .ZValue = 68
        },
    New PlotInfo() With {
            .XValue = 87,
            .YValue = 40,
            .ZValue = 35
        },
    New PlotInfo() With {
            .XValue = 20,
            .YValue = 27,
            .ZValue = 87
        },
    New PlotInfo() With {
            .XValue = 88,
            .YValue = 35,
            .ZValue = 87
        },
    New PlotInfo() With {
            .XValue = 91,
            .YValue = 60,
            .ZValue = 51
        }
}

            Me.series.DataContext = source
            ' << radchartview3d-getting-started-example_5_set_up_the_datacontext_of_the_view-vb
        End Sub

        ' >> radchartview3d-getting-started-example_4_define_the_data_points_model-vb
        Public Class PlotInfo
            Public Property XValue As Double
            Public Property YValue As Double
            Public Property ZValue As Double
        End Class
        ' << radchartview3d-getting-started-example_4_define_the_data_points_model-vb


    End Class
End Namespace
