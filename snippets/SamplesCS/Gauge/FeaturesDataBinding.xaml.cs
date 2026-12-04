using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Gauge;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.Gauge
{
    public partial class FeaturesDataBinding : Window
    {
        public FeaturesDataBinding()
        {
            this.InitializeComponent();
        }

        // >> radgauge-features-data-binding-block_2-cs
        public void DataBindingSample()
        {
            ObservableCollection<double> values = new ObservableCollection<double>()
            {
                10,15,25,17,40,50,60,70,25,15,5,10,12,18,29,37,92
            };
            this.radialBar.ValueSource = values;
        }
        // << radgauge-features-data-binding-block_2-cs

        // >> radgauge-features-data-binding-block_3-cs
        private void StartPlayback()
        {
            this.radialBar.StartPlayback();
        }
        // << radgauge-features-data-binding-block_3-cs

        // >> radgauge-features-data-binding-block_4-cs
        private void StopPlayback()
        {
            this.radialBar.StopPlayback();
        }
        // << radgauge-features-data-binding-block_4-cs

        // >> radgauge-features-data-binding-block_5-cs
        private void MoveNext()
        {
            this.radialBar.MoveNext();
        }
        // << radgauge-features-data-binding-block_5-cs

        // >> radgauge-features-data-binding-block_6-cs
        private void MovePrevious()
        {
            this.radialBar.MovePrevious();
        }
        // << radgauge-features-data-binding-block_6-cs

        // >> radgauge-features-data-binding-block_7-cs
        public void SetDataBindingSample()
        {
            List<PlaybackData> values = new List<PlaybackData>
            {
                new PlaybackData() {Value= 10, Duration=TimeSpan.FromMilliseconds(500.0)},
                new PlaybackData() {Value= 15, Duration=TimeSpan.FromMilliseconds(1000.0)},
                new PlaybackData() {Value= 25, Duration=TimeSpan.FromMilliseconds(250.0)},
                new PlaybackData() {Value= 17, Duration=TimeSpan.FromMilliseconds(250.0)},
                new PlaybackData() {Value= 40, Duration=TimeSpan.FromMilliseconds(250.0)},
                new PlaybackData() {Value= 50, Duration=TimeSpan.FromMilliseconds(250.0)},
                new PlaybackData() {Value= 60, Duration=TimeSpan.FromMilliseconds(500.0)},
                new PlaybackData() {Value= 70, Duration=TimeSpan.FromMilliseconds(125.0)},
                new PlaybackData() {Value= 25, Duration=TimeSpan.FromMilliseconds(125.0)},
                new PlaybackData() {Value= 15, Duration=TimeSpan.FromMilliseconds(500.0)},
                new PlaybackData() {Value= 5, Duration=TimeSpan.FromMilliseconds(1000.0)},
                new PlaybackData() {Value= 10, Duration=TimeSpan.FromMilliseconds(500.0)},
                new PlaybackData() {Value= 12, Duration=TimeSpan.FromMilliseconds(500.0)},
                new PlaybackData() {Value= 18, Duration=TimeSpan.FromMilliseconds(250.0)},
                new PlaybackData() {Value= 93, Duration=TimeSpan.FromMilliseconds(250.0)},
                new PlaybackData() {Value= 66, Duration=TimeSpan.FromMilliseconds(500.0)},
                new PlaybackData() {Value= 30, Duration=TimeSpan.FromMilliseconds(500.0)},
            };
            this.radialBar.ValueSource = values;
        }
        // << radgauge-features-data-binding-block_7-cs
    }
}