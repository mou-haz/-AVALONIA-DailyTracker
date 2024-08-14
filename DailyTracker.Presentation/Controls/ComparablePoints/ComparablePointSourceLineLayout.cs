
using Avalonia.Layout;
using StackLayout = Avalonia.Layout.StackLayout;
using VirtualizingLayoutContext = Avalonia.Layout.VirtualizingLayoutContext;

namespace DailyTracker.Controls;

public sealed class ComparablePointSourceLineLayout : StackLayout
{
    private const int strokeThickness = 5;
    protected override Size ArrangeOverride(VirtualizingLayoutContext context, Size finalSize)
    {
        return Orientation == Orientation.Horizontal
            ? ArrangeForHorizontal(context, finalSize)
            : ArrangeForVertical(context, finalSize);

        Size ArrangeForHorizontal(VirtualizingLayoutContext layoutContext, Size size)
        {
            var desiredY = size.Height / 2;
            for (var indexCounter = 0; indexCounter < layoutContext.ItemCount; indexCounter++)
            {
                var uiElement = layoutContext.GetOrCreateElementAt(indexCounter);

                var currentItem = uiElement.DataContext as PointRecord;

                var comparableValue = currentItem.X is not double.NaN ? currentItem.X : indexCounter / layoutContext.ItemCount;

                uiElement.Arrange(new Rect(comparableValue * size.Width, desiredY - (uiElement.DesiredSize.Height / 2) - (strokeThickness / 2), uiElement.DesiredSize.Width, uiElement.DesiredSize.Height));
            }

            return size;
        }

        Size ArrangeForVertical(VirtualizingLayoutContext context, Size finalSize)
        {
            var desiredX = finalSize.Width / 2;
            for (var indexCounter = 0; indexCounter < context.ItemCount; indexCounter++)
            {
                var uiElement = context.GetOrCreateElementAt(indexCounter);

                var currentItem = uiElement.DataContext as PointRecord;

                var _comparableValue = currentItem.Y is not double.NaN ? currentItem.Y : indexCounter / context.ItemCount;

                //2.5 half stroke thickness
                uiElement.Arrange(new Rect(desiredX - (uiElement.DesiredSize.Width / 2) - (strokeThickness / 2), _comparableValue * finalSize.Height, uiElement.DesiredSize.Width, uiElement.DesiredSize.Height));
            }

            return finalSize;
        }
    }
}