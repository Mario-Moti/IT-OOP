using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

public class Program
{
    public static void Main(string[] args)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

        Controller controller = new Controller();
        bool isRunning = true;

        while (isRunning)
        {
            string[] splittedInput = Console.ReadLine().Split();
            string command = splittedInput[0];
            List<string> arguments = splittedInput.Skip(1).ToList();
            string result = "";

            try
            {
                switch (command)
                {
                    case "AddStation":
                        result = controller.AddStation(arguments);
                        break;
                    case "AddSample":
                        result = controller.AddSample(arguments);
                        break;
                    case "GetAverageTurbidity":
                        result = controller.GetAverageTurbidity(arguments);
                        break;
                    case "GetSamplesAboveTurbidity":
                        result = controller.GetSamplesAboveTurbidity(arguments);
                        break;
                    case "GetSamplesOutsidePHRange":
                        result = controller.GetSamplesOutsidePHRange(arguments);
                        break;
                    case "End":
                        isRunning = false;
                        break;
                    default:
                        result = "Invalid command";
                        break;
                }

                if (!isRunning)
                {
                    break;
                }

                Console.WriteLine(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
