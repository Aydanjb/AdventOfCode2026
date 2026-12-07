namespace Solutions.common;

public class CyclicArray(int[] initialData)
{
    private readonly int[] _data = initialData ?? throw new ArgumentNullException(nameof(initialData));
    private int Head { get; set; }

    public int Length => _data.Length;

    public void Rotate(int k)
    {
        if (_data.Length == 0) return;
        
        int shift = k % _data.Length;
        Head = (Head - shift + _data.Length) % _data.Length;
    }

    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException();

            return _data[(Head + index) % _data.Length];
        }
        set
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException();

            _data[(Head + index) % _data.Length] = value;
        }
    }
}