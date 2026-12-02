using System;

public abstract class WaterSample
{
    private string sampleCode;
    private string technician;
    private double ph;
    private double turbidity;

    public string SampleCode
    {
        get => sampleCode;
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length < 3 || value.Length > 20)
            {
                throw new ArgumentException("Sample code should be between 3 and 20 characters!");
            }
            sampleCode = value;
        }
    }

    public string Technician
    {
        get => technician;
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length < 3 || value.Length > 30)
            {
                throw new ArgumentException("Technician should be between 3 and 30 characters!");
            }
            technician = value;
        }
    }

    public double PH
    {
        get => ph;
        set
        {
            if (value < 0 || value > 14)
            {
                throw new ArgumentException("pH should be between 0 and 14!");
            }
            ph = value;
        }
    }

    public double Turbidity
    {
        get => turbidity;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Turbidity should be 0 or positive!");
            }
            turbidity = value;
        }
    }

    public WaterSample(string sampleCode, string technician, double ph, double turbidity)
    {
        SampleCode = sampleCode;
        Technician = technician;
        PH = ph;
        Turbidity = turbidity;
    }

    public override string ToString()
    {
        return $"Sample Code: {SampleCode}\n" +
               $"Technician: {Technician}\n" +
               $"pH: {PH:F2}\n" +
               $"Turbidity: {Turbidity:F2} NTU";
    }
}