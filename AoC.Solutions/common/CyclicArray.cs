public class CyclicArray
{
    private readonly int[] _data;
    private int _head { get; set; }

public int Length => _data.Length;

    public CyclicArray(int[] initialData)
    {
        _data = initialData ?? throw new ArgumentNullException(nameof(initialData));
        _head = 0;
    }
    
    public void Rotate(int k)
    {
        if (_data.Length == 0) return;
        
        int shift = k % _data.Length;
        _head = (_head - shift + _data.Length) % _data.Length;
    }

    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException();

            return _data[(_head + index) % _data.Length];
        }
        set
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException();

            _data[(_head + index) % _data.Length] = value;
        }
    }
}