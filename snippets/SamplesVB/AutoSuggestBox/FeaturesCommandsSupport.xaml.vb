Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports WpfApplication.SamplesCS.AutoSuggestBox.AppearanceCustomizeDropDownItems

Namespace WpfApplication.SamplesCS.AutoSuggestBox
    Public Partial Class MyMainWindow
        Inherits Window


        ' >> radautosuggestbox-features-commands-support-example_2_implementing_and_assigning_the_commands-vb
        Public Sub New()
            Me.InitializeComponent()
            Me.radAutoSuggestBox.QueryButtonCommand = New DelegateCommand(AddressOf OnQueryExecuted)
            Me.radAutoSuggestBox.ClearButtonCommand = New DelegateCommand(AddressOf OnClearExecuted)
        End Sub

        Private Sub OnClearExecuted(obj As Object)
            Me.radAutoSuggestBox.Text = String.Empty
            Me.radAutoSuggestBox.IsDropDownOpen = False
        End Sub

        Private Sub OnQueryExecuted(obj As Object)
            ' Where List<CountrInfo> is the user defined collection with bussiness objects
            Dim source = CType(Me.radAutoSuggestBox.ItemsSource, List(Of CountryInfo))
            Dim queryResult = source.FirstOrDefault(Function(x) x.Name.ToLowerInvariant().Contains(Me.radAutoSuggestBox.Text))
            If queryResult IsNot Nothing Then
                Me.radAutoSuggestBox.Text = queryResult.Name
            End If
            Me.radAutoSuggestBox.IsDropDownOpen = False
        End Sub
        ' << radautosuggestbox-features-commands-support-example_2_implementing_and_assigning_the_commands-vb
    End Class
End Namespace
