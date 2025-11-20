using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Bogus;

namespace DailyTracker.Fiddle.TESTING.Virtualization;

public sealed partial class VirtulaizationTest : UserControl
{
    private Faker _faker = new();

    public VirtulaizationTest()
    {
        InitializeComponent();
    }

    public CustomList List1
    {
        get => GetValue(List1Property);
        set => SetValue(List1Property, value);
    }

    public static readonly StyledProperty<CustomList> List1Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List1), new CustomList());

    public CustomList List2
    {
        get => GetValue(List2Property);
        set => SetValue(List2Property, value);
    }

    public static readonly StyledProperty<CustomList> List2Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List2), new CustomList());

    public CustomList List3
    {
        get => GetValue(List3Property);
        set => SetValue(List3Property, value);
    }

    public static readonly StyledProperty<CustomList> List3Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List3), new CustomList());

    public CustomList List4
    {
        get => GetValue(List4Property);
        set => SetValue(List4Property, value);
    }

    public static readonly StyledProperty<CustomList> List4Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List4), new CustomList());

    public CustomList List5
    {
        get => GetValue(List5Property);
        set => SetValue(List5Property, value);
    }

    public static readonly StyledProperty<CustomList> List5Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List5), new CustomList());

    public CustomList List6
    {
        get => GetValue(List6Property);
        set => SetValue(List6Property, value);
    }

    public static readonly StyledProperty<CustomList> List6Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List6), new CustomList());

    public CustomList List7
    {
        get => GetValue(List7Property);
        set => SetValue(List7Property, value);
    }

    public static readonly StyledProperty<CustomList> List7Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List7), new CustomList());

    public CustomList List8
    {
        get => GetValue(List8Property);
        set => SetValue(List8Property, value);
    }

    public static readonly StyledProperty<CustomList> List8Property =
        AvaloniaProperty.Register<VirtulaizationTest, CustomList>(nameof(List8), new CustomList());

    private void AddList1(object sender, RoutedEventArgs e)
    {
        List1 = new(_faker.Lorem.Words(List1.Count + 10).ToList());
    }


    private void AddList2(object sender, RoutedEventArgs e)
    {
        List2 = new(_faker.Lorem.Words(List2.Count + 10).ToList());
    }

    private void AddList3(object sender, RoutedEventArgs e)
    {
        List3 = new(_faker.Lorem.Words(List3.Count + 10).ToList());
    }

    private void AddList4(object sender, RoutedEventArgs e)
    {
        List4 = new(_faker.Lorem.Words(List4.Count + 10).ToList());
    }

    private void AddList5(object sender, RoutedEventArgs e)
    {
        List5 = new(_faker.Lorem.Words(List5.Count + 10).ToList());
    }

    private void AddList6(object sender, RoutedEventArgs e)
    {
        List6 = new(_faker.Lorem.Words(List6.Count + 10).ToList());
    }

    private void AddList7(object sender, RoutedEventArgs e)
    {
        List7 = new(_faker.Lorem.Words(List7.Count + 10).ToList());
    }

    private void AddList8(object sender, RoutedEventArgs e)
    {
        List8 = new(_faker.Lorem.Words(List8.Count + 10).ToList());
    }
}

/// <summary>
/// FOR Virtualization to work, u need
/// 1. IList,
/// 2. ItemsPanel of VirtualizingPanel type
/// </summary>
/// <param name="origin"></param>
public sealed class CustomList(List<string> origin) : IList
{
    public CustomList() : this([])
    {
    }

    public IEnumerator<string> GetEnumerator() => origin.OfType<string>().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)origin).GetEnumerator();

    public void Add(string item)
    {
        origin.Add(item);
    }

    public int Add(object value)
    {
        origin.Add(value as string);
        return origin.Count - 1;
    }

    public void Clear()
    {
        origin.Clear();
    }

    public bool Contains(object value)
    {
        return origin.Contains(value as string);
    }

    public int IndexOf(object value)
    {
        return origin.IndexOf(value as string);
    }

    public void Insert(int index, object value)
    {
        origin.Insert(index, value as string);
    }

    public void Remove(object value)
    {
        origin.Remove(value as string);
    }

    public bool Contains(string item)
    {
        return origin.Contains(item);
    }

    public void CopyTo(string[] array, int arrayIndex)
    {
        origin.CopyTo(array, arrayIndex);
    }

    public bool Remove(string item)
    {
        return origin.Remove(item);
    }

    public void CopyTo(Array array, int index) => origin.CopyTo(array as string[], index);

    public int Count => origin.Count;
    public bool IsSynchronized { get; }
    public object SyncRoot { get; }

    public bool IsReadOnly => ((ICollection<string>)origin).IsReadOnly;

    object IList.this[int index]
    {
        get => this[index];
        set => this[index] = value as string;
    }

    public int IndexOf(string item)
    {
        return origin.IndexOf(item);
    }

    public void Insert(int index, string item)
    {
        origin.Insert(index, item);
    }

    public void RemoveAt(int index)
    {
        origin.RemoveAt(index);
    }

    public bool IsFixedSize { get; }

    public string this[int index]
    {
        get
        {
            Debug.WriteLine($"Index: {index} was accessed");
            return origin[index];
        }
        set
        {
            Debug.WriteLine($"Index: {index} was set");
            origin[index] = value;
        }
    }

    // public IAsyncOperation<LoadMoreItemsResult> LoadMoreItemsAsync(uint count)
    // {
    //     return Task.FromResult(new LoadMoreItemsResult(count)).AsAsyncOperation();
    // }
    //
    // public bool HasMoreItems => true;
    //
    public async Task<IEnumerable<string>> GetPagedItemsAsync(int pageIndex, int pageSize,
        CancellationToken cancellationToken = new CancellationToken())
    {
        return [];
        //return this.Skip(pageIndex * pageSize).Take(pageSize);
    }
}

/*
public sealed class CustomList : AdvancedCollectionView,  IIncrementalSource<string>
{
    public CustomList() : this(new List<string>())
    {

    }

    public CustomList(IList origin)
    {
        Source = origin;
    }

    /*
    public void Add(string item)
    {
        origin.Add(item);
    }

    public bool Contains(string item)
    {
        return origin.Contains(item);
    }

    public void CopyTo(string[] array, int arrayIndex)
    {
        origin.CopyTo(array, arrayIndex);
    }

    public bool Remove(string item)
    {
        return origin.Remove(item);
    }


    public int IndexOf(string item)
    {
        return origin.IndexOf(item);
    }

    public void Insert(int index, string item)
    {
        origin.Insert(index, item);
    }

    public string this[int index]
    {
        get
        {
            Debug.WriteLine($"Index: {index} was accessed");
            return origin[index];
        }
        set
        {
            Debug.WriteLine($"Index: {index} was set");
            origin[index] = value;
        }
    }
    #1#

    // public IAsyncOperation<LoadMoreItemsResult> LoadMoreItemsAsync(uint count)
    // {
    //     return Task.FromResult(new LoadMoreItemsResult(count)).AsAsyncOperation();
    // }
    //
    // public bool HasMoreItems => true;
    //
    public async Task<IEnumerable<string>> GetPagedItemsAsync(int pageIndex, int pageSize, CancellationToken cancellationToken = new CancellationToken())
    {
        return [];
        //return this.Skip(pageIndex * pageSize).Take(pageSize);
    }
}*/