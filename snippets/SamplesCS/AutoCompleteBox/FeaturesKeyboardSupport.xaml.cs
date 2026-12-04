using System;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-features-keyboard-support-example_1_overriding_the_handlekeydown_method-cs
        public class CustomAutoCompleteBox : RadAutoCompleteBox
        {
            protected override bool HandleKeyDown(Key systemKey)
            {
                if (systemKey == Key.Tab)
                {
                    base.HandleKeyDown(systemKey);
                    return false;
                }

                return base.HandleKeyDown(systemKey);
            }
        }
        // << radautocompletebox-features-keyboard-support-example_1_overriding_the_handlekeydown_method-cs


    }
    // >> radautocompletebox-features-keyboard-support-example_2_using_the_highlightedindex_property_in_the_handlekeydown_method-cs
    public class CustomAutoCompleteBox : RadAutoCompleteBox
    {
        protected override bool HandleKeyDown(Key systemKey)
        {
            if (systemKey == Key.PageDown)
            {
                this.HighlightedIndex += 10;
                return true;
            }

            if (systemKey == Key.PageUp)
            {
                this.HighlightedIndex -= 10;
                return true;
            }

            return base.HandleKeyDown(systemKey);
        }
    }
    // << radautocompletebox-features-keyboard-support-example_2_using_the_highlightedindex_property_in_the_handlekeydown_method-cs
}