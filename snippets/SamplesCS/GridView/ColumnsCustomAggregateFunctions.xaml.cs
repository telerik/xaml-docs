using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;
using static WpfApplication.SamplesCS.GridView.ColumnsCustomAggregateFunctions;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsCustomAggregateFunctions : Window
    {
        public ColumnsCustomAggregateFunctions()
        {
            this.InitializeComponent();

            // >> radgridview-columns-custom-aggregate-functions-defining_custom_aggregate_function-cs
            var customSumFunction = new AggregateFunction<Club, int>()
            {
                AggregationExpression = clubs => clubs.Select(x => x.StadiumCapacity).Sum()
            };
            this.gridView.Columns[0].AggregateFunctions.Add(customSumFunction);
            // << radgridview-columns-custom-aggregate-functions-defining_custom_aggregate_function-cs
        }

        // >> radgridview-columns-custom-aggregate-functions-the_club_model_used_to_populate_the_itemssource_of_radgridview-cs
        public class Club : ViewModelBase
        {
            // other properties here

            private double firstHalfSeasonNumberOfGoals;
            private double secondHalfSeasonNumberOfGoals;

            public double FirstHalfSeasonNumberOfGoals
            {
                get { return this.firstHalfSeasonNumberOfGoals; }
                set { this.firstHalfSeasonNumberOfGoals = value; this.OnPropertyChanged(nameof(FirstHalfSeasonNumberOfGoals)); }
            }

            public double SecondHalfSeasonNumberOfGoals
            {
                get { return this.secondHalfSeasonNumberOfGoals; }
                set { this.secondHalfSeasonNumberOfGoals = value; this.OnPropertyChanged(nameof(SecondHalfSeasonNumberOfGoals)); }
            }

            public double Period { get; set; }
            public int StadiumCapacity { get; set; }

            public static ObservableCollection<Club> GetClubs()
            {
                return new ObservableCollection<Club>()
                {
                    new Club() { FirstHalfSeasonNumberOfGoals = 44, SecondHalfSeasonNumberOfGoals = 39, /* other settings here */ },
                    new Club() { FirstHalfSeasonNumberOfGoals = 52, SecondHalfSeasonNumberOfGoals = 47, /* other settings here */ },
                    new Club() { FirstHalfSeasonNumberOfGoals = 29, SecondHalfSeasonNumberOfGoals = 51, /* other settings here */ },
                    new Club() { FirstHalfSeasonNumberOfGoals = 33, SecondHalfSeasonNumberOfGoals = 49, /* other settings here */ },
                };
            }
        }
        // << radgridview-columns-custom-aggregate-functions-the_club_model_used_to_populate_the_itemssource_of_radgridview-cs

        // >> radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-cs
        public static class MedianAggregates
        {
            // Invoked when the SourceFiled of the AggregateFunction points to a property which Type is System.Int32
            public static object GetMedian<TSource>(IEnumerable<TSource> items, Func<TSource, int> selector)
            {
                IEnumerable<int> selectedValues = items.Select(selector).Cast<int>();
                return GetMedian(selectedValues.ToArray());
            }

            // Invoked when the SourceFiled of the AggregateFunction points to a property which Type is System.Double
            public static object GetMedian<TSource>(IEnumerable<TSource> items, Func<TSource, double> selector)
            {
                IEnumerable<double> selectedValues = items.Select(selector).Cast<double>();
                return GetMedian(selectedValues.ToArray());
            }

            // Invoked when the SourceFiled of the AggregateFunction points to a property which Type is System.Decimal
            public static object GetMedian<TSource>(IEnumerable<TSource> items, Func<TSource, decimal> selector)
            {
                IEnumerable<decimal> selectedValues = items.Select(selector).Cast<decimal>();
                return GetMedian(selectedValues.ToArray());
            }

            // Invoked in the following situations:
            // - when the SourceFiled of the AggregateFunction is not set
            // - when the corresponding data type is not supported (non numeric type)
            // - when no method overload for the corresponding Type is defined in this class
            public static object GetMedian<TSource, TProperty>(IEnumerable<TSource> items, Func<TSource, TProperty> selector)
            {
                throw new ArgumentException(string.Format("Please set the SourceField property of the {0} object. The property Type should be numeric (int, double, etc.)", nameof(MedianFunction)));
                // or implement custom logic that fetches whatever values you need
            }

            private static double GetMedian(int[] items)
            {
                Array.Sort(items);
                int mid = items.Length / 2;
                if (items.Length % 2 != 0)
                {
                    return items[mid];
                }
                return items.Length == 2 ? (items[0] + items[1]) / 2d : (items[mid - 1] + items[mid]) / 2d;
            }

            private static double GetMedian(double[] items)
            {
                Array.Sort(items);
                int mid = items.Length / 2;
                if (items.Length % 2 != 0)
                {
                    return items[mid];
                }
                return items.Length == 2 ? (items[0] + items[1]) / 2d : (items[mid - 1] + items[mid]) / 2d;
            }

            private static decimal GetMedian(decimal[] items)
            {
                Array.Sort(items);
                int mid = items.Length / 2;
                if (items.Length % 2 != 0)
                {
                    return items[mid];
                }
                return items.Length == 2 ? (items[0] + items[1]) / 2m : (items[mid - 1] + items[mid]) / 2m;
            }
        }
        // << radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-cs       
    }

    // >> radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-cs
    public class MedianFunction : EnumerableSelectorAggregateFunction
    {
        protected override string AggregateMethodName
        {
            get { return nameof(MedianAggregates.GetMedian); }
        }

        protected override Type ExtensionMethodsType
        {
            get
            {
                return typeof(MedianAggregates);
            }
        }
    }
    // << radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-cs

    // >> radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-cs
    public static class ClubModelAggregates
    {
        public static string SumGoalsPerHalfSeason<TSource>(IEnumerable<Club> clubs)
        {
            StringBuilder sb = new StringBuilder();
            double sum0 = 0, sum1 = 0;

            foreach (var club in clubs)
            {
                if (club.Period != null)
                {
                    sum0 += club.FirstHalfSeasonNumberOfGoals;
                    sum1 += club.SecondHalfSeasonNumberOfGoals;
                }
            }

            sb.Append("1st Half Season Total Goals: ");
            sb.Append(sum0);
            sb.Append(" ");
            sb.AppendLine();
            sb.Append("2nd Half Season Total Goals: ");
            sb.Append(sum1);

            return sb.ToString();
        }
    }
    // << radgridview-columns-custom-aggregate-functions-implementing_a_static_class_that_holds_the_aggregation_functions-cs

    // >> radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-cs
    public class CustomSumFunction : EnumerableAggregateFunction
    {
        protected override string AggregateMethodName
        {
            get { return nameof(ClubModelAggregates.SumGoalsPerHalfSeason); }
        }

        protected override Type ExtensionMethodsType
        {
            get
            {
                return typeof(ClubModelAggregates);
            }
        }
    }
    // << radgridview-columns-custom-aggregate-functions-implementing_a_custom_function_that_calculates_the_median_of_the_items-cs
}