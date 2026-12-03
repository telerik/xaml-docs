Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports System.Globalization
Imports System.Windows.Data
Imports System.Windows.Media
Imports Telerik.Windows.Data
Imports WpfApplication.SamplesCS.TreeMap.GettingStartedGettingStartedPivotmap

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class HowtoHowtoColorPivotmapGroups
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreemap-howto-howto-color-pivotmap-groups-block_1-vb
        Public Class MovieInfo
            Public Property Genre As String
            Public Property Title As String
            Public Property GrossSales As Double
        End Class
        ' << radtreemap-howto-howto-color-pivotmap-groups-block_1-vb

        ' >> radtreemap-howto-howto-color-pivotmap-groups-block_2-vb
        Public Class MainViewModel
            Public Property Data As ObservableCollection(Of MovieInfo)
            Public Sub New()
                Data = GetData()
            End Sub

            Public Function GetData() As ObservableCollection(Of MovieInfo)
                Dim movies As ObservableCollection(Of MovieInfo) = New ObservableCollection(Of MovieInfo)() From {
    New MovieInfo() With {
            .Genre = "Adventure",
            .Title = "Toy Story 3",
            .GrossSales = 415004880
        },
    New MovieInfo() With {
            .Genre = "Adventure",
            .Title = "Iron Man 3",
            .GrossSales = 409013994
        },
    New MovieInfo() With {
            .Genre = "Adventure",
            .Title = "Tangled",
            .GrossSales = 200821936
        },
    New MovieInfo() With {
            .Genre = "Adventure",
            .Title = "The Karate Kid",
            .GrossSales = 176591618
        },
    New MovieInfo() With {
            .Genre = "Action",
            .Title = "Avatar",
            .GrossSales = 760507625
        },
    New MovieInfo() With {
            .Genre = "Action",
            .Title = "Sherlock Holmes",
            .GrossSales = 186848418
        },
    New MovieInfo() With {
            .Genre = "Action",
            .Title = "Red",
            .GrossSales = 130380162
        },
    New MovieInfo() With {
            .Genre = "Comedy",
            .Title = "Despicable Me 3",
            .GrossSales = 264624300
        },
    New MovieInfo() With {
            .Genre = "Comedy",
            .Title = "Easy A",
            .GrossSales = 158401464
        },
    New MovieInfo() With {
            .Genre = "Comedy",
            .Title = "Superbad",
            .GrossSales = 61979680
        },
    New MovieInfo() With {
            .Genre = "Comedy",
            .Title = "Date Night",
            .GrossSales = 121463226
        },
    New MovieInfo() With {
            .Genre = "Horror",
            .Title = "The Ring",
            .GrossSales = 129128133
        },
    New MovieInfo() With {
            .Genre = "Horror",
            .Title = "The Grudge",
            .GrossSales = 110359362
        }
}
                Return movies
            End Function
        End Class
        ' << radtreemap-howto-howto-color-pivotmap-groups-block_2-vb

    End Class

    ' >> radtreemap-howto-howto-color-pivotmap-groups-block_4-vb
    Public Class MyConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim group = TryCast(value, GroupingImpl(Of String, MovieInfo))
            If group IsNot Nothing Then
                If Equals(group.Name.ToString(), "Adventure") Then
                    Return Brushes.Bisque
                ElseIf Equals(group.Name.ToString(), "Action") Then
                    Return Brushes.SkyBlue
                ElseIf Equals(group.Name.ToString(), "Comedy") Then
                    Return Brushes.MediumTurquoise
                ElseIf Equals(group.Name.ToString(), "Horror") Then
                    Return Brushes.IndianRed
                End If
            End If

            Return value
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radtreemap-howto-howto-color-pivotmap-groups-block_4-vb

    Public Partial Class HowtoHowtoColorPivotmapGroups
        ' >> radtreemap-howto-howto-color-pivotmap-groups-block_5-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub New()
                InitializeComponent()
                DataContext = New MainViewModel()
            End Sub
        End Class
        ' << radtreemap-howto-howto-color-pivotmap-groups-block_5-vb

        Partial Class MainWindow
            Private Sub InitializeComponent()
            End Sub
        End Class

    End Class
End Namespace
