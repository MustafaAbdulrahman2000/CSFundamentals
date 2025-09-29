namespace Lecture_011;

public class IP
{
    private int[] _segments = new int[4];

    public int this[int index]
    {
        get 
        {
            return _segments[index];
        }
        set
        {
            if (value < 0 || value > 255)
                value = 0;

            _segments[index] = value;
        }
    }

    public IP(string address)
    {
        var addressSegments = address.Split(".");

        for (int i = 0; i < addressSegments.Length; i++)
        {
            _segments[i] = Convert.ToInt32(addressSegments[i]);
        }
    }
    public IP(int segment1, int segment2, int segment3, int segment4)
    {
        _segments[0] = segment1;
        _segments[1] = segment2;
        _segments[2] = segment3;
        _segments[3] = segment4;
    }

    public string Address => String.Join('.', _segments);
}
