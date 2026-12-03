---
title: Wrap Text in Column Header
page_title: Wrap Text in Column Header
description: Learn how to wrap RadGridView column header text in Telerik UI for WPF with HeaderTextWrapping or a custom TextBlock header.
components: ["gridview"]
slug: gridview-howto-wrap-text-column-header
tags: wrap,text,in,column,header
published: True
position: 8
---

# Wrap the Text in the Column Header

Wrap column header text in `RadGridView` to display long headings on multiple lines. Use `HeaderTextWrapping` for text headers, or a `TextBlock` for custom header content.

The following image shows a column header with text on multiple lines:

![Telerik UI for {{ site.framework_name }} RadGridView with wrapped multi-line text in a column header](images/gridview_how_to_multiline_header.png)

The XAML examples assume an existing `RadGridView`. For project setup and required references, follow [Getting Started with RadGridView]({%slug gridview-getting-started2%}).

## Set Header Text Wrapping

Use the column's `HeaderTextWrapping` property for text headers. This property is available starting with R2 2016 and avoids the need for a custom header element.

Apply the header settings to a column in your existing `RadGridView`:

<snippet id='radgridview-columns-how-to-wrap-text-column-header-block_1-xaml' />

If the header stays on one line, check the column's `Width`. The default `SizeToHeader` sizing mode sizes the column to its header text. Set a fixed width that is narrower than the unwrapped heading to allow the text to wrap. See [Controlling Columns Width]({%slug gridview-setting-columns-width%}) for sizing options.

For alignment, trimming, and other header settings, see [Column Headers: Text Properties]({%slug gridview-columns-column-headers%}#text-properties).

## Use a TextBlock Header

Use a `TextBlock` when you need custom header content. The column's `Header` property is of type `object`, so it accepts a `TextBlock` instead of a text value.

Set the `TextBlock.TextWrapping` property on the element assigned to the column's `Header`:

<snippet id='radgridview-columns-how-to-wrap-text-column-header-block_2-xaml' />

>important If another control uses the column's `Header` as its content, do not reuse the same `TextBlock` instance. This includes the checkboxes in the [Control Panel]({%slug gridview-overview-controlpanel%}) example. Create a separate `TextBlock` or use a converter that returns only its `Text` value.

A WPF UI element cannot have two parents. If a column header already displays the `TextBlock`, a checkbox cannot display that same instance. The following alternatives replace the checkbox template in the Control Panel example.

### Create a Separate TextBlock

If each column header is a `TextBlock`, create another `TextBlock` in the checkbox and bind its `Text` to the header's `Text`. Each checkbox gets its own element, and its text updates when the header text changes.

```xaml
<ListBox.ItemTemplate>
    <DataTemplate>
        <CheckBox IsChecked="{Binding IsVisible, Mode=TwoWay}">
            <TextBlock Text="{Binding Header.Text, Mode=OneWay}" />
        </CheckBox>
    </DataTemplate>
</ListBox.ItemTemplate>
```

This approach copies the text, not the original element's formatting or other properties. Set any desired formatting on the new `TextBlock`.

### Use a Converter

If the columns use a mix of `TextBlock` and string headers, use a converter to provide text to the checkbox instead of the original element. Add the following class to your WPF project:

```csharp
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SampleApp
{
    public class HeaderTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var textBlock = value as TextBlock;
            if (textBlock != null)
            {
                return textBlock.Text;
            }

            var text = value as string;
            if (text != null)
            {
                return text;
            }

            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
```

In the XAML file that defines the Control Panel, add a namespace declaration for the class and register the converter in the window's resources. Replace `SampleApp` with the namespace of your converter.

```xaml
<!-- Add this declaration to the Window element. -->
xmlns:local="clr-namespace:SampleApp"
```

```xaml
<Window.Resources>
    <local:HeaderTextConverter x:Key="HeaderTextConverter" />
</Window.Resources>
```

If the window already has a `Window.Resources` section, add only the converter resource to it. Then replace the checkbox template in the Control Panel example:

```xaml
<ListBox.ItemTemplate>
    <DataTemplate>
        <CheckBox Content="{Binding Header, Mode=OneWay, Converter={StaticResource HeaderTextConverter}}"
                  IsChecked="{Binding IsVisible, Mode=TwoWay}" />
    </DataTemplate>
</ListBox.ItemTemplate>
```

The converter handles `TextBlock` and string headers. For other header types, adapt the converter to return suitable text. The binding re-evaluates when `Header` changes, but not when only the existing `TextBlock.Text` changes. Use the separate `TextBlock` approach if the header text must update dynamically.

## See Also
 * [Column Headers]({%slug gridview-columns-column-headers%})
 * [Foreground color does not change in a custom header]({%slug gridview-troubleshooting-styling-custom-header%})