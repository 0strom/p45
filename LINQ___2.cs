using System;
using System.Collections.Generic;
using System.Linq;

namespace LabWork
{
    public class Device
    {
        public string DeviceName { get; set; }
        public string Producer { get; set; }
        public decimal Cost { get; set; }
    }

    public class ProducerComparer : IEqualityComparer<Device>
    {
        public bool Equals(Device first, Device second)
        {
            if (first == null && second == null)
                return true;
            if (first == null || second == null)
                return false;

            string p1 = first.Producer == null ? "" : first.Producer.Trim().ToLower();
            string p2 = second.Producer == null ? "" : second.Producer.Trim().ToLower();
            return p1 == p2;
        }

        public int GetHashCode(Device item)
        {
            if (item == null || item.Producer == null)
                return 0;

            return item.Producer.Trim().ToLower().GetHashCode();
        }
    }

    public class Phone
    {
        public string Title { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public DateTime Released { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            RunTask1();
            RunTask2();
            RunTask3();
            RunTask4();
            RunTask5();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }

        static void RunTask1()
        {
            Console.WriteLine("1)");

            string[] arr1 = { "Ukraine", "Poland", "Germany", "France", "Poland", "Italy" };
            string[] arr2 = { "Poland", "Spain", "Germany", "Canada" };

            var q1 = (from item in arr1 select item).Except(from item in arr2 select item);
            var q2 = (from item in arr1 select item).Intersect(from item in arr2 select item);
            var q3 = (from item in arr1 select item).Union(from item in arr2 select item);
            var q4 = (from item in arr1 select item).Distinct();

            Console.Write("Diff: ");
            foreach (var c in q1)
            {
                Console.Write(c + " ");
            }
            Console.WriteLine();

            Console.Write("Intersect: ");
            foreach (var c in q2)
            {
                Console.Write(c + " ");
            }
            Console.WriteLine();

            Console.Write("Union: ");
            foreach (var c in q3)
            {
                Console.Write(c + " ");
            }
            Console.WriteLine();

            Console.Write("Distinct array: ");
            foreach (var c in q4)
            {
                Console.Write(c + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

   
        /// 
       
        static void RunTask2()
        {
            Console.WriteLine("2)");

            Device[] groupOne = new Device[]
            {
                new Device { DeviceName = "ThinkPad T14", Producer = "Lenovo", Cost = 1250m },
                new Device { DeviceName = "Galaxy Tab A9", Producer = "Samsung", Cost = 240m },
                new Device { DeviceName = "iPad Air", Producer = "Apple", Cost = 699m }
            };

            Device[] groupTwo = new Device[]
            {
                new Device { DeviceName = "Latitude 5540", Producer = "Dell", Cost = 1150m },
                new Device { DeviceName = "Galaxy S23 FE", Producer = "Samsung", Cost = 599m },
                new Device { DeviceName = "Yoga 7", Producer = "Lenovo", Cost = 980m }
            };

            ProducerComparer cmp = new ProducerComparer();

            var diff = (from d in groupOne select d).Except(from d in groupTwo select d, cmp);
            var inter = (from d in groupOne select d).Intersect(from d in groupTwo select d, cmp);
            var uni = (from d in groupOne select d).Union(from d in groupTwo select d, cmp);

            Console.WriteLine("Difference by producer (group One  group Two):");
            foreach (var item in diff)
            {
                Console.WriteLine("  " + item.DeviceName + " " + item.Producer + " " + item.Cost);
            }

            Console.WriteLine("Intersection by producer:");
            foreach (var item in inter)
            {
                Console.WriteLine("  " + item.DeviceName + " " + item.Producer + " " + item.Cost);
            }

            Console.WriteLine("Union by producer:");
            foreach (var item in uni)
            {
                Console.WriteLine("  " + item.DeviceName + " " + item.Producer + " " + item.Cost);
            }

            Console.WriteLine();
        }

        static Phone[] GetSamplePhones()
        {
            return new Phone[]
            {
                new Phone { Title = "iPhone 13", Brand = "Apple", Price = 650m, Released = new DateTime(2021, 9, 24) },
                new Phone { Title = "iPhone 13", Brand = "Apple", Price = 610m, Released = new DateTime(2021, 10, 5) },
                new Phone { Title = "iPhone 10", Brand = "Apple", Price = 310m, Released = new DateTime(2017, 11, 3) },
                new Phone { Title = "Galaxy S22", Brand = "Samsung", Price = 540m, Released = new DateTime(2022, 2, 25) },
                new Phone { Title = "Galaxy S22", Brand = "Samsung", Price = 490m, Released = new DateTime(2022, 3, 12) },
                new Phone { Title = "Xperia 10 V", Brand = "Sony", Price = 430m, Released = new DateTime(2023, 6, 15) },
                new Phone { Title = "Nokia 105", Brand = "Nokia", Price = 30m, Released = new DateTime(2019, 7, 1) },
                new Phone { Title = "Pixel 7a", Brand = "Google", Price = 450m, Released = new DateTime(2023, 5, 11) }
            };
        }

        static void PrintPhone(Phone p)
        {
            if (p == null)
            {
                Console.WriteLine("  <none>");
                return;
            }
            Console.WriteLine("  " + p.Title + " (" + p.Brand + ") $" + p.Price + " " + p.Released.ToString("yyyy-MM-dd"));
        }
        /// 
        static void RunTask3()
        {
            Console.WriteLine("3)");
            Phone[] phones = GetSamplePhones();
            string brandToCheck = "Apple";

            int countAll = (from p in phones select p).Count();
            int countOver100 = (from p in phones where p.Price > 100m select p).Count();
            int count400to700 = (from p in phones where p.Price >= 400m && p.Price <= 700m select p).Count();
            int countBrand = (from p in phones where p.Brand == brandToCheck select p).Count();

            decimal lowest = (from p in phones select p.Price).Min();
            Phone cheapestPhone = (from p in phones where p.Price == lowest select p).FirstOrDefault();

            decimal highest = (from p in phones select p.Price).Max();
            Phone priciestPhone = (from p in phones where p.Price == highest select p).FirstOrDefault();

            DateTime minDate = (from p in phones select p.Released).Min();
            Phone oldest = (from p in phones where p.Released == minDate select p).FirstOrDefault();

            DateTime maxDate = (from p in phones select p.Released).Max();
            Phone newest = (from p in phones where p.Released == maxDate select p).FirstOrDefault();

            decimal avg = (from p in phones select p.Price).Average();

            Console.WriteLine("Total count: " + countAll);
            Console.WriteLine("Price>100: " + countOver100);
            Console.WriteLine("Price between 400 and 700: " + count400to700);
            Console.WriteLine("Count for " + brandToCheck + ": " + countBrand);

            Console.WriteLine("Min: $" + lowest);
            PrintPhone(cheapestPhone);

            Console.WriteLine("Max: $" + highest);
            PrintPhone(priciestPhone);

            Console.WriteLine("Oldest:");
            PrintPhone(oldest);

            Console.WriteLine("Newest:");
            PrintPhone(newest);

            Console.WriteLine("Avg: $" + Math.Round(avg, 2));
            Console.WriteLine();
        }

        /// 
        static void RunTask4()
        {
            Console.WriteLine("4)");
            Phone[] phones = GetSamplePhones();

            var top5Exp = (from p in phones orderby p.Price descending select p).Take(5);
            var top5Cheap = (from p in phones orderby p.Price ascending select p).Take(5);
            var oldest3 = (from p in phones orderby p.Released ascending select p).Take(3);
            var newest3 = (from p in phones orderby p.Released descending select p).Take(3);
            var skip1Take2 = (from p in phones orderby p.Price descending select p).Skip(1).Take(2);

            Console.WriteLine("5 most expensive");
            foreach (var p in top5Exp) PrintPhone(p);

            Console.WriteLine("5 cheapest:");
            foreach (var p in top5Cheap) PrintPhone(p);

            Console.WriteLine("3 oldest");
            foreach (var p in oldest3) PrintPhone(p);

            Console.WriteLine("3 newest");
            foreach (var p in newest3) PrintPhone(p);

            Console.WriteLine("Skip 1 expensive and take next 2");
            foreach (var p in skip1Take2) PrintPhone(p);

            Console.WriteLine();
        }

        
        static void RunTask5()
        {
            Console.WriteLine("5)");
            Phone[] phones = GetSamplePhones();

            var byBrand = from p in phones
                          group p by p.Brand into grp
                          select new
                          {
                              Name = grp.Key,
                              Total = grp.Count()
                          };

            var byModel = from p in phones
                          group p by p.Title into grp
                          select new
                          {
                              ModelName = grp.Key,
                              Total = grp.Count()
                          };

            var byYear = from p in phones
                         group p by p.Released.Year into grp
                         orderby grp.Key ascending
                         select new
                         {
                             ReleaseYear = grp.Key,
                             Total = grp.Count()
                         };


            Console.WriteLine("Stats by manufacturer:");
            foreach (var row in byBrand)
            {
                Console.WriteLine("  " + row.Name + " " + row.Total);
            }


            Console.WriteLine("Stats by model:");
            foreach (var row in byModel)
            {
                Console.WriteLine("  " + row.ModelName + " " + row.Total);
            }


            Console.WriteLine("Stats by year:");
            foreach (var row in byYear)
            {
                Console.WriteLine("  " + row.ReleaseYear + " " + row.Total);
            }

        }
    }
}