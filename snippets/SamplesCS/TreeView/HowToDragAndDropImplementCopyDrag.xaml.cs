using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.Controls.TreeView;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace WpfApplication.SamplesCS.TreeView
{
    public class Team
    {
        public Team(string name)
        {
            this.Name = name;
        }
        public string Name { get; set; }
    }

    public class Division
    {
        public Division(string name)
        {
            this.Name = name;
            this.Teams = new List<Team>();
        }
        public string Name { get; set; }
        public List<Team> Teams { get; set; }
    }

    public class League
    {
        public League(string name)
        {
            this.Name = name;
            this.Divisions = new List<Division>();
        }
        public string Name { get; set; }
        public List<Division> Divisions { get; set; }
    }

    public partial class HowToDragAndDropImplementCopyDrag : Window
    {
        public HowToDragAndDropImplementCopyDrag()
        {
            this.InitializeComponent();
        }

        private void WireUpDragOverHandler1()
        {
            // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_2-cs
            DragDropManager.AddDragOverHandler(radTreeView2, OnDragOver, true);
            // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_2-cs
        }

        // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_4-cs
        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null)
            {
                options.DropAction = DropAction.Copy;
            }
        }
        // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_4-cs

        private void WireUpDragOverHandler2()
        {
            // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_6-cs
            DragDropManager.AddDragOverHandler(xTreeView, OnDragOver, true);
            // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_6-cs
        }

        private void WireUpDropHandlers()
        {
            // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_9-cs
            DragDropManager.AddDropHandler(xTreeView, OnDrop, true);
            DragDropManager.AddDragDropCompletedHandler(xTreeView, OnDragDropCompleted, true);
            // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_9-cs
        }

        // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_11-cs
        private void OnDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null)
            {
                options.DropAction = DropAction.None;
            }
        }
        // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_11-cs

        // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_13-cs
        private Team CopyTeam(Team team)
        {
            return new Team(team.Name);
        }

        private Division CopyDivision(Division division)
        {
            Division copyDivision = new Division(division.Name);
            foreach (Team team in division.Teams)
            {
                copyDivision.Teams.Add(this.CopyTeam(team));
            }
            return copyDivision;
        }

        private League CopyLeague(League league)
        {
            League copyLeague = new League(league.Name);
            foreach (Division division in league.Divisions)
            {
                copyLeague.Divisions.Add(this.CopyDivision(division));
            }
            return copyLeague;
        }
        // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_13-cs

        // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_15-cs
        private void OnDragDropCompleted(object sender, DragDropCompletedEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null)
            {
                var item = options.DraggedItems.FirstOrDefault();
                if (options.DropTargetItem != null)
                {
                    if (item is Team)
                    {
                        if (options.DropPosition == Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem.Item is Division)
                        {
                            (options.DropTargetItem.Item as Division).Teams.Add(CopyTeam((Team)item));
                        }
                        else if (options.DropPosition != Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem.Item is Team)
                        {
                            Division parentDivision = options.DropTargetItem.ParentItem.Item as Division;
                            switch (options.DropPosition)
                            {
                                case Telerik.Windows.Controls.DropPosition.After:
                                    parentDivision.Teams.Insert(options.DropTargetItem.Index + 1, CopyTeam((Team)item));
                                    break;
                                case Telerik.Windows.Controls.DropPosition.Before:
                                    parentDivision.Teams.Insert(options.DropTargetItem.Index, CopyTeam((Team)item));
                                    break;
                            }
                        }
                    }
                    else if (item is Division)
                    {
                        if (options.DropPosition == Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem.Item is League)
                        {
                            (options.DropTargetItem.Item as League).Divisions.Add(CopyDivision((Division)item));
                        }
                        else if (options.DropPosition != Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem.Item is Division)
                        {
                            League parentLeague = options.DropTargetItem.ParentItem.Item as League;
                            switch (options.DropPosition)
                            {
                                case Telerik.Windows.Controls.DropPosition.After:
                                    parentLeague.Divisions.Insert(options.DropTargetItem.Index + 1, CopyDivision((Division)item));
                                    break;
                                case Telerik.Windows.Controls.DropPosition.Before:
                                    parentLeague.Divisions.Insert(options.DropTargetItem.Index, CopyDivision((Division)item));
                                    break;
                            }
                        }
                    }
                    else if (item is League)
                    {
                        if (options.DropTargetItem == null && options.DropTargetTree != null)
                        {
                            (options.DropTargetTree.ItemsSource as IList).Add(CopyLeague((League)item));
                        }
                        else if (options.DropPosition != Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem.Item is League)
                        {
                            IList source = options.DropTargetItem.ParentTreeView.ItemsSource as IList;
                            switch (options.DropPosition)
                            {
                                case Telerik.Windows.Controls.DropPosition.After:
                                    source.Insert(options.DropTargetItem.Index + 1, CopyLeague((League)item));
                                    break;
                                case Telerik.Windows.Controls.DropPosition.Before:
                                    source.Insert(options.DropTargetItem.Index, CopyLeague((League)item));
                                    break;
                            }
                        }
                    }

                }
            }
        }
        // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_15-cs

        // >> radtreeview-how-to-drag-and-drop-implement-copy-drag-block_17-cs
        private void OnDrop2(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null)
            {
                options.DropAction = DropAction.None;
            }
        }
        // << radtreeview-how-to-drag-and-drop-implement-copy-drag-block_17-cs

    }
    class RadTreeViewSecondSampleData
    {


    }
}