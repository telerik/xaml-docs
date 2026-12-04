Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Controls
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TimePicker
    Public Partial Class FeaturesRadtimepickerDynamicCreation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub timePicker_SelectedTimeChanged(sender As Object, e As SelectionChangedEventArgs)
        End Sub

        Private Sub Block2Wrapper()
            ' >> radtimepicker-features-radtimepicker-dynamic-creation-block_2-vb
            Dim timePicker As RadTimePicker = New RadTimePicker()
            ' << radtimepicker-features-radtimepicker-dynamic-creation-block_2-vb
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TimePicker.Scenario4
    Public Partial Class Page
        Inherits UserControl
        Private timePicker As RadTimePicker
        Private text As TextBlock
        Private Sub InitializeComponent()
        End Sub
    End Class

    ' >> radtimepicker-features-radtimepicker-dynamic-creation-block_4-vb
    Public Partial Class Page
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
            AddHandler timePicker.SelectionChanged, New SelectionChangedEventHandler(AddressOf timePicker_SelectedTimeChanged)
        End Sub
        Private Sub timePicker_SelectedTimeChanged(sender As Object, e As EventArgs)
            text.Text = timePicker.SelectedTime.ToString()
        End Sub
        ' << radtimepicker-features-radtimepicker-dynamic-creation-block_4-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TimePicker.Scenario6
    Public Partial Class Page
        Inherits UserControl
        Private timePicker As RadTimePicker
        Private Sub InitializeComponent()
        End Sub
    End Class

    ' >> radtimepicker-features-radtimepicker-dynamic-creation-block_6-vb
    Public Partial Class Page
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
            timePicker.TimeInterval = New TimeSpan(0, 25, 0)
            timePicker.StartTime = New TimeSpan(2, 0, 0)
        End Sub
        ' << radtimepicker-features-radtimepicker-dynamic-creation-block_6-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TimePicker.Scenario7
    Public Partial Class Page
        Inherits UserControl
        Private buttonBind As Button
        Private timePicker As RadTimePicker
        Private Sub InitializeComponent()
        End Sub
    End Class

    ' >> radtimepicker-features-radtimepicker-dynamic-creation-block_7-vb
    Public Partial Class Page
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
            AddHandler buttonBind.Click, New RoutedEventHandler(AddressOf buttonBind_Click)
        End Sub
        Private Sub buttonBind_Click(sender As Object, e As RoutedEventArgs)
            timePicker.ClockItemsSource = LoadDataObjects()
        End Sub
        Public Function LoadDataObjects() As ObservableCollection(Of TimeSpan)
            Dim times As ObservableCollection(Of TimeSpan) = New ObservableCollection(Of TimeSpan)() From {
   New TimeSpan(9, 0, 0),
   New TimeSpan(10, 0, 0),
   New TimeSpan(10, 5, 0),
   New TimeSpan(10, 22, 0),
   New TimeSpan(10, 38, 0),
   New TimeSpan(11, 54, 0),
   New TimeSpan(12, 56, 0),
   New TimeSpan(12, 59, 0)
}
            Return times
        End Function
        ' << radtimepicker-features-radtimepicker-dynamic-creation-block_7-vb
    End Class
End Namespace
