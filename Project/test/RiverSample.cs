using System;

public class RiverSample : WaterSample
{
    private double flowSpeed;

    public double FlowSpeed
    {
        get => flowSpeed;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Flow speed should be 0 or positive!");
            }
            flowSpeed = value;
        }
    }

    public RiverSample(string sampleCode, string technician, double ph,
        double turbidity, double flowSpeed)
        : base(sampleCode, technician, ph, turbidity)
    {
        FlowSpeed = flowSpeed;
    }

    public override string ToString()
    {
        return $"{base.ToString()}\nFlow Speed: {FlowSpeed:F2} m/s";
    }
}