using Avalonia.Controls.Models.TreeDataGrid;

namespace DailyTracker;

public static class TreeDataGridHelpers
{
    public static TemplateColumnOptions<TModel> GetDefaultOptions<TModel, T>(Func<TModel, T?> selector)
        where T : struct, IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new TemplateColumnOptions<TModel>
        {
            CanUserSortColumn = true,
            CompareDescending = (model1, model2) =>
            {
                if (selector(model1) is null)
                {
                    return 1;
                }

                if (selector(model2) is null)
                {
                    return -1;
                }

                return selector(model2).Value.CompareTo(selector(model1).Value);
            },

            CompareAscending = (model1, model2) =>
            {
                if (selector(model1) is null)
                {
                    return -1;
                }

                if (selector(model2) is null)
                {
                    return 1;
                }

                return selector(model1).Value.CompareTo(selector(model2).Value);
            },
            IsTextSearchEnabled = true,
            TextSearchValueSelector = model => selector(model).ToString(),
        };
    }

    public static TemplateColumnOptions<TModel> GetDefaultOptions<TModel, T>(Func<TModel, T> selector)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new TemplateColumnOptions<TModel>
        {
            CanUserSortColumn = true,
            CompareDescending = (model1, model2) =>
            {
                if (selector(model1) is null)
                {
                    return 1;
                }

                if (selector(model2) is null)
                {
                    return -1;
                }

                return selector(model2).CompareTo(selector(model1));
                //return String.Compare(selector(model2), selector(model1), StringComparison.Ordinal); 
            },

            CompareAscending = (model1, model2) =>
            {
                if (selector(model1) is null)
                {
                    return -1;
                }

                if (selector(model2) is null)
                {
                    return 1;
                }

                return selector(model1).CompareTo(selector(model2));
//                return String.Compare(selector(model1), selector(model2), StringComparison.Ordinal);
            },
            IsTextSearchEnabled = true,
            TextSearchValueSelector = model => selector(model).ToString(),
        };
    }

    public static TemplateColumnOptions<TModel> GetDefaultStringOptions<TModel>(Func<TModel, string> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new TemplateColumnOptions<TModel>
        {
            CanUserSortColumn = true,
            CompareDescending = (model1, model2) =>
            {
                if (selector(model1) is null)
                {
                    return 1;
                }

                if (selector(model2) is null)
                {
                    return -1;
                }

                return String.Compare(selector(model2), selector(model1), StringComparison.Ordinal);
            },

            CompareAscending = (model1, model2) =>
            {
                if (selector(model1) is null)
                {
                    return -1;
                }

                if (selector(model2) is null)
                {
                    return 1;
                }

                return String.Compare(selector(model1), selector(model2), StringComparison.Ordinal);
            },
            IsTextSearchEnabled = true,
            TextSearchValueSelector = selector,
        };
    }

    public static TextColumnOptions<TModel> GetDefaultTextColumnOptions<TModel>(GridLength? minWidth = null, GridLength? maxWidth = null)
    {
        return new()
        {
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            MinWidth = minWidth ?? GridLength.Auto,
            MaxWidth = maxWidth
        };
    }
}