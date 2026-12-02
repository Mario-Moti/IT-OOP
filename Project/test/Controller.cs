using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public class Controller
{
    private readonly Dictionary<string, MonitoringStation> stations;

    public Controller()
    {
        stations = new Dictionary<string, MonitoringStation>();
    }

    public string AddStation(List<string> args)
    {
        string name = args[0];
        MonitoringStation station = new MonitoringStation(name);
        stations[name] = station;
        return $"Created MonitoringStation {name}!";
    }

    public string AddSample(List<string> args)
    {
        string stationName = args[0];
        string sampleCode = args[1];
        string technician = args[2];
        double ph = double.Parse(args[3], CultureInfo.InvariantCulture);
        double turbidity = double.Parse(args[4], CultureInfo.InvariantCulture);
        string type = args[5];
        double additionalValue = double.Parse(args[6], CultureInfo.InvariantCulture);

        WaterSample sample;
        if (type == "river")
        {
            sample = new RiverSample(sampleCode, technician, ph, turbidity, additionalValue);
        }
        else if (type == "drinking")
        {
            sample = new DrinkingWaterSample(sampleCode, technician, ph, turbidity, additionalValue);
        }
        else
        {
            throw new ArgumentException("Invalid sample type!");
        }

        stations[stationName].AddSample(sample);
        return $"Created WaterSample {sampleCode} in MonitoringStation {stationName}!";
    }

    public string GetAverageTurbidity(List<string> args)
    {
        string stationName = args[0];
        double averageTurbidity = stations[stationName].AverageTurbidity();
        return $"The average turbidity is: {averageTurbidity:F2} NTU";
    }

    public string GetSamplesAboveTurbidity(List<string> args)
    {
        string stationName = args[0];
        double minTurbidity = double.Parse(args[1], CultureInfo.InvariantCulture);

        List<WaterSample> foundSamples = stations[stationName].GetSamplesAboveTurbidity(minTurbidity);
        if (foundSamples.Count == 0)
        {
            return "No samples found.";
        }

        return string.Join("\n", foundSamples.Select(s => s.ToString()));
    }

    public string GetSamplesOutsidePHRange(List<string> args)
    {
        string stationName = args[0];
        double minPH = double.Parse(args[1], CultureInfo.InvariantCulture);
        double maxPH = double.Parse(args[2], CultureInfo.InvariantCulture);

        List<WaterSample> foundSamples = stations[stationName].GetSamplesOutsidePHRange(minPH, maxPH);
        if (foundSamples.Count == 0)
        {
            return "No samples found.";
        }

        return string.Join("\n", foundSamples.Select(s => s.ToString()));
    }
}