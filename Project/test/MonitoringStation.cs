using System;
using System.Collections.Generic;
using System.Linq;

public class MonitoringStation
{
    private string name;
    private readonly List<WaterSample> samples;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length < 2 || value.Length > 40)
            {
                throw new ArgumentException("Station name should be between 2 and 40 characters!");
            }
            name = value;
        }
    }

    public MonitoringStation(string name)
    {
        Name = name;
        samples = new List<WaterSample>();
    }

    public void AddSample(WaterSample sample)
    {
        samples.Add(sample);
    }

    public double AverageTurbidity()
    {
        if (samples.Count == 0)
        {
            return 0;
        }

        return samples.Average(s => s.Turbidity);
    }

    public List<WaterSample> GetSamplesAboveTurbidity(double minTurbidity)
    {
        return samples
            .Where(s => s.Turbidity >= minTurbidity)
            .OrderByDescending(s => s.Turbidity)
            .ThenBy(s => s.SampleCode, StringComparer.Ordinal)
            .ToList();
    }

    public List<WaterSample> GetSamplesOutsidePHRange(double minPH, double maxPH)
    {
        return samples
            .Where(s => s.PH < minPH || s.PH > maxPH)
            .OrderBy(s => s.SampleCode, StringComparer.Ordinal)
            .ToList();
    }

    public override string ToString()
    {
        return $"Station: {Name}\nTotal Samples: {samples.Count}";
    }
}