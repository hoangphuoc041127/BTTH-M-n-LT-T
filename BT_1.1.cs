// Bài 1.1 - Bài 1: Lớp Diem
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH1.Bai1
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

namespace BTTH1.Bai1
{
    class Diem
    {
        private double x;
        private double y;
        public Diem() : this(0, 0) { }
        public Diem(double x, double y) { this.x = x; this.y = y; }
        public void nhap() { x = Doc.Thuc("  x = "); y = Doc.Thuc("  y = "); }
        public void hienThi() => Console.WriteLine($"({x}, {y})");
        public double khoangCach(Diem d) => Math.Sqrt(Math.Pow(x - d.x, 2) + Math.Pow(y - d.y, 2));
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
            Diem a = new Diem(), b = new Diem();
            Console.WriteLine("Điểm A:"); a.nhap();
            Console.WriteLine("Điểm B:"); b.nhap();
            a.hienThi(); b.hienThi();
            Console.WriteLine($"Khoảng cách AB = {a.khoangCach(b):0.###}");
        }
    }
}
