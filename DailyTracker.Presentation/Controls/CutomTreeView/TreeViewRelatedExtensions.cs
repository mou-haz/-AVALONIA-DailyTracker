using Avalonia.LogicalTree;

namespace DailyTracker;

/*public static partial class ControlsExtensions
{
    public static void CollapseAll(this TreeViewItem treeViewItem)
    {
        foreach (var item in treeViewItem.GetFlatNodes())
        {
            item.IsExpanded = false;
        }
    }

    public static void ExpandAll(this TreeViewItem treeViewItem)
    {
        treeViewItem.IsExpanded = true;

        foreach (var item in treeViewItem.GetFlatNodes())
        {
            item.IsExpanded = true;
        }
    }

    public static void CollapseAll(this TreeView treeView)
    {
        foreach (var node in treeView.GetFlatNodes())
        {
            node.IsExpanded = false;
        }
    }
    public static void ExpandAll(this TreeView treeView)
    {
        foreach (var node in treeView.GetFlatNodes())
        {
            node.IsExpanded = true;
        }
    }

    public static IEnumerable<TreeViewNode> GetFlatNodes(this TreeView treeView)
    {
        return treeView.GetLogicalChildren()
            .Concat(treeView.GetLogicalChildren().OfType<TreeView>().SelectMany(node =>
            node.GetFlatNodes()
            ));
    }

    public static IEnumerable<TreeViewNode> GetFlatNodes(this TreeViewNode treeNode)
    {
        return treeNode
            .Concat(treeNode.Children.SelectMany(node =>
            node.GetFlatNodes()
            ));
    }
    public static IEnumerable<TreeViewItem> GetFlatNodes(this TreeViewItem treeItem)
    {
        var temp = new List<TreeViewItem>() { treeItem };

        var children = treeItem.FindChildren().OfType<TreeViewItem>();

        return temp.Concat(children.Concat(children.SelectMany(node =>
            node.GetFlatNodes()
            )));
    }
}*/