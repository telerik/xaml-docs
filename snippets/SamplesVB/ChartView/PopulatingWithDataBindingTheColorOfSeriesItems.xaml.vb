Imports System
Imports System.Windows
Imports System.Collections.Generic
Imports System.ComponentModel
Imports Telerik.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class PopulatingWithDataBindingTheColorOfSeriesItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-populating-with-data-binding-the-color-of-series-items-example_1_defining_the_data_model-vb
        Public Class ChartData
            Implements INotifyPropertyChanged
            Private _category As Integer
            Public Property Category As Integer
                Get
                    Return _category
                End Get
                Set(value As Integer)
                    _category = value
                    OnPropertyChanged("Category")
                End Set
            End Property

            Private _value As Double
            Public Property Value As Double
                Get
                    Return _value
                End Get
                Set(value As Double)
                    _value = value
                    OnPropertyChanged("Value")
                End Set
            End Property

            Private _color As System.Windows.Media.Brush
            Public Property Color As System.Windows.Media.Brush
                Get
                    Return _color
                End Get
                Set(value As System.Windows.Media.Brush)
                    _color = value
                    OnPropertyChanged("Color")
                End Set
            End Property

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radchartview-populating-with-data-binding-the-color-of-series-items-example_1_defining_the_data_model-vb

        ' >> radchartview-populating-with-data-binding-the-color-of-series-items-example_2_populating_the_data_collection-vb
        Public Sub PopulateData()
            DataContext = GetData(12)
        End Sub

        Public Shared Function GetData(dataSize As Integer) As List(Of ChartData)
            Dim rnd As Random = New Random()
            Dim result = New List(Of ChartData)()

            For i = 0 To dataSize - 1
                result.Add(New ChartData() With {
    .Category = i,
    .Value = rnd.Next(1, 100),
                            .Color = New SolidColorBrush(Media.Color.FromArgb(255, rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256)))
})
            Next

            Return result
        End Function
        ' << radchartview-populating-with-data-binding-the-color-of-series-items-example_2_populating_the_data_collection-vb
    End Class
End Namespace
