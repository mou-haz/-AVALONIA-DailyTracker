//                      COPYRIGHT
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Specialized;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;

namespace DailyTracker.Controls;

/// <summary>
/// This is the base control to create consistent settings experiences, inline with the Windows 11 design language.
/// A SettingsCard can also be hosted within a SettingsExpander.
/// </summary>
[TemplatePart(Name = ActionIconPresenterHolder, Type = typeof(Viewbox))]
[TemplatePart(Name = HeaderPresenter, Type = typeof(ContentPresenter))]
[TemplatePart(Name = DescriptionPresenter, Type = typeof(ContentPresenter))]
[TemplatePart(Name = HeaderIconPresenterHolder, Type = typeof(Viewbox))]
public partial class SettingsCard : ContentControl
{
    internal const string ActionIconPresenterHolder = "PART_ActionIconPresenterHolder";
    internal const string HeaderPresenter = "PART_HeaderPresenter";
    internal const string DescriptionPresenter = "PART_DescriptionPresenter";
    internal const string HeaderIconPresenterHolder = "PART_HeaderIconPresenterHolder";
    /// <summary>
    /// Creates a new instance of the <see cref="SettingsCard"/> class.
    /// </summary>
    public SettingsCard()
    {
        this.Classes.CollectionChanged += OnClassedChanged;
        this.Classes.PropertyChanged += OnClassesPropertyChanged;
    }

    private void OnClassesPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {

    }

    private void OnClassedChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        //IsEnabledChanged -= OnIsEnabledChanged;
        GetTemplateChild = e.NameScope.Find;
        OnActionIconChanged();
        OnHeaderChanged();
        OnHeaderIconChanged();
        OnDescriptionChanged();
        OnIsClickEnabledChanged();
        PseudoClasses.Set(":disabled", !IsEnabled);
        RegisterAutomation();
        //IsEnabledChanged += OnIsEnabledChanged;
    }

    private void RegisterAutomation()
    {
        if (Header is string headerString && headerString != string.Empty)
        {
            AutomationProperties.SetName(this, headerString);
            // We don't want to override an AutomationProperties.Name that is manually set, or if the Content basetype is of type ButtonBase (the ButtonBase.Content will be used then)
            if (Content is StyledElement element && string.IsNullOrEmpty(AutomationProperties.GetName(element)) && element.GetType().BaseType != typeof(Button) && element.GetType() != typeof(TextBlock))
            {
                AutomationProperties.SetName(element, headerString);
            }
        }
    }

    private void EnableButtonInteraction()
    {
        DisableButtonInteraction();

        IsTabStop = true;
    }

    private void DisableButtonInteraction()
    {
        IsTabStop = false;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.Key is Key.Enter or Key.Space /* && focused is settings card*/)
        {
            PseudoClasses.Set(":pressed", false);
        }

        base.OnKeyUp(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Enter or Key.Space)
        {
            PseudoClasses.Set(":pressed", true);
        }

        base.OnKeyDown(e);
    }

    //protected override void OnPointerEntered(PointerEventArgs e)
    //{
    //    if (IsClickEnabled)
    //    {
    //        base.OnPointerEntered(e);
    //        PseudoClasses.Set(":pointerover", true);
    //    }
    //}
    //protected override void OnPointerExited(PointerEventArgs e)
    //{
    //    if (IsClickEnabled)
    //    {
    //        base.OnPointerExited(e);
    //        PseudoClasses.Set(":pointerover", false);
    //    }
    //}

    //protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    //{
    //    if (IsClickEnabled)
    //    {
    //        base.OnPointerCaptureLost(e);
    //        PseudoClasses.Set(":pointerover", false);
    //    }
    //}

    //protected override void OnPointerPressed(PointerPressedEventArgs e)
    //{
    //    //  e.Handled = true;
    //    if (IsClickEnabled)
    //    {
    //        base.OnPointerPressed(e);
    //        PseudoClasses.Set(":pressed", true);
    //    }
    //}

    //protected override void OnPointerReleased(PointerReleasedEventArgs e)
    //{
    //    if (IsClickEnabled)
    //    {
    //        base.OnPointerReleased(e);
    //        PseudoClasses.Set(":pressed", false);
    //    }
    //}

    /// <summary>
    /// Creates AutomationPeer
    /// </summary>
    /// <returns>An automation peer for <see cref="SettingsCard"/>.</returns>
    protected override AutomationPeer OnCreateAutomationPeer() => new SettingsCardAutomationPeer(this);

    private void OnIsClickEnabledChanged()
    {
        OnActionIconChanged();
        if (IsClickEnabled)
        {
            EnableButtonInteraction();
        }
        else
        {
            DisableButtonInteraction();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        switch (change.Property.Name)
        {
            case nameof(IsClickEnabled):
                OnIsClickEnabledChanged();
                break;
            case nameof(Header):
                OnHeaderChanged();
                break;
            case nameof(HeaderIcon):
                OnHeaderIconChanged();
                break;
            case nameof(Description):
                OnDescriptionChanged();
                break;
        }
    }

    private void OnActionIconChanged()
    {
        if (GetTemplateChild(ActionIconPresenterHolder) is Control buttonIconPresenter)
        {
            buttonIconPresenter.IsVisible = IsClickEnabled && IsActionIconVisible;
        }
    }

    private void OnHeaderIconChanged()
    {
        if (GetTemplateChild(HeaderIconPresenterHolder) is Control headerIconPresenter)
        {
            headerIconPresenter.IsVisible = HeaderIcon != null;
        }
    }

    private void OnDescriptionChanged()
    {
        if (GetTemplateChild(DescriptionPresenter) is Control descriptionPresenter)
        {
            descriptionPresenter.IsVisible = Description != null;
        }
    }

    private void OnHeaderChanged()
    {
        if (GetTemplateChild(HeaderPresenter) is Control headerPresenter)
        {
            headerPresenter.IsVisible = Header != null;
        }
    }

    private Func<string, object> GetTemplateChild = _ => null;

    public static FuncValueConverter<ContentAlignment, GridLength> AlignmentToContentColumnWidthConverter = new(
        alignment => alignment switch
        {
            ContentAlignment.Horizontal => GridLength.Star,
            _ => GridLength.Auto
        });
    
    public static FuncValueConverter<ContentAlignment, GridLength> AlignmentToHeaderColumnWidthConverter = new(
        alignment => alignment switch
        {
            ContentAlignment.Horizontal => GridLength.Auto,
            _ => GridLength.Star
        });
}