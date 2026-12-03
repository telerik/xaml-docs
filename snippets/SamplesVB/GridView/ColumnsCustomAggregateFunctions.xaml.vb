Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Text
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Data
Imports WpfApplication.SamplesCS.GridView.ColumnsCustomAggregateFunctions

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsCustomAggregateFunctions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-custom-aggregate-functions-defining_custom_aggregate_function-vb
            Dim customSumFunction = New AggregateFunction(Of Club, Integer)() With {
    .AggregationExpression = Function(clubs) Enumerable.Select(Of Club, Global.System.Int32)(clubs, CType(Function(x) CInt(x.StadiumCapacity), Func(Of Club, Integer))).Sum()
}
            Me.gridView.Columns(0).AggregateFunctions.Add(customSumFunction)
            ' << radgridview-columns-custom-aggregate-functions-defining_custom_aggregate_function-vb
        End Sub

        ' >> radgridview-columns-custom-aggregate-functions-the_club_model_used_to_populate_the_itemssource_of_radgridview-vb
        Public Class Club
            Inherits ViewModelBase
            ' other properties here

            Private firstHalfSeasonNumberOfGoalsField As Double
            Private secondHalfSeasonNumberOfGoalsField As Double

            Public Property FirstHalfSeasonNumberOfGoals As Double
                Get
                    Return firstHalfSeasonNumberOfGoalsField
                End Get
                Set(value As Double)
                    firstHalfSeasonNumberOfGoalsField = value
                    OnPropertyChanged(NameOf(Club.FirstHalfSeasonNumberOfGoals))
                End Set
            End Property

            Public Property SecondHalfSeasonNumberOfGoals As Double
                Get
                    Return secondHalfSeasonNumberOfGoalsField
                End Get
                Set(value As Double)
                    secondHalfSeasonNumberOfGoalsField = value
                    OnPropertyChanged(NameOf(Club.SecondHalfSeasonNumberOfGoals))
                End Set
            End Property

            Public Property Period As Double
            Public Property StadiumCapacity As Integer

            Public Shared Function GetClubs() As ObservableCollection(Of Club)
                Return New ObservableCollection(Of Club)() From {
    New Club() With {
        .FirstHalfSeasonNumberOfGoals = 44,
        .SecondHalfSeasonNumberOfGoals = 39
    },
    New Club() With {
        .FirstHalfSeasonNumberOfGoals = 52,
        .SecondHalfSeasonNumberOfGoals = 47
    },
    New Club() With {
        .FirstHalfSeasonNumberOfGoals = 29,
        .SecondHalfSeasonNumberOfGoals = 51
    },
    New Club() With {
        .FirstHalfSeasonNumberOfGoals = 33,
        .SecondHalfSeasonNumberOfGoals = 49
    }
}
            End Function
        End Class
        ' << radgridview-columns-custom-aggregate-functions-the_club_model_used_to_populate_the_itemssource_of_radgridview-vb

        ' >> radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-vb
        Public NotInheritable Class MedianAggregates
            ' Invoked when the SourceFiled of the AggregateFunction points to a property which Type is System.Int32
            Public Shared Function GetMedian(Of TSource)(items As IEnumerable(Of TSource), selector As Func(Of TSource, Integer)) As Object
                Dim selectedValues As IEnumerable(Of Integer) = items.[Select](selector).Cast(Of Integer)()
                Return GetMedian(selectedValues.ToArray())
            End Function

            ' Invoked when the SourceFiled of the AggregateFunction points to a property which Type is System.Double
            Public Shared Function GetMedian(Of TSource)(items As IEnumerable(Of TSource), selector As Func(Of TSource, Double)) As Object
                Dim selectedValues As IEnumerable(Of Double) = items.[Select](selector).Cast(Of Double)()
                Return GetMedian(selectedValues.ToArray())
            End Function

            ' Invoked when the SourceFiled of the AggregateFunction points to a property which Type is System.Decimal
            Public Shared Function GetMedian(Of TSource)(items As IEnumerable(Of TSource), selector As Func(Of TSource, Decimal)) As Object
                Dim selectedValues As IEnumerable(Of Decimal) = items.[Select](selector).Cast(Of Decimal)()
                Return GetMedian(selectedValues.ToArray())
            End Function

            ' Invoked in the following situations:
            ' - when the SourceFiled of the AggregateFunction is not set
            ' - when the corresponding data type is not supported (non numeric type)
            ' - when no method overload for the corresponding Type is defined in this class
            Public Shared Function GetMedian(Of TSource, TProperty)(items As IEnumerable(Of TSource), selector As Func(Of TSource, TProperty)) As Object
                Throw New ArgumentException(String.Format("Please set the SourceField property of the {0} object. The property Type should be numeric (int, double, etc.)", NameOf(MedianFunction)))
                ' or implement custom logic that fetches whatever values you need
            End Function

            Private Shared Function GetMedian(items As Integer()) As Double
                Array.Sort(items)
                Dim mid As Integer = items.Length / 2
                If items.Length Mod 2 <> 0 Then
                    Return items(mid)
                End If
                Return If(items.Length = 2, (items(0) + items(1)) / 2R, (items(mid - 1) + items(mid)) / 2R)
            End Function

            Private Shared Function GetMedian(items As Double()) As Double
                Array.Sort(items)
                Dim mid As Integer = items.Length / 2
                If items.Length Mod 2 <> 0 Then
                    Return items(mid)
                End If
                Return If(items.Length = 2, (items(0) + items(1)) / 2R, (items(mid - 1) + items(mid)) / 2R)
            End Function

            Private Shared Function GetMedian(items As Decimal()) As Decimal
                Array.Sort(items)
                Dim mid As Integer = items.Length / 2
                If items.Length Mod 2 <> 0 Then
                    Return items(mid)
                End If
                Return If(items.Length = 2, (items(0) + items(1)) / 2D, (items(mid - 1) + items(mid)) / 2D)
            End Function
        End Class
        ' << radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-vb       
    End Class

    ' >> radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-vb
    Public Class MedianFunction
        Inherits EnumerableSelectorAggregateFunction
        Protected Overrides ReadOnly Property AggregateMethodName As String
            Get
                Return NameOf(MedianAggregates.GetMedian)
            End Get
        End Property

        Protected Overrides ReadOnly Property ExtensionMethodsType As Type
            Get
                Return GetType(MedianAggregates)
            End Get
        End Property
    End Class
    ' << radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-vb

    ' >> radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-vb
    Public Module ClubModelAggregates
        Public Function SumGoalsPerHalfSeason(Of TSource)(clubs As IEnumerable(Of Club)) As String
            Dim sb As StringBuilder = New StringBuilder()
            Dim sum0 As Double = 0, sum1 As Double = 0

            For Each club In clubs
                sum0 += club.FirstHalfSeasonNumberOfGoals
                sum1 += club.SecondHalfSeasonNumberOfGoals
            Next

            sb.Append("1st Half Season Total Goals: ")
            sb.Append(sum0)
            sb.Append(" ")
            sb.AppendLine()
            sb.Append("2nd Half Season Total Goals: ")
            sb.Append(sum1)

            Return sb.ToString()
        End Function
    End Module
    ' << radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-vb

    ' >> radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-vb
    Public Class CustomSumFunction
        Inherits EnumerableAggregateFunction
        Protected Overrides ReadOnly Property AggregateMethodName As String
            Get
                Return NameOf(ClubModelAggregates.SumGoalsPerHalfSeason)
            End Get
        End Property

        Protected Overrides ReadOnly Property ExtensionMethodsType As Type
            Get
                Return GetType(ClubModelAggregates)
            End Get
        End Property
    End Class
    ' << radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-vb
End Namespace
