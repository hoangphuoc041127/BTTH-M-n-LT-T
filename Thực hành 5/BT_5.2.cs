// Bài 5.2 - Bài 2: Tam giác và tứ diện
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH5.Bai2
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

namespace BTTH5.Bai2
{
    class TamGiac
    {
        protected double a, b, c;
        public TamGiac() : this(1, 1, 1) { }
        public TamGiac(double a, double b, double c) { this.a = a; this.b = b; this.c = c; }
        public virtual void Nhap()
        {
            while (true)
            {
                a = Doc.Thuc("Cạnh a: ", 0); b = Doc.Thuc("Cạnh b: ", 0); c = Doc.Thuc("Cạnh c: ", 0);
                if (a + b > c && a + c > b && b + c > a) return;
                Console.WriteLine("Không phải ba cạnh tam giác, nhập lại.");
            }
        }
        public double DienTich()
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
        public virtual void Hien() => Console.WriteLine($"a={a}, b={b}, c={c}, S={DienTich():0.###}");
    }
    class TuDien : TamGiac
    {
        private double h;
        public override void Nhap() { base.Nhap(); h = Doc.Thuc("Chiều cao h: ", 0); }
        public double TheTich() => h * DienTich() / 3;
        public override void Hien() { base.Hien(); Console.WriteLine($"h={h}, V={TheTich():0.###}"); }
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        public static void Run() { TamGiac t = new TuDien(); t.Nhap(); t.Hien(); }
    }
}
