Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Breadcrumb
    Public Partial Class FeaturesDatabinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbreadcrumb-features-databinding-block_1-vb
        Public Class ExplorerItem
            Public Property Header As String
            Public Property PreviewHeader As String
            Public Property Path As String
            Public Property IconPath As ImageSource
        End Class
        ' << radbreadcrumb-features-databinding-block_1-vb


        Public Class MainClass

            ' >> radbreadcrumb-features-databinding-block_2-vb
            Public Class MainViewModel
                Public Property Items As ObservableCollection(Of ExplorerItem)
                Public Property Header As String
                Public Sub New()
                    Dim isc As ImageSourceConverter = New ImageSourceConverter()
                    Header = "MyComputer"
                    Items = New ObservableCollection(Of ExplorerItem)()
                    Dim personalInfo As ExplorerItem = New ExplorerItem() With {
    .Header = "Personal Folders",
    .IconPath = CType(isc.ConvertFromString("../../Images/1PersonalFolders.png"), ImageSource),
    .Path = "PersonalFolders"
}
                    Items.Add(personalInfo)
                    Dim programFiles As ExplorerItem = New ExplorerItem() With {
    .Header = "Program Files",
    .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
    .Path = "ProgramFiles"
}
                    Items.Add(programFiles)
                    Dim programFiles86 As ExplorerItem = New ExplorerItem() With {
    .Header = "Program Files(86)",
    .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
    .Path = "ProgramFiles(86)"
}
                    Items.Add(programFiles86)
                    Dim downloads As ExplorerItem = New ExplorerItem() With {
    .Header = "Downloads",
    .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
    .Path = "Downloads"
}
                    Items.Add(downloads)
                    Dim localHard As ExplorerItem = New ExplorerItem() With {
    .Header = "Local Disk (C:)",
    .Path = "LocalDisk(C:)",
    .IconPath = CType(isc.ConvertFromString("../../Images/HardDrive16.png"), ImageSource)
}
                    Items.Add(localHard)
                    Dim localHard2 As ExplorerItem = New ExplorerItem() With {
    .Header = "Local Disk (D:)",
    .Path = "LocalDisk(D:)",
    .IconPath = CType(isc.ConvertFromString("../../Images/HardDrive16.png"), ImageSource)
}
                    Items.Add(localHard2)
                    Dim desktop As ExplorerItem = New ExplorerItem() With {
    .Header = "Desktop",
    .Path = "Desktop",
    .IconPath = CType(isc.ConvertFromString("../../Images/Desktop.png"), ImageSource)
}
                    Items.Add(desktop)
                End Sub
            End Class
            ' << radbreadcrumb-features-databinding-block_2-vb
        End Class


        Public Class MainClass2
            ' >> radbreadcrumb-features-databinding-block_4-vb
            Public Class ExplorerItem
                Public Property Header As String
                Public Property PreviewHeader As String
                Public Property Path As String
                Public Property IconPath As ImageSource
                Public Property Children As ObservableCollection(Of ExplorerItem)
                Public Sub New()
                    Children = New ObservableCollection(Of ExplorerItem)()
                End Sub
            End Class
            ' << radbreadcrumb-features-databinding-block_4-vb

            ' >> radbreadcrumb-features-databinding-block_5-vb
            Public Class MainViewModel
                Public Property Items As ObservableCollection(Of ExplorerItem)
                Public Property Root As ExplorerItem
                Public Sub New()
                    Items = New ObservableCollection(Of ExplorerItem)()
                    LoadItems()
                End Sub
                Public Sub LoadItems()
                    Dim isc As ImageSourceConverter = New ImageSourceConverter()
                    Dim personalInfo As ExplorerItem = New ExplorerItem() With {
    .Header = "Personal Folders",
    .IconPath = CType(isc.ConvertFromString("../../Images/1PersonalFolders.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        New ExplorerItem() With {
            .Header = "Deleted Items(6)",
            .IconPath = CType(isc.ConvertFromString("../../Images/2DeletedItems.png"), ImageSource),
            .Path = "DeletedItems"
        },
        New ExplorerItem() With {
            .Header = "Drafts",
            .IconPath = CType(isc.ConvertFromString("../../Images/3Drafts.png"), ImageSource),
            .Path = "Drafts"
        },
        New ExplorerItem() With {
            .Header = "Inbox(14)",
            .IconPath = CType(isc.ConvertFromString("../../Images/4Inbox.png"), ImageSource),
            .Path = "Inbox",
                                              .Children = New ObservableCollection(Of ExplorerItem)() From {
              New ExplorerItem() With {
                    .Header = "Folders",
                    .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
                    .Path = "Folders"
                }
             }
            },
        New ExplorerItem() With {
            .Header = "Junk E-mails",
            .IconPath = CType(isc.ConvertFromString("../../Images/junk.png"), ImageSource),
            .Path = "JunkEmails"
        },
        New ExplorerItem() With {
            .Header = "Outbox",
            .IconPath = CType(isc.ConvertFromString("../../Images/outbox.png"), ImageSource),
            .Path = "Outbox"
        },
        New ExplorerItem() With {
            .Header = "Sent Items",
            .IconPath = CType(isc.ConvertFromString("../../Images/sent.png"), ImageSource),
            .Path = "SentItems"
        },
        New ExplorerItem() With {
            .Header = "Search Folder",
            .IconPath = CType(isc.ConvertFromString("../../Images/searchFolder.png"), ImageSource),
            .Path = "SearchFolder",
                                              .Children = New ObservableCollection(Of ExplorerItem)() From {
              New ExplorerItem() With {
                    .Header = "From Follow up",
                    .IconPath = CType(isc.ConvertFromString("../../Images/search.png"), ImageSource),
                    .Path = "FromFollowup"
                },
              New ExplorerItem() With {
                    .Header = "Large Mail",
                    .IconPath = CType(isc.ConvertFromString("../../Images/search.png"), ImageSource),
                    .Path = "LargeMail"
                },
              New ExplorerItem() With {
                    .Header = "Unread Mail",
                    .IconPath = CType(isc.ConvertFromString("../../Images/search.png"), ImageSource),
                    .Path = "UnreadMail"
                }
             }
            }
       },
    .Path = "PersonalFolders"
}
                    Dim programFiles As ExplorerItem = New ExplorerItem() With {
    .Header = "Program Files",
    .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        New ExplorerItem() With {
            .Header = "Microsoft",
            .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
            .Path = "Microsoft"
        },
        New ExplorerItem() With {
            .Header = "Microsoft.NET",
            .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
            .Path = "Microsoft.NET"
        },
                                    New ExplorerItem() With {
         .Header = "Internet Explorer",
         .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
         .Path = "InternetExplorer",
         .Children = New ObservableCollection(Of ExplorerItem)() From {
                       New ExplorerItem() With {
                    .Header = "SIGNUP",
                    .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
                    .Path = "SIGNUP"
                }
                      }
        }
       },
    .Path = "ProgramFiles"
}
                    Dim programFiles86 As ExplorerItem = New ExplorerItem() With {
    .Header = "Program Files(86)",
    .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        New ExplorerItem() With {
            .Header = "Microsoft",
            .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
            .Path = "Microsoft"
        },
        New ExplorerItem() With {
            .Header = "Microsoft.NET",
            .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
            .Path = "Microsoft.NET"
        },
                                    New ExplorerItem() With {
         .Header = "Skype",
         .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
         .Path = "Skype",
         .Children = New ObservableCollection(Of ExplorerItem)() From {
                       New ExplorerItem() With {
                    .Header = "Phone",
                    .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
                    .Path = "Phone"
                },
                       New ExplorerItem() With {
                    .Header = "Toolbars",
                    .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
                    .Path = "Toolbars"
                },
                       New ExplorerItem() With {
                    .Header = "Plugin Manager",
                    .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
                    .Path = "PluginManager"
                }
                      }
        },
                                    New ExplorerItem() With {
         .Header = "Notepad++",
         .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
         .Path = "Notepad++",
         .Children = New ObservableCollection(Of ExplorerItem)() From {
                       New ExplorerItem() With {
                    .Header = "localization",
                    .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
                    .Path = "localization"
                },
                       New ExplorerItem() With {
                    .Header = "plugins",
                    .IconPath = CType(isc.ConvertFromString("../../Images/junk.png"), ImageSource),
                    .Path = "plugins"
                }
                      }
        }
       },
    .Path = "ProgramFiles(86)"
}
                    Dim downloads As ExplorerItem = New ExplorerItem() With {
    .Header = "Downloads",
    .IconPath = CType(isc.ConvertFromString("../../Images/folder2.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        New ExplorerItem() With {
            .Header = "Music",
            .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
            .Path = "Music"
        },
        New ExplorerItem() With {
            .Header = "Movies",
            .IconPath = CType(isc.ConvertFromString("../../Images/folder.png"), ImageSource),
            .Path = "Movies"
        }
       },
    .Path = "Downloads"
}
                    Dim localHard As ExplorerItem = New ExplorerItem() With {
    .Header = "Local Disk (C:)",
    .Path = "LocalDisk(C:)",
    .IconPath = CType(isc.ConvertFromString("../../Images/HardDrive16.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        personalInfo,
        programFiles,
        programFiles86,
        downloads
       }
}
                    Dim localHard2 As ExplorerItem = New ExplorerItem() With {
    .Header = "Local Disk (D:)",
    .Path = "LocalDisk(D:)",
    .IconPath = CType(isc.ConvertFromString("../../Images/HardDrive16.png"), ImageSource)
}
                    Dim computer As ExplorerItem = New ExplorerItem() With {
    .Header = "Computer",
    .Path = "Computer",
    .IconPath = CType(isc.ConvertFromString("../../Images/Computer.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        localHard,
        localHard2
       }
}
                    Dim computer2 As ExplorerItem = New ExplorerItem() With {
    .Header = "Computer2",
    .Path = "Computer2",
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        localHard,
        localHard2
       }
}
                    Root = New ExplorerItem() With {
    .Header = "Desktop",
    .Path = "Desktop",
    .IconPath = CType(isc.ConvertFromString("../../Images/Desktop.png"), ImageSource),
                               .Children = New ObservableCollection(Of ExplorerItem)() From {
        computer,
        computer2
       }
}
                    Items = New ObservableCollection(Of ExplorerItem)() From {
                        Root
                    }
                End Sub
            End Class
            ' << radbreadcrumb-features-databinding-block_5-vb
        End Class
    End Class

    Public Class MainViewModel
    End Class

End Namespace
