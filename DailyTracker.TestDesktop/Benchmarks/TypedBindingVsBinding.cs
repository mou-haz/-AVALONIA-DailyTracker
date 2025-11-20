/*using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Data;
using Avalonia.Experimental.Data;
using Avalonia.Threading;
using Avalonia.Xaml.Interactions.Custom;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using DailyTracker.Application.Finances.Models.ProductModels;
using DailyTracker.MVVM.Finances.Models.ProductModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DailyTracker.TestDesktop.Benchmarks;

[MemoryDiagnoser(false)]
public class TypedBindingVsBindingCreation
{
    [Benchmark(Baseline = true)]
    public TypedBinding<ProductModel, double> Typed_Create()
    {
        Expression<Func<ProductModel, double>> PropGetter = model => model.FinalPrice;
        return TypedBinding<ProductModel>.OneWay(PropGetter);
    }

    [Benchmark]
    public Binding Binding_Create()
    {
        string PropertName = nameof(ProductModel.FinalPrice);
        return new Binding
        {
            Source = this,
            Path = PropertName,
            Mode = BindingMode.OneWay,
        };
    }
}

[MemoryDiagnoser(false)]
public class TypedBindingVsBindingUpdates
{
    private static readonly Decoy _decoy = Dispatcher.UIThread.Invoke(() => new Decoy());
    private static readonly ProductModel Model =
        new ProductModelWrapper(_ => Task.FromResult<(double?, double?)>((0d, 0d)));

    private static readonly TypedBinding<ProductModel, double> _typedBinding =
        TypedBinding<ProductModel>.OneWay(model => model.FinalPrice);

    private static readonly IBinding _binding = new Binding
    {
        Source = Model,
        Path = nameof(ProductModel.FinalPrice),
        Mode = BindingMode.OneWay,
    };
    
    [Params(1, 100, 1_000)] public int Count { get; set; }

    private readonly List<IDisposable> disposables = [];

    [IterationSetup(Target = nameof(Typed))]
    public void Typed_Setup()
    {
        Model.ProductPaid = 0;
        _decoy.Value = 0;
        
        var inst = _typedBinding.Instance(Model);

        for (int x = 0; x < Count; x++)
        {
            disposables.Add(
                inst.Subscribe(newVal =>
                {
                    if (newVal.HasValue)
                    {
                        _decoy.Value = newVal.Value;
                    }
                }));
        }
    }

    [IterationSetup(Target = nameof(Binding))]
    public void Binding_Setup()
    {
        Model.ProductPaid = 0;
        _decoy.Value = 0;

        for (int x = 0; x < Count; x++)
        {
            disposables.Add(
                _decoy.Bind(
                    Decoy.ValueProperty,
                    _binding));
        }
    }

    [IterationCleanup]
    public void Clean()
    {
        if (_decoy.Value is not 100d)
        {
            
        }
        
        foreach (var disposable in disposables)
        {
            disposable.Dispose();
        }
    }

    [Benchmark(Baseline = true)]
    public void Typed()
    {
        Model.ProductPaid = 100;
    }

    [Benchmark]
    public void Binding()
    {
        Model.ProductPaid = 100;
    }
}

public sealed class Decoy : AvaloniaObject
{
    public static readonly AvaloniaProperty ValueProperty = AvaloniaProperty.Register<Decoy, double>(nameof(Value), 0);
    public object Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
}*/