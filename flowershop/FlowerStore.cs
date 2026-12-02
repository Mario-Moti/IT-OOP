using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegularExam
{
    public class FlowerStore
{
    private List<Flower> listOfFlower;
    private string name;

    public FlowerStore(string name)
    {
        this.Name = name;
        this.listOfFlower = new List<Flower>();
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (value.Length < 6)
            {
                throw new ArgumentException("Invalid flower store name!");
            }
            name = value;
        }
    }
    public void AddFlower(Flower flower)
    {
        listOfFlower.Add(flower);
    }

    public bool SellFlower(Flower flower)
    {
        foreach (var item in listOfFlower)
        {
            if (item.Type == flower.Type && item.Color == flower.Color)
            {
                listOfFlower.Remove(item);
                return true;
            }
        }
        return false;

    }

    public double CalculateTotalPrice()
    {
        return listOfFlower.Sum(x => x.Price);
    }

    public Flower GetFlowerWithHighestPrice()
    {
        return listOfFlower.OrderByDescending(fl => fl.Price).FirstOrDefault();
    }

    public Flower GetFlowerWithLowestPrice()
    {
        return listOfFlower.OrderBy(fl => fl.Price).FirstOrDefault();
    }

    public void RenameFlowerStore(string newName)
    {
        this.Name = newName;
    }

    public void SellAllFlowers()
    {
        listOfFlower.Clear();
    }

    public override string ToString()
    {
        if (listOfFlower.Count > 0)
        {
            return $"Flower store {this.name} has {listOfFlower.Count} flower/s: \n" +
                $"{string.Join("\n", listOfFlower)}";





        }
        else
        {
            return $"Flower store {this.name} has no available flowers.";
        }



    }
}
}
