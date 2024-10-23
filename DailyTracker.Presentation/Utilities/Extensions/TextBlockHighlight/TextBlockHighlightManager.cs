using System.Text.RegularExpressions;
using Avalonia.Controls.Documents;

namespace DailyTracker.Styles;

public class TextBlockHighlightHelper
{
    private readonly TextBlock? _textBlock;
    private readonly IDisposable? _textChangedListener;

    public TextBlockHighlightHelper(TextBlock textBlock)
    {
        _textBlock = textBlock;
        _textChangedListener = _textBlock.GetPropertyChangedObservable(TextBlock.TextProperty).Subscribe(
            _ =>
            {
                RefreshHighlighting();
            });
    }

    ~TextBlockHighlightHelper()
    {
        _textChangedListener?.Dispose();
    }

    private bool _refreshing;
    private void RefreshHighlighting()
    {
        if (_refreshing)
        {
            return;
        }

        var _tempText = _textBlock?.Text;
        
        if (string.IsNullOrWhiteSpace(_tempText))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(HighlightingText))
        {
            if (IsVisiblityAffected)
            {
                _textBlock.IsVisible = true;
            }
            
            _textBlock.Inlines.Clear();
            _textBlock.Text = _tempText;
            return;
        }

        _refreshing = true;
        
        var pattern = Regex.Escape(HighlightingText);
        var regexOptions = IsHightlightingCaseSenstive ? RegexOptions.None : RegexOptions.IgnoreCase;

        Regex regex = new(pattern, regexOptions);
        var matches = regex.Matches(_tempText);

        if (IsVisiblityAffected)
        {
            _textBlock.IsVisible = matches.Count > 0;
        }

        var beginIndex = 0;
        InlineCollection result = new();
        
        foreach (var match in matches.Cast<Match>())
        {
            var inlineIndex = match.Index;
            var matchLength = match.Length;
            
            if (inlineIndex > beginIndex)
            {
                result.Add(_tempText.Substring(beginIndex, inlineIndex - beginIndex));
            }

            result.Add(new Run()
            {
                Text = _tempText.Substring(inlineIndex, matchLength),
                Background = HighlightBackground,
                Foreground = HighlightForeground
            });

            beginIndex = inlineIndex + matchLength;
        }

        if (beginIndex < _tempText.Length)
        {
            result.Add(_tempText[beginIndex..]);
        }

        _textBlock.Inlines = result;
        _refreshing = false;
    }

    private string _highlightingText = string.Empty;
    private IBrush _highlightBackground = new SolidColorBrush(Colors.Yellow);
    private IBrush _highlightForeground = new SolidColorBrush(Colors.Black);
    private bool _isHightlightingCaseSenstive;
    private bool _isVisiblityAffected;

    public string HighlightingText
    {
        get => _highlightingText;
        set
        {
            _highlightingText = value;
            RefreshHighlighting();
        }
    }

    public IBrush HighlightBackground
    {
        get => _highlightBackground;
        set
        {
            _highlightBackground = value;
            RefreshHighlighting();
        }
    }

    public IBrush HighlightForeground
    {
        get => _highlightForeground;
        set
        {
            _highlightForeground = value;
            RefreshHighlighting();
        }
    }

    public bool IsHightlightingCaseSenstive
    {
        get => _isHightlightingCaseSenstive;
        set
        {
            _isHightlightingCaseSenstive = value;
            RefreshHighlighting();
        }
    }

    public bool IsVisiblityAffected
    {
        get => _isVisiblityAffected;
        set
        {
            _isVisiblityAffected = value;
            RefreshHighlighting();
        }
    }
}