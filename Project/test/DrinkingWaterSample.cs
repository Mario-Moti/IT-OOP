using System;

public class DrinkingWaterSample : WaterSample
{
    private double chlorineLevel;

    public double ChlorineLevel
    {
        get => chlorineLevel;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Chlorine level should be 0 or positive!");
            }
            chlorineLevel = value;
        }
    }

    public DrinkingWaterSample(string sampleCode, string technician, double ph,
        double turbidity, double chlorineLevel)
        : base(sampleCode, technician, ph, turbidity)
    {
        ChlorineLevel = chlorineLevel;
    }

    public override string ToString()
    {
        return $"{base.ToString()}\nChlorine Level: {ChlorineLevel:F2} mg/L";
    }
}