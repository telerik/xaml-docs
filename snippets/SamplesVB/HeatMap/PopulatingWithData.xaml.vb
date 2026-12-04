Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class PopulatingWithData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radheatmap-populating-with-data-example_1_setting_up_the_model_and_viewmodel-vb
    Public Class TempInfo
        Public Property Year As Date
        Public Property Month As String
        Public Property Temperature As Double
        Public Property Rain As Double
    End Class

    Public Class ViewModel
        Private tempInfosField As ObservableCollection(Of TempInfo)

        Public ReadOnly Property TempInfos As ObservableCollection(Of TempInfo)
            Get
                If tempInfosField Is Nothing Then
                    tempInfosField = GenerateTempInfos()
                End If

                Return tempInfosField
            End Get
        End Property

        Private Function GenerateTempInfos() As ObservableCollection(Of TempInfo)
            Dim [date] = Date.Today
            Dim infos = New ObservableCollection(Of TempInfo)() From {
    New TempInfo() With {
 .Year = [date],
 .Month = "Apr",
 .Temperature = 17,
 .Rain = 8.8
},
    New TempInfo() With {
 .Year = [date],
 .Month = "May",
 .Temperature = 20,
 .Rain = 6.25
},
    New TempInfo() With {
 .Year = [date].AddYears(1),
 .Month = "Jan",
 .Temperature = 5,
 .Rain = 10.3
},
    New TempInfo() With {
 .Year = [date].AddYears(1),
 .Month = "Feb",
 .Temperature = 13,
 .Rain = 9.8
},
    New TempInfo() With {
 .Year = [date].AddYears(1),
 .Month = "Mar",
 .Temperature = 21,
 .Rain = 9.6
},
    New TempInfo() With {
 .Year = [date].AddYears(2),
 .Month = "Jan",
 .Temperature = 14,
 .Rain = 11.5
},
    New TempInfo() With {
 .Year = [date].AddYears(2),
 .Month = "Feb",
 .Temperature = 19,
 .Rain = 7.5
},
    New TempInfo() With {
 .Year = [date].AddYears(2),
 .Month = "Mar",
 .Temperature = 17,
 .Rain = 10.1
}
}

            Return infos
        End Function
    End Class
    ' << radheatmap-populating-with-data-example_1_setting_up_the_model_and_viewmodel-vb
End Namespace
