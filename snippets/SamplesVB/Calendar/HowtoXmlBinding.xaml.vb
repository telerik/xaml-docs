Imports System.Globalization
Imports System.Windows
Imports System.Windows.Controls
Imports System.Xml.Linq
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class HowtoXmlBinding
        Inherits Window
        Private calendar As RadCalendar = New RadCalendar()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcalendar-howto-xml-binding-block_2-vb
            ' Make sure that more than one date can be selected:
            calendar.SelectionMode = SelectionMode.Extended
            ' Load the xml document and get the culture with wich the dates were serialized:
            Dim xmlSource = XDocument.Load("DataSource.xml")
            Dim usCulture As CultureInfo = New CultureInfo("En-US")
            ' Add Get all the dates in the xml document and add them as selected dates:
            For Each dateNode In xmlSource.Descendants("Date")
                calendar.SelectedDates.Add(Date.Parse(dateNode.Value, usCulture.DateTimeFormat))
            Next
            ' Set the display date to the forst selected date, so that the selection is visible.
            calendar.DisplayDate = calendar.SelectedDates(0)
            ' << radcalendar-howto-xml-binding-block_2-vb
        End Sub


    End Class
    Friend Class [MyClass]
        ' 
        ' 
        ' <!-- >> radcalendar-howto-xml-binding-block_1-xaml -->
        ' <ChosenDates>
        ' <Date>08/21/2010</Date>
        ' <Date>08/04/2010</Date>
        ' <Date>08/01/2010</Date>
        ' <Date>08/26/2010</Date>
        ' <Date>08/02/2010</Date>
        ' <Date>08/03/2010</Date>
        ' <Date>08/19/2010</Date>
        ' <Date>08/10/2010</Date>
        ' </ChosenDates>
        ' <!-- << radcalendar-howto-xml-binding-block_1-xaml -->
        ' 
        ' 
    End Class
End Namespace
