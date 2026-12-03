using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Data;
using System.Globalization;
using Telerik.Windows.Controls.TransitionControl;

namespace WpfApplication.SamplesCS.TransitionControl
{
    public partial class HowToRadtransitionTransitionSelection : Window
    {
        public HowToRadtransitionTransitionSelection()
        {
            this.InitializeComponent();
        }

    }

    // >> radtransitioncontrol-how-to-radtransition-transition-selection-block_1-cs
    public class BooleanToTransitionConverter : IValueConverter
    {
        public TransitionProvider TransitionForward { get; set; }
        public TransitionProvider TransitionBackward { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is bool) || (bool)value)
            {
                return TransitionForward;
            }
            else
            {
                return TransitionBackward;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radtransitioncontrol-how-to-radtransition-transition-selection-block_1-cs

    public class WizzardPage
    {
        public int PageIndex { get; set; }
    }

    // >> radtransitioncontrol-how-to-radtransition-transition-selection-block_3-cs
    public class WizzardPageTransition : TransitionProvider
    {
        public TransitionProvider BackTransition { get; set; }
        public TransitionProvider ForwardTransition { get; set; }
        public override Transition CreateTransition(TransitionContext context)
        {
            WizzardPage oldPage = context.OldContent as WizzardPage;
            WizzardPage newPage = context.CurrentContent as WizzardPage;
            if (oldPage == null || newPage == null)
            {
                return null;
            }
            else if (newPage.PageIndex > oldPage.PageIndex)
            {
                return this.ForwardTransition.CreateTransition(context);
            }
            else
            {
                return this.BackTransition.CreateTransition(context);
            }
        }
    }
    // << radtransitioncontrol-how-to-radtransition-transition-selection-block_3-cs

}