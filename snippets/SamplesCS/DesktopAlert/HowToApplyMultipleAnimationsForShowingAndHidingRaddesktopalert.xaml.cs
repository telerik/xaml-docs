using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Animation;
using System.Windows;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class HowToApplyMultipleAnimationsForShowingAndHidingRaddesktopalert : Window
    {
        public HowToApplyMultipleAnimationsForShowingAndHidingRaddesktopalert()
        {
            this.InitializeComponent();
        }

        private RadDesktopAlertManager AnimationGroupManager;

        void ApplyAnimations()
        {
            // >> raddesktopalert-how-to-apply-multiple-animations-for-showing-and-hiding-raddesktopalert-applying_animationgroup-cs
            AnimationGroup groupIn = new AnimationGroup();
            groupIn.Children.Add(new FadeAnimation() { Direction = AnimationDirection.In });
            groupIn.Children.Add(new ScaleAnimation() { Direction = AnimationDirection.In, MinScale = 0.9 });
            AnimationGroup groupOut = new AnimationGroup();
            groupOut.Children.Add(new FadeAnimation() { Direction = AnimationDirection.Out });
            groupOut.Children.Add(new ScaleAnimation() { Direction = AnimationDirection.Out, MinScale = 0.9 });
            this.AnimationGroupManager.ShowAnimation = groupIn;
            this.AnimationGroupManager.HideAnimation = groupOut;
            // << raddesktopalert-how-to-apply-multiple-animations-for-showing-and-hiding-raddesktopalert-applying_animationgroup-cs
        }
    }
}