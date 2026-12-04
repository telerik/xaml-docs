Imports System.Windows
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model.StructuredDocumentTags

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesContentControlsContentControls
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateCheckBoxProperties()
            ' >> radrichtextbox-features-content-controls-content-controls-block_1-vb

            Dim checkedBoxState As SdtCheckBoxState = New SdtCheckBoxState()
            checkedBoxState.Font = New FontFamily("Arial")
            checkedBoxState.CharacterCode = 0040

            Dim uncheckedBoxState As SdtCheckBoxState = New SdtCheckBoxState()
            uncheckedBoxState.Font = New FontFamily("Arial")
            uncheckedBoxState.CharacterCode = 0024

            Dim properties As CheckBoxProperties = New CheckBoxProperties()
            properties.CheckedState = checkedBoxState
            properties.UncheckedState = uncheckedBoxState
            properties.Checked = True
            ' << radrichtextbox-features-content-controls-content-controls-block_1-vb
        End Sub

        Private Sub CreateComboBoxProperties()
            ' >> radrichtextbox-features-content-controls-content-controls-block_2-vb

            Dim items As List(Of ListItem) = New List(Of ListItem)()
            items.Add(New ListItem() With {
                    .DisplayText = "Choice 1",
                    .Value = "a"
                })
            items.Add(New ListItem() With {
                        .DisplayText = "Choice 2",
                        .Value = "b"
                    })

            Dim properties As ComboBoxProperties = New ComboBoxProperties()
            properties.Items = items
            properties.SelectedItem = items.Where(Function(li) Equals(li.Value, "a")).FirstOrDefault()
            ' << radrichtextbox-features-content-controls-content-controls-block_2-vb
        End Sub

        Private Sub CreateDateProperties()
            ' >> radrichtextbox-features-content-controls-content-controls-block_3-vb

            Dim properties As DateProperties = New DateProperties()
            properties.DateFormat = "MM/dd/yyyy H:mm"
            properties.Language = New CultureInfo("bg-BG")
            properties.FullDate = Date.Now
            properties.Calendar = SdtCalendar.Gregorian
            properties.DateMappingType = DateMappingType.DateTime
            ' << radrichtextbox-features-content-controls-content-controls-block_3-vb
        End Sub

        Private Sub CreateTextProperties()
            ' >> radrichtextbox-features-content-controls-content-controls-block_4-vb

            Dim properties As TextProperties = New TextProperties()
            properties.IsMultiline = True
            ' << radrichtextbox-features-content-controls-content-controls-block_4-vb
        End Sub

        Private Sub CreateRepeatingSectionProperties()
            ' >> radrichtextbox-features-content-controls-content-controls-block_5-vb

            Dim properties As RepeatingSectionProperties = New RepeatingSectionProperties()
            properties.SectionTitle = "Title"
            properties.AllowInsertAndDeleteSections = True
            ' << radrichtextbox-features-content-controls-content-controls-block_5-vb
        End Sub

    End Class
End Namespace
