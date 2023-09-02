namespace DailyTracker.Base.Application;
public partial class NodeStringDecoy : ObservableObject
{
    private NodeStringDecoyState _state { get; set; }

    public NodeStringDecoy() 
    {
    }

    public NodeStringDecoy(string _text = "",object _tag = null, IEnumerable<NodeStringDecoy> _children = null)
        :base()
    {
        Text = _text;
        Tag = _tag;

        if (_children != null)
        {
            UpdateChildren(_children);
        }
    }

    public NodeStringDecoy(string _text = "", object _tag = null, bool hasUnrealizedChildren = false)
        : base()
    {
        Text = _text;
        Tag = _tag;
        HasUnrealizedChildren = hasUnrealizedChildren;
    }

    [ObservableProperty]
    private string text = "";

    [ObservableProperty]
    private object tag;

    [ObservableProperty]
    private bool hasUnrealizedChildren;

    [ObservableProperty]
    public ObservableCollection<NodeStringDecoy> children = new();

    [ObservableProperty]
    private IRelayCommand clickCommand;

    public void UpdateChildren(IEnumerable<NodeStringDecoy> _children)
    {
        SetStateUpdating();

        Children = new(_children);
        //Children.Clear();

        //foreach (var item in _children)
        //    Children.Add(item);
        SetStateIdle();
    }

    public void ClearChildren()
    {
        SetStateUpdating();
        
        Children.Clear();
        
        SetStateIdle();
    }
    public void AddChild(NodeStringDecoy child)
    {
        SetStateUpdating();
        
        Children.Add(child);
        
        SetStateIdle();
    }

    void SetStateUpdating()
    {
        if (_state != NodeStringDecoyState.Idle)
            return;

        _state = NodeStringDecoyState.Updating;

    }

    void SetStateIdle()
    {
        CheckHasChildren();
        _state = NodeStringDecoyState.Idle;
    }

    public void CheckHasChildren()
    {
        HasUnrealizedChildren = Children.Count > 0;
    }

    public bool Equals(NodeStringDecoy obj)
    {

        if (Text != obj.Text ||( Tag != null && obj.Tag != null && Tag.ToString() != obj.Tag.ToString() )|| obj.Children.Count != this.Children.Count) return false;
        if (Children.Count > 0)
        {
            foreach (NodeStringDecoy child in Children)
            {
                var similar = obj.Children.Where(objChld => objChld.Equals(child)).ToList();
                if (similar == null || similar.SafeCount() != 1) return false;
            }
        }
        return true;
    }

    public virtual void Merge(NodeStringDecoy other)
    {
        Text = other.Text;
        Tag = other.Tag;
        Children = other.Children;

        HasUnrealizedChildren = other.HasUnrealizedChildren;
        ClickCommand = other.ClickCommand;
    }
}
