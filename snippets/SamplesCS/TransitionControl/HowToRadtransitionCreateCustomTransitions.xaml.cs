using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Effects;
using Telerik.Windows.Controls.TransitionEffects;
using Telerik.Windows.Controls.TransitionControl;

namespace WpfApplication.SamplesCS.TransitionControl
{
    public partial class HowToRadtransitionCreateCustomTransitions : Window
    {
        public HowToRadtransitionCreateCustomTransitions()
        {
            this.InitializeComponent();
        }

    }
}
namespace WpfApplication.SamplesCS.TransitionControl.Scenario1
{
    // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_1-cs
    public class CircleRevealTransitionEffect : BaseTransitionEffect
    {
        protected override PixelShader LoadShader()
        {
            return new PixelShader();
        }
    }
    // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_1-cs
}
namespace WpfApplication.SamplesCS.TransitionControl.Scenario2
{
    // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_2-cs
    public class CircleRevealTransitionEffect : BaseTransitionEffect
    {
        protected override PixelShader LoadShader()
        {
            PixelShader pixelShader = new PixelShader();
            pixelShader.UriSource = TransitionEffect.PackUri<CircleRevealTransitionEffect>("CustomTransitions/CircleRevealTransitionEffect.ps");
            return pixelShader;
        }
    }
    // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_2-cs
}
namespace WpfApplication.SamplesCS.TransitionControl.Scenario3
{
    public class ShaderTransitionProvider
    { }

    // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_3-cs
    public class CircleRevealTransition : ShaderTransitionProvider
    {
    }
    // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_3-cs
}
namespace WpfApplication.SamplesCS.TransitionControl.Scenario4
{
    using WpfApplication.SamplesCS.TransitionControl.Scenario2;

    // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_4-cs
    public class CircleRevealTransition : ShaderTransitionProvider
    {
        protected override TransitionEffect CreateTransitionEffect()
        {
            return new CircleRevealTransitionEffect();
        }
    }
    // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_4-cs
}
namespace WpfApplication.SamplesCS.TransitionControl.Scenario56
{
    public partial class CircleRevealTransitionEffect : BaseTransitionEffect
    {
        protected override PixelShader LoadShader()
        {
            return new PixelShader();
        }

        // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_5-cs
        public static readonly DependencyProperty FuzzyAmountProperty =
            DependencyProperty.Register("FuzzyAmount",
                                            typeof(double),
                                            typeof(CircleRevealTransitionEffect),
                                            new PropertyMetadata(0.1, ShaderEffect.PixelShaderConstantCallback(1)));
        public double FuzzyAmount
        {
            get
            {
                return (double)this.GetValue(FuzzyAmountProperty);
            }
            set
            {
                this.SetValue(FuzzyAmountProperty, value);
            }
        }
        // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_5-cs

        // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_6-cs
        public CircleRevealTransitionEffect()
        {
            base.UpdateShaderValue(FuzzyAmountProperty);
        }
        // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_6-cs
    }
}
namespace WpfApplication.SamplesCS.TransitionControl.Scenario78
{
    using WpfApplication.SamplesCS.TransitionControl.Scenario56;

    public class CircleRevealTransition : MyBaseTransitionEffect
    {
        // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_7-cs
        public double FuzzyAmount
        {
            get;
            set;
        }
        // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_7-cs

        // >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_8-cs
        protected override ShaderEffect CreateTransitionEffect()
        {
            CircleRevealTransitionEffect effect = new CircleRevealTransitionEffect();
            effect.FuzzyAmount = this.FuzzyAmount;
            return effect;
        }
        // << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_8-cs
    }
    public class MyBaseTransitionEffect
    {
        protected virtual ShaderEffect CreateTransitionEffect()
        {
            return null;
        }
    }
}