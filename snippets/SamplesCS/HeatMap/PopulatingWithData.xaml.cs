using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.HeatMap
{
    public partial class PopulatingWithData : Window
    {
        public PopulatingWithData()
        {
            this.InitializeComponent();
        }
    }

    // >> radheatmap-populating-with-data-example_1_setting_up_the_model_and_viewmodel-cs
    public class TempInfo
    {
        public DateTime Year { get; set; }
        public string Month { get; set; }
        public double Temperature { get; set; }
        public double Rain { get; set; }
    }

    public class ViewModel
    {
        private ObservableCollection<TempInfo> tempInfos;

        public ObservableCollection<TempInfo> TempInfos
        {
            get
            {
                if (this.tempInfos == null)
                {
                    this.tempInfos = this.GenerateTempInfos();
                }

                return this.tempInfos;
            }
        }

        private ObservableCollection<TempInfo> GenerateTempInfos()
        {
            DateTime date = DateTime.Today;
            var infos = new ObservableCollection<TempInfo>()
                   {
                       new TempInfo() { Year = date, Month = "Apr", Temperature = 17, Rain = 8.8},
                       new TempInfo() { Year = date, Month = "May", Temperature = 20, Rain = 6.25},

                       new TempInfo() { Year = date.AddYears(1), Month = "Jan", Temperature = 5, Rain=10.3},
                       new TempInfo() { Year = date.AddYears(1), Month = "Feb", Temperature = 13, Rain = 9.8},
                       new TempInfo() { Year = date.AddYears(1), Month = "Mar", Temperature = 21, Rain = 9.6},

                       new TempInfo() { Year = date.AddYears(2), Month = "Jan", Temperature = 14, Rain = 11.5},
                       new TempInfo() { Year = date.AddYears(2), Month = "Feb", Temperature = 19, Rain = 7.5},
                       new TempInfo() { Year = date.AddYears(2), Month = "Mar", Temperature = 17, Rain = 10.1},
                   };

            return infos;
        }
    }
    // << radheatmap-populating-with-data-example_1_setting_up_the_model_and_viewmodel-cs
}