---
title: RadOpenFolderDialog
page_title: RadOpenFolderDialog
description: Check our &quot;RadOpenFolderDialog&quot; documentation article for the RadFileDialogs {{ site.framework_name }} control.
components: ["filedialogs"]
slug: radfiledialogs-radopenfolderdialog
tags: open,folder,dialog
published: True
position: 2
---

# RadOpenFolderDialog

__RadOpenFolderDialog__ is a modal dialog box that allows you to specify one or multiple folder names to open.

>caption RadOpenFolderDialog in single selection mode

![{{ site.framework_name }} RadFileDialogs RadOpenFolderDialog in single selection mode](images/radopenfolderdialog-01.png)

## Showing the Dialog

To show the dialog call its __ShowDialog__ method. If a valid folder is opened when you press OK, the __DialogResult__ property will return True and the __FileName__, and __FileNames__ properties will be set. You can use FileName and FileNames to get the names of the selected folders.

> Note that when the ShowDialog method is called the UI of the host application will freeze until the dialog closes.

__Example 1: Show a open folder dialog__
<snippet id='radfiledialogs-dialog-controls-radopenfolderdialog-example_1_show_a_open_folder_dialog-cs' />


> The __Owner__ property holds a reference of the Window which owned the dialog. Before calling the __ShowDialog()__ method, the __Owner__ property should be set to ensure correct behavior. Ownership is established when this property is set. 

## Enabling Multiple Selection

The dialog supports single and multiple selection modes. By default you can select only one folder at a time. To alter this you can set the __Multiselect__ property of RadOpenFolderDialog.

__Example 3: Enable multiple selection__
<snippet id='radfiledialogs-dialog-controls-radopenfolderdialog-example_3_enable_multiple_selection-cs' />


>caption Multiple selection

![{{ site.framework_name }} RadFileDialogs Multiple selection](images/radopenfolderdialog-02.png)

## Working with the Selected Folders

You can get the paths of the selected folders via the __FileName__ and __FileNames__ properties. Note that the properties are empty until the DialogResult is valid. When you open folder(s) the properties will return the corresponding directory paths.

You can get only the name of the selected folders, without the full path, via the __SafeFileNames__ collection property.

__Example 3: Get the selected folder names__
<snippet id='radfiledialogs-dialog-controls-radopenfolderdialog-example_3_get_the_selected_folder_names-cs' />


The __FileName__ property can be set manually. This will change the value displayed in the selected file autocomplete box area. Note that setting this won't change the selected item in the list with the files.

## Selecting a Folder with RadFilePathPicker

To select a folder through a `RadFilePathPicker`, set its `DialogType` property to `OpenFolder`. The picker then opens a `RadOpenFolderDialog` instead of the default `RadOpenFileDialog`.

Add the picker to an existing WPF window:

```xaml
<telerik:RadFilePathPicker
    xmlns:telerik="http://schemas.telerik.com/2008/xaml/presentation"
    Name="folderPicker"
    DialogType="OpenFolder" />
```

After you select a folder and confirm the dialog, read its path from the picker's `FilePath` property. For example, use `folderPicker.FilePath` in the window's code-behind.

For the required packages and assembly references, see [getting started with RadFilePathPicker]({%slug radfilepathpicker-getting-started%}). For other options, see the [picker dialog types]({%slug radfilepathpicker-dialog-types%}).

## Saving the Last Used Directory

You can save the last used directory by setting the __RestoreDirectory__ property of the RadOpenFolderDialog. After setting this property to __True__ and opening a folder the __InitialDirectory__ of this RadOpenFolderDialog instance will be set to the parent of the opened folder.

__Example 4: Set RestoreDirectory property__
<snippet id='radfiledialogs-dialog-controls-radopenfolderdialog-example_4_set_restoredirectory_property-cs' />


## See Also
* [Visual Structure]({%slug radfiledialogs-visual-structure%})
* [RadOpenFileDialog]({%slug radfiledialogs-radopenfiledialog%})
* [RadSaveFileDialog]({%slug radfiledialogs-radsavefiledialog%})
* [Events]({%slug radfiledialogs-events%})
