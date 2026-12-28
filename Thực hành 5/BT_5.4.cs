// Bài 5.4 - Bài 4: Phương trình bậc hai và trùng phương
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH5.Bai4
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

namespace BTTH5.Bai4
{
    class PTBH
    {
        protected double a, b, c;
        public PTBH() : this(1, 0, 0) { }
        public PTBH(double a, double b, double c) { this.a = a; this.b = b; this.c = c; }
        public void Nhap()
        {
            do a = Doc.Thuc("a (khác 0): "); while (a == 0);
            b = Doc.Thuc("b: "); c = Doc.Thuc("c: ");
        }
        protected List<double> NghiemBacHai()
        {
            double d = b * b - 4 * a * c;
            if (d < 0) return new List<double>();
            if (d == 0) return new List<double> { -b / (2 * a) };
            return new List<double> { (-b - Math.Sqrt(d)) / (2 * a), (-b + Math.Sqrt(d)) / (2 * a) };
        }
        protected static void In(List<double> x) =>
            Console.WriteLine(x.Count == 0 ? "Vô nghiệm" : "Nghiệm: " + string.Join("; ", x.Select(v => v.ToString("0.####"))));
        public virtual void Giai() => In(NghiemBacHai());
    }
    class PTTP : PTBH
    {
        public override void Giai()
        {
            var x = new List<double>();
            foreach (var t in NghiemBacHai())
            {
                if (t > 0) { x.Add(-Math.Sqrt(t)); x.Add(Math.Sqrt(t)); }
                else if (t == 0) x.Add(0);
            }
            x.Sort();
            In(x);
        }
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
            Console.WriteLine("ax^2 + bx + c = 0");
            PTBH p = new PTBH(); p.Nhap(); p.Giai();
            Console.WriteLine("ax^4 + bx^2 + c = 0");
            p = new PTTP(); p.Nhap(); p.Giai();
        }
    }
}
