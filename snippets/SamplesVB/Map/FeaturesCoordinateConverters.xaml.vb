Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesCoordinateConverters
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class
    ' >> radmap-features-coordinate_converters-block_2-vb
    Public Class CustomCoordinateConverter
        Implements ICoordinateConverter
        Public Function ConvertBack(collection As LocationCollection) As LocationCollection Implements ICoordinateConverter.ConvertBack
            Return New LocationCollection()
        End Function

        Public Function ConvertTo(collection As LocationCollection) As LocationCollection Implements ICoordinateConverter.ConvertTo
            Return New LocationCollection()
        End Function

        Public Function FromLocation(location As Location) As Location Implements ICoordinateConverter.FromLocation
            Return New Location()
        End Function

        Public Function ToLocation(coordinates As Object) As Location Implements ICoordinateConverter.ToLocation
            Return New Location()
        End Function

        Public Function ToString(location As Location) As String Implements ICoordinateConverter.ToString
            Return location.ToString()
        End Function
    End Class
    ' << radmap-features-coordinate_converters-block_2-vb

End Namespace
