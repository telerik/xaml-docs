using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TroubleshootingSumAggregate : Window
    {
        private RadGridView playersGrid;

        public class Player
        {
            public int Number { get; set; }
        }

        public TroubleshootingSumAggregate()
        {
            this.InitializeComponent();

            // >> radgridview-troubleshooting-sum-aggregate-solution-cs
            var aggregate = new AggregateFunction<Player, int>()
            {
                AggregationExpression = players => players.Select(x => x.Number).Sum()
            };
            playersGrid.Columns[0].AggregateFunctions.Add(aggregate);
            // << radgridview-troubleshooting-sum-aggregate-solution-cs
        }
    }
}