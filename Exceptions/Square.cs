using Exceptions;

public class Square : Figure
{
    private double _side;

    public double Side
    {
        get => _side;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Side mənfi və ya 0 ola bilməz!");
            _side = value;
        }
    }

    // Side təyin olunmadan obyekt yaradıla bilməz
    public Square(double side)
    {
        Side = side;
    }

    public override double CalcArea()
    {
        return Side * Side;
    }
}

