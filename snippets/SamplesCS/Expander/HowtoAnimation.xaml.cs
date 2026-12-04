using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Animation;
using System.Windows;

namespace WpfApplication.SamplesCS.Expander
{
    public partial class HowtoAnimation : Window
    {
        public HowtoAnimation()
        {
            this.InitializeComponent();
        }

        private RadExpander radExpander = new RadExpander();

        private void Block2Method()
        {
            // >> radexpander-howto-animation-example_2_disabling_animation_in_code-cs
            AnimationManager.SetIsAnimationEnabled(this.radExpander, false);
            // << radexpander-howto-animation-example_2_disabling_animation_in_code-cs
        }
    }
}