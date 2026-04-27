using System.Diagnostics.Metrics;
using System.Linq;
using static G_NET_42_LINQ_2.DataSources.Source;
namespace G_NET_42_LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int page = 2;
            int pageSize = 5;

            int[] ids = { 3, 9, 13, 18 };

            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = ProductList.OrderByDescending(p=>p.UnitPrice).Take(3);

            //var result = ProductList.Skip((page - 1) * pageSize).Take(pageSize);

            //var result = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p=>p.UnitPrice<25);

            //Console.WriteLine(ProductList.Where(p=>p.Category == "Seafood").All(p=>p.UnitsInStock>0));

            //Console.WriteLine(ids.Contains(9));

            //var result = ProductList.GroupBy(p => p.Category);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"{group.Key}: ");
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    Console.WriteLine("-----------------------------------");
            //}

            //var result = ProductList.GroupBy(p => p.Category);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"{group.Key}: ");
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item.ProductName);
            //    }
            //    Console.WriteLine("-----------------------------------");
            //}

            //var result = ProductList.GroupBy(p => p.Category).Where(g=>g.Count()>3);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //}

            //var result = from c in CustomerList
            //             group c by c.Country
            //             into Countries
            //             select new
            //             {
            //                 Country = Countries.Key,
            //                 Count = Countries.Count(),
            //                 TotalOrderValue = Countries.SelectMany(o => o.Orders).Sum(o => o.Total),
            //             };

            //Console.WriteLine(ProductList.Sum(p=>p.UnitsInStock));
            //Console.WriteLine(ProductList.MaxBy(p=>p.UnitPrice));
            //Console.WriteLine(ProductList.MinBy(p=>p.UnitPrice));

            //var result = ProductList.Select(p=>p.Category).Distinct();

            //var result = setA.Except(setB);

            //var result = ProductList.ToDictionary(p => p.ProductID);

            //Console.WriteLine(result[18]);

            //Console.WriteLine(ProductList.First(p=>p.UnitPrice>50));
            //Console.WriteLine(ProductList.FirstOrDefault(p=>p.UnitPrice>500));

            //var r1 = Enumerable.Range(1, 12).ToList();
            //var r2 = Enumerable.Repeat(7, 12).ToList();

            //var result = r1.Zip(r2, (x, y) => $"{x} * {y} = {x * y}");

            //var result = ProductList.FirstOrDefault(p=>p.UnitPrice>50);

            //var result = Enumerable.Range(1, 30).Where(n => n %2 == 0);

            //var prod = ProductList.Take(3).Select(x => x.ProductName).ToList();
            //var cust = CustomerList.Take(3).Select(x => x.CompanyName).ToList();

            //var result = prod.Zip(cust, (x, y) => $"{x} - {y}");
            var prod = ProductList.Select(x => x.ProductName).ToList();
            var cust = CustomerList.Select(x => x.CompanyName).ToList();

            var result = prod.Zip(cust, (x, y) => $"{x} sold to {y}");

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
    }
}
