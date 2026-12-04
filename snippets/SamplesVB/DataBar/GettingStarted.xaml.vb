Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.DataBar
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.DataBar.GettingStartedSample

    Public Class MyUserControl
        Private stackedDataBar As RadStackedDataBar = New RadStackedDataBar()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddatabar-getting-started-example_3_setting_radstackeddatabar_itemssource-vb
        Public Sub New()
            InitializeComponent()
            stackedDataBar.ItemsSource = New List(Of Double)() From {
                16,
                20,
                12,
                32
            }
        End Sub
        ' << raddatabar-getting-started-example_3_setting_radstackeddatabar_itemssource-vb
    End Class
End Namespace
