// Bài 3.5 - Bài 5: Vector
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH3.Bai5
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

namespace BTTH3.Bai5
{
    class Vecto
    {
        private readonly double[] a;
        public Vecto(int n) { a = new double[n]; }
        public Vecto(Vecto v) { a = (double[])v.a.Clone(); }     // phương thức sao chép
        public void Nhap() { for (int i = 0; i < a.Length; i++) a[i] = Doc.Thuc($"  v[{i}] = "); }
        public void Hien() => Console.WriteLine("(" + string.Join(", ", a) + ")");
        public Vecto Tong(Vecto b) { var c = new Vecto(this); for (int i = 0; i < a.Length; i++) c.a[i] += b.a[i]; return c; }
        public Vecto Hieu(Vecto b) { var c = new Vecto(this); for (int i = 0; i < a.Length; i++) c.a[i] -= b.a[i]; return c; }
        public double Tich(Vecto b) => a.Select((x, i) => x * b.a[i]).Sum();   // tích vô hướng
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        public static void Run()
        {
            int n = Doc.Nguyen("Số chiều: ", 1, 100);
            Vecto a = new Vecto(n), b = new Vecto(n);
            Console.WriteLine("Vector a:"); a.Nhap();
            Console.WriteLine("Vector b:"); b.Nhap();
            Console.Write("Tổng: "); a.Tong(b).Hien();
            Console.Write("Hiệu: "); a.Hieu(b).Hien();
            Console.WriteLine($"Tích vô hướng: {a.Tich(b)}");
        }
    }
}
