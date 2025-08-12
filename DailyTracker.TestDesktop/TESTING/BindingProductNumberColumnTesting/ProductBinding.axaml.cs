using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Experimental.Data;
using CommunityToolkit.Mvvm.Input;
using DailyTracker.Application.Finances.Models.ProductModels;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Domain.Common.Extensions.Expressions;
using DailyTracker.MVVM.Finances.Models.ProductModels;

namespace DailyTracker.Infrastructure.TESTING;

public sealed partial class ProductBinding : UserControl
{
    public static readonly ProductModel Model =
        new ProductModelWrapper(_ => Task.FromResult<(double?, double?)>((0d, 0d)));

    private IDisposable _subscription;
    private IDisposable _subscriptionS;

    public ProductBinding()
    {
        InitializeComponent();

        Expression<Func<ProductModel, double>> getter = model => model.FinalPrice;

        var g = Expression.Lambda<Func<ProductModel, double?>>(
            getter.Body.ToReturnType<double?>(),
            getter.Parameters);

        var binding = TypedBinding<ProductModel>.TwoWay(g, (m, v) => m.FinalPrice = v ?? default);

        var inst = binding.Instance(Model);

        _subscription = inst.Subscribe(next =>
        {
            if (next.HasValue)
            {
                var tValue = next.Value;
            }
        });

        Expression<Func<ProductModel, string>> nameEXP = model => model.Name;

        var bindingS = TypedBinding<ProductModel>.TwoWay(nameEXP, (m, v) => m.Name = v);

        var instS = bindingS.Instance(Model);

        _subscriptionS = instS.Subscribe(next =>
        {
            if (next.HasValue)
            {
                var tValue = next.Value;
            }
        });

        Model.FinalPrice = 20;
        Model.Name = "Some Name";
    }

    [RelayCommand]
    private void UpdateName()
    {
        Model.Name = "Somehhkj Name";
    }
}