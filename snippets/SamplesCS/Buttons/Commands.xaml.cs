using System;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class Commands : Window
    {
        public Commands()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-commands-block_1-cs
        public class SampleViewModel
        {
            public SampleViewModel()
            {
                MyCommand = new DelegateCommand(OnCommandExecuted);
            }
            public ICommand MyCommand { get; set; }

            private void OnCommandExecuted(object obj)
            {
                MessageBox.Show("MyCommand Executed");
            }
        }
        // << radbuttons-commands-block_1-cs

        // >> radbuttons-commands-block_2-cs
        public void Example()
        {
            InitializeComponent();
            this.DataContext = new SampleViewModel();
        }
        // << radbuttons-commands-block_2-cs
    }
}