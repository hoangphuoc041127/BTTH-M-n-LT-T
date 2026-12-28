// Bài 9.3 - Bài 3 (dùng namespace vehicle theo đề)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH9.Bai3
{
    // Đọc dữ liệu từ bàn phím, nhập sai thì nhập lại
    static class Doc
    {
        public static string Chuoi(string nhac)
        {
            Console.Write(nhac);
            string s = Console.ReadLine();
            if (s == null) Environment.Exit(0);
            return s.Trim();
        }
        public static int Nguyen(string nhac, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                if (int.TryParse(Chuoi(nhac), out int v) && v >= min && v <= max) return v;
                Console.WriteLine("Giá trị không hợp lệ, nhập lại.");
            }
        }
        public static double Thuc(string nhac, double min = double.MinValue, double max = double.MaxValue)
        {
            while (true)
            {
                string s = Chuoi(nhac).Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine("Giá trị không hợp lệ, nhập lại.");
            }
        }
    }
}

namespace BTTH9.Bai3 { static class Demo { static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }
        public static void Run() => vehicle.test.Test.Run(); } }

namespace vehicle
{
    using BTTH9.Bai3;
    public interface IVehicle { void input(); void display(); }
    public class Vehicles : IVehicle
    {
        protected string maker, model;
        protected double price;
        public Vehicles() { }
        public Vehicles(string maker, string model, double price) { this.maker = maker; this.model = model; this.price = price; }
        public string Maker { get => maker; set => maker = value; }
        public string Model { get => model; set => model = value; }
        public double Price { get => price; set => price = value; }
        public virtual void input()
        {
            maker = Doc.Chuoi("Hãng: "); model = Doc.Chuoi("Model: "); price = Doc.Thuc("Giá: ", 0);
        }
        public virtual void display() => Console.Write($"{maker}\t{model}\t{price:N0}");
    }
}
namespace vehicle.car
{
    using BTTH9.Bai3;
    public class Car : Vehicles
    {
        private string color;
        public override void input() { base.input(); color = Doc.Chuoi("Màu: "); }
        public override void display() { base.display(); Console.WriteLine($"\t{color}"); }
    }
}
namespace vehicle.truck
{
    using BTTH9.Bai3;
    public class Truck : Vehicles
    {
        private int truckload;
        public override void input() { base.input(); truckload = Doc.Nguyen("Tải trọng: ", 0); }
        public override void display() { base.display(); Console.WriteLine($"\t{truckload}"); }
    }
}
namespace vehicle.test
{
    using BTTH9.Bai3;
    public class Test
    {
        public static void Run()
        {
            var ds = new List<Vehicles>();
            while (true)
            {
                int c = Doc.Nguyen("\n1. Input\n2. Display\n3. Sort by price\n4. Search by model\n5. Exit\nChọn: ", 1, 5);
                if (c == 5) return;
                if (c == 1)
                {
                    ds.Clear();
                    for (int i = 0; i < 6; i++)
                    {
                        Console.WriteLine(i < 3 ? $"Car {i + 1}:" : $"Truck {i - 2}:");
                        Vehicles v = i < 3 ? new car.Car() : (Vehicles)new truck.Truck();
                        v.input(); ds.Add(v);
                    }
                }
                if (c == 2) ds.ForEach(v => v.display());
                if (c == 3)
                {
                    Console.WriteLine("Trước khi sắp xếp:"); ds.ForEach(v => v.display());
                    ds = ds.OrderBy(v => v.Price).ToList();
                    Console.WriteLine("Sau khi sắp xếp:"); ds.ForEach(v => v.display());
                }
                if (c == 4)
                {
                    string m = Doc.Chuoi("Model: ");
                    var kq = ds.FindAll(v => v.Model.Equals(m, StringComparison.OrdinalIgnoreCase));
                    if (kq.Count == 0) Console.WriteLine("Không tìm thấy");
                    kq.ForEach(v => v.display());
                }
            }
        }
    }
}
