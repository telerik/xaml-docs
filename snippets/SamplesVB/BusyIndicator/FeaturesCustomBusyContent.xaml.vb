Imports System.Windows

Namespace WpfApplication.SamplesCS.BusyIndicator
    Public Partial Class FeaturesCustomBusyContent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub showIndicatorButton_Click(sender As Object, e As RoutedEventArgs)

        End Sub
        ' 
#If False Then
        ' >> radbusyindicator-features-custom-busy-content-busycontenttemplatesample_class_implementation-vb
        Public Partial Class BusyContentTemplateSample
            Inherits UserControl
            Implements INotifyPropertyChanged

            Private progressValueField As Integer
            Private progressTimer As DispatcherTimer
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Public Sub New()
                InitializeComponent()
                Me.DataContext = Me

                progressTimer = New DispatcherTimer()
                progressTimer.Interval = TimeSpan.FromSeconds(1)
                AddHandler progressTimer.Tick, AddressOf progressTimer_Tick
            End Sub

            Public Property ProgressValue As Integer
                Get
                    Return progressValueField
                End Get
                Set(value As Integer)
                    If progressValueField = value Then Return
                    progressValueField = value
                    RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs("ProgressValue"))
                End Set
            End Property

            Private Sub showIndicatorButton_Click(sender As Object, e As RoutedEventArgs)
                progressTimer.Start()
                ProgressValue = 100
                Me.radBusyIndicator.IsBusy = True
            End Sub

            Private Sub progressTimer_Tick(sender As Object, e As EventArgs)
                ProgressValue -= 1

                If ProgressValue = 0 Then
                    progressTimer.[Stop]()
                    Me.radBusyIndicator.IsBusy = False
                End If
            End Sub
        End Class
        ' << radbusyindicator-features-custom-busy-content-busycontenttemplatesample_class_implementation-vb
#End If
        ' 
        ' 
    End Class
End Namespace
