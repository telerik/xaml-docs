Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesBlackoutdates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

#If False
        // >> raddatetimepicker-features-blackoutdates-example_2_setting_the_blackoutdates_property_in_code_behind-cs
        public MainWindow()
        {		
        	InitializeComponent();
        
        	DateTime startDate = DateTime.Today; // note that this will return a date with its hours set to the start of the day (00:00:00). Example: 21.01.2020 00:00:00.00
        	var blackoutDates = new ObservableCollection<DateTime>()
        	{
        		startDate,
        		startDate.AddDays(1),
        		startDate.AddDays(2),
        		startDate.AddDays(3),
        	};
        	this.radDateTimePicker.BlackoutDates = blackoutDates;
        }
        // << raddatetimepicker-features-blackoutdates-example_2_setting_the_blackoutdates_property_in_code_behind-cs
#End If

        ' >> raddatetimepicker-features-blackoutdates-example_3_setting_up_the_model-vb
        Public Class MainViewModel
            Public Property BlackoutDates As ObservableCollection(Of Date)

            Public Sub New()
                Dim startDate = Date.Today ' note that this will return a date with its hours set to the start of the day (00:00:00). Example: 21.01.2020 00:00:00.00
                BlackoutDates = New ObservableCollection(Of Date)() From {
    startDate,
    startDate.AddDays(1),
    startDate.AddDays(2),
    startDate.AddDays(3)
}
            End Sub
        End Class
        ' << raddatetimepicker-features-blackoutdates-example_3_setting_up_the_model-vb

        Private Class MainWindow
            Inherits Window
            Private Sub InitializeComponent()
            End Sub

            ' >> raddatetimepicker-features-blackoutdates-example_4_setting_the_data_context-vb
            Public Sub New()
                InitializeComponent()
                DataContext = New MainViewModel()
            End Sub
            ' << raddatetimepicker-features-blackoutdates-example_4_setting_the_data_context-vb
        End Class
    End Class
End Namespace
