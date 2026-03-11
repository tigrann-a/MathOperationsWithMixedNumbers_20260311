namespace MathOperationsWithMixedNumbers_20260311;

internal class MixedNumber
{
    private int _a;
    private int _b;
    private int _c;

    public int A
    {
        get
        {
            return _a;
        }
        set
        {
            _a = value;
        }
    }

    public int B
    {
        get
        {
            return _b;
        }
        set
        {
            if (value > C || value < 0)
                throw new ArgumentException("B must be between 0 and C.");
            else
                _b = value;
        }
    }

    public int C
    {
        get
        {
            return _c;
        }
        set
        {
            _c = value;
        }
    }

    public MixedNumber(int _a, int _b, int _c)
    {
        A = _a;
        B = _b;
        C = _c;
    }

    public override string ToString()
    {
        return $"{A} {B}/{C}";
    }

}
