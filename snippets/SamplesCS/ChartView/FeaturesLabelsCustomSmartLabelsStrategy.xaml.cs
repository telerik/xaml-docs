using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesLabelsCustomSmartLabelsStrategy : Window
    {
        public FeaturesLabelsCustomSmartLabelsStrategy()
        {
            this.InitializeComponent();
        }

        public class CustomSmartLabelStrategy : ChartSmartLabelsStrategyBase
        {

        }

        // >> radchartview-features-labels-custom-smart-labels-strategy-example_1_defining_view_models-cs
        public class PlotInfo
        {
            public string XCat { get; set; }
            public double YVal { get; set; }
        }
        public class MainViewModel
        {
            public ObservableCollection<PlotInfo> Data { get; set; }
            Random rnd = new Random();
            public MainViewModel()
            {
                Data = new ObservableCollection<PlotInfo>();
                for (int i = 0; i < 100; i++)
                {
                    PlotInfo dataPoint = new PlotInfo();
                    dataPoint.XCat = "x" + i;
                    dataPoint.YVal = rnd.Next(20, 50);
                    Data.Add(dataPoint);
                }
            }
        }
        // << radchartview-features-labels-custom-smart-labels-strategy-example_1_defining_view_models-cs


        class WrapperClass
        {
            RadCartesianChart chart;
            object DataContext;

            // >> radchartview-features-labels-custom-smart-labels-strategy-example_4_setting_the_customsmartlabelstrategy-cs
            public void SetDataContext()
            {
                this.DataContext = new MainViewModel();
                chart.SmartLabelsStrategy = new CustomSmartLabelStrategy();
            }
            // << radchartview-features-labels-custom-smart-labels-strategy-example_4_setting_the_customsmartlabelstrategy-cs
        }


        // >> radchartview-features-labels-custom-smart-labels-strategy-example_3_defining_radcartesianchart_in_xaml-xaml
        public partial class MainWindow : Window
        {
            public void SetWindowDataContext()
            {
                this.DataContext = new MainViewModel();
            }
        }
        // << radchartview-features-labels-custom-smart-labels-strategy-example_3_defining_radcartesianchart_in_xaml-xaml
    }
    // >> radchartview-features-labels-custom-smart-labels-strategy-example_1_defininig_custom_smart_label_strategy_class-cs
    public class CustomSmartLabelStrategy : ChartSmartLabelsStrategyBase
    {
        protected override void CalculateLabelsPositions(RadRect plotAreaClip, ReadOnlyCollection<ChartSeriesLabelPositionInfo> labelPositionInfos)
        {
            base.CalculateLabelsPositions(plotAreaClip, labelPositionInfos);
        }
    }
    // << radchartview-features-labels-custom-smart-labels-strategy-example_1_defininig_custom_smart_label_strategy_class-cs

    class WrapperClass3
    {
        // >> radchartview-features-labels-custom-smart-labels-strategy-example_4_creating_custom_chartsmartlabelsstrategybase-cs
        public class CustomSmartLabelStrategy : ChartSmartLabelsStrategyBase
        {
            protected override void CalculateLabelsPositions(RadRect plotAreaClip, ReadOnlyCollection<ChartSeriesLabelPositionInfo> labelPositionInfos)
            {
                if (labelPositionInfos.Count == 0)
                {
                    return;
                }

                LineSeries firstSeries = labelPositionInfos[0].DataPoint.Presenter as LineSeries;

                for (int i = 0; i < labelPositionInfos.Count; i++)
                {
                    var label = labelPositionInfos[i];
                    int index = label.DataPoint.CollectionIndex;

                    RadRect finalSlot = label.DefaultLayoutSlot;
                    foreach (RadRect slot in GetSlots(label.DataPoint.LayoutSlot, label.DefaultLayoutSlot, plotAreaClip))
                    {
                        finalSlot = AlignToPlotArea(slot, plotAreaClip);
                        if (!IntersectsPreviousLabels(finalSlot, labelPositionInfos, i) && !IntersectsPointMarks(finalSlot, labelPositionInfos))
                        {
                            break;
                        }
                    }
                    if (i + 1 == labelPositionInfos.Count)
                    {
                        finalSlot.X -= 40;
                        finalSlot.Y += 20;
                        labelPositionInfos[i].FinalLayoutSlot = finalSlot;
                    }
                    else
                    {
                        labelPositionInfos[i].FinalLayoutSlot = finalSlot;
                    }
                }
            }

            private static RadRect AlignToPlotArea(RadRect slot, RadRect plotAreaClip)
            {
                slot.X = Math.Min(slot.X, plotAreaClip.Right - slot.Width);
                slot.X = Math.Max(slot.X, plotAreaClip.X);
                slot.Y = Math.Min(slot.Y, plotAreaClip.Bottom - slot.Height);
                slot.Y = Math.Max(slot.Y, plotAreaClip.Y);
                slot.Y -= 10;
                slot.X += 25;
                return slot;
            }

            private bool IntersectsPreviousLabels(RadRect slot, ReadOnlyCollection<ChartSeriesLabelPositionInfo> labelPositionInfos, int index)
            {
                for (int i = index - 1; i >= 0; i--)
                {
                    if (slot.IntersectsWith(labelPositionInfos[i].FinalLayoutSlot))
                        return true;
                }
                return false;
            }

            private bool IntersectsPointMarks(RadRect slot, ReadOnlyCollection<ChartSeriesLabelPositionInfo> labelPositionInfos)
            {
                for (int i = 0; i < labelPositionInfos.Count; i++)
                {
                    RadRect pointMark = labelPositionInfos[i].DataPoint.LayoutSlot;
                    pointMark.Width = Math.Max(1, pointMark.Width);
                    pointMark.Height = Math.Max(1, pointMark.Width);

                    if (slot.IntersectsWith(pointMark))
                        return true;
                }
                return false;
            }

            private IEnumerable<RadRect> GetSlots(RadRect pointMark, RadRect label, RadRect plotAreaClip)
            {
                double offset = -label.Height - 3;
                int step = 1;

                for (int i = 0; ; i++)
                {
                    double top = pointMark.Center.Y + offset + (i * step);
                    if (top > plotAreaClip.Bottom || top < plotAreaClip.Y)
                    {
                        break;
                    }

                    yield return new RadRect(pointMark.Center.X - (label.Width / 2), top, label.Width, label.Height);
                }

                for (int i = 0; ; i++)
                {
                    double top = pointMark.Center.Y + offset - (-i * step);
                    if (top > plotAreaClip.Bottom || top < plotAreaClip.Y)
                    {
                        break;
                    }

                    yield return new RadRect(pointMark.Center.X - (label.Width / 2), top, label.Width, label.Height);
                }
                yield return label;
            }
        }
        // << radchartview-features-labels-custom-smart-labels-strategy-example_4_creating_custom_chartsmartlabelsstrategybase-cs
    }
}