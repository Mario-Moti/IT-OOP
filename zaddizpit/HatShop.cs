using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RegularExam
{
    public class HatShop
    {
        private string name;
        private List<Hat> hats;

        public HatShop(string name)
        {
            Name = name;
            hats= new List<Hat>();
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (value.Length < 6)
                {
                    throw new ArgumentException("Invalid hat shop name!");
                }
                name = value;
            }
        }

        public void AddHat(Hat hat)
        {
           hats.Add(hat);
        }

        public bool SellHat(Hat hat)
        {
          for (int i = 0; i < hats.Count; i++)
            {
                if (hats[i].Type == hat.Type && hats[i].Price==hat.Price && hats[i].Color==hat.Color)
                {
                    hats.RemoveAt(i);
                    return true;
                }
            }
          return false;
        }

        public double CalculateTotalPrice()
        {
            return hats.Sum(x=>x.Price);
        }

        public Hat GetHatWithHighestPrice()
        {
           return hats.OrderByDescending(x => x.Price).FirstOrDefault();
        }

        public Hat GetHatWithLowestPrice()
        {
            return hats.OrderBy(x => x.Price).FirstOrDefault();
        }

        public void RenameHatShop(string newName)
        {
            Name = newName;
        }

        public void SellAllHats()
        {
            hats.Clear();
        }

        public override string ToString()
        {
            if (hats.Count > 0)
            {
                return $"Hat Shop {Name} has {hats.Count} hat/s:\n" + string.Join("\n", hats);
            }
            else
            {
                return $"Hat Shop {Name} has no available hats.";
            }
        }
    }
    
}
