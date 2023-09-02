namespace DailyTracker;

public static partial class ControlsExtensions
{
    public static void CollapseAll(this TreeViewItem treeViewItem)
    {
        UpdateExpandedForAllVisualChildren(treeViewItem, false);
    }

    public static void ExpandAll(this TreeViewItem treeViewItem)
    {
        UpdateExpandedForAllVisualChildren(treeViewItem, true);
    }

    public static void CollapseAll(this TreeView treeView)
    {
        UpdateExpandedForAllVisualChildren(treeView, false);
    }

    public static void ExpandAll(this TreeView treeView)
    {
        UpdateExpandedForAllVisualChildren(treeView,true);
    }

    static void UpdateExpandedForAllVisualChildren(TreeView treeView, bool _isExpanded)
    {
        foreach (var item in treeView.Items)
        {
            if (item is TreeViewItem treeViewItem)
            {
                UpdateExpandedForAllVisualChildren(treeViewItem,_isExpanded);
            }
        }
    }

    static void UpdateExpandedForAllVisualChildren(TreeViewItem treeViewItem,bool _isExpanded)
    {
        treeViewItem.IsExpanded = _isExpanded;
        foreach (var item in treeViewItem.Items)
        {
            if (item is TreeViewItem childTreeViewItem)
            {
                UpdateExpandedForAllVisualChildren(childTreeViewItem,_isExpanded);
            }
        }
    }
}