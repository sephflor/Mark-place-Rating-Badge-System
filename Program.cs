using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_33
{
    public class Seller
    {
        public string Name { get; set; }
        public List<double> Ratings { get; set; }
        public int Sales { get; set; }
        public int Cancellations { get; set; }
        public string Badge { get; set; }

        public Seller(string name)
        {
            Name = name;
            Ratings = new List<double>();
            Sales = 0;
            Cancellations = 0;
            Badge = "None";
        }

        public void AddRating(double rating)
        {
            Ratings.Add(rating);
        }

        public void UpdateSales(int sales)
        {
            Sales += sales;
        }

        public void UpdateCancellations(int cancellations)
        {
            Cancellations += cancellations;
        }

        public void ComputeBadge()
        {
            double averageRating = Ratings.Any() ? Ratings.Average() : 0;
            double cancellationRate = (double)Cancellations / Sales;

            if (averageRating >= 4.5 && cancellationRate < 0.1)
                Badge = "Gold";
            else if (averageRating >= 4.0 && cancellationRate < 0.2)
                Badge = "Silver";
            else
                Badge = "Bronze";
        }
    }

    public class Program
    {
        public static void Main()
        {
            List<Seller> sellers = new List<Seller>
        {
            new Seller("Seller A"),
            new Seller("Seller B"),
            new Seller("Seller C")
        };

            sellers[0].AddRating(4.8);
            sellers[0].UpdateSales(100);
            sellers[0].UpdateCancellations(5);
            sellers[0].ComputeBadge();

            sellers[1].AddRating(4.2);
            sellers[1].UpdateSales(80);
            sellers[1].UpdateCancellations(10);
            sellers[1].ComputeBadge();

            sellers[2].AddRating(3.5);
            sellers[2].UpdateSales(50);
            sellers[2].UpdateCancellations(20);
            sellers[2].ComputeBadge();

            var sortedSellers = sellers.OrderByDescending(s => s.Badge).ThenBy(s => s.Name);

            foreach (var seller in sortedSellers)
            {
                Console.WriteLine($"{seller.Name}: Badge - {seller.Badge}");
            }
        }
    }
}