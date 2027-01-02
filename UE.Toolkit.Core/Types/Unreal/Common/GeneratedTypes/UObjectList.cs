using System.Collections;
using System.Reflection;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

namespace UE.Toolkit.Core.Types.Unreal.Common.GeneratedTypes;

// ReSharper disable once ClassNeverInstantiated.Global
public class UObjectList<TObject>(nint addrOf, IUnrealFactory factory, int length) : IList<TObject?> where TObject : ObjectImpl
{
    private nint AddrOf { get; } = addrOf;

    private IUnrealFactory Factory { get; } = factory;

    public int IndexOf(TObject? item)
    {
        var index = -1;
        foreach (var (i, entry) in this.Select((x, i) => (i, x)))
        {
            if ((entry?.Inner.Ptr ?? nint.Zero) == (item?.Inner.Ptr ?? nint.Zero))
            {
                index = i;
                break;
            }   
        }
        return index;
    }

    public void Insert(int index, TObject? item) => throw new NotImplementedException();

    public void RemoveAt(int index) => throw new NotImplementedException();

    public unsafe TObject? this[int index]
    {
        get
        {
            if (index >= Count)
            {
                throw new IndexOutOfRangeException();
            }
            
            var target = (nint*)(AddrOf + index * sizeof(nint));
            if (*target == nint.Zero) return null;
            var constructor = typeof(TObject).GetConstructor(
                BindingFlags.Instance | BindingFlags.Public,
                null,
                CallingConventions.HasThis,
                [typeof(IUObject), typeof(bool)], // inner, genOffsets
                null
            );
            return (TObject?)constructor!.Invoke([Factory.CreateUObject(*target), true]);
        }
        set
        {
            if (index >= Count)
            {
                throw new IndexOutOfRangeException();
            } 
            
            *(nint*)(AddrOf + index * sizeof(nint)) = value?.Inner.Ptr ?? nint.Zero;
        }
    }

    public IEnumerator<TObject?> GetEnumerator() => new UObjectListEnumerator<TObject>(this);

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Add(TObject? item) => throw new NotImplementedException();

    public unsafe void Clear()
    {
        for (var i = 0; i < Count; i++)
        {
            *(nint*)(AddrOf + i * sizeof(nint)) = nint.Zero;
        }
    }

    public bool Contains(TObject? item) => IndexOf(item) != -1;

    public void CopyTo(TObject?[] array, int arrayIndex)
    {
        for (var i = arrayIndex; i < Count; i++)
        {
            array[i - arrayIndex] = this[i];
        }
    }

    public bool Remove(TObject? item) => throw new NotImplementedException();

    public int Count { get; } = length;
    public bool IsReadOnly => false;
}

public class UObjectListEnumerator<TObject>(UObjectList<TObject> outer) : IEnumerator<TObject?> where TObject : ObjectImpl
{
    private UObjectList<TObject> Outer { get; } = outer;
    
    private int _position = -1;

    public bool MoveNext() => ++_position < Outer.Count;

    public void Reset() => _position = -1;

    public TObject? Current => Outer[_position];

    object? IEnumerator.Current => Current;

    public void Dispose() { }
}