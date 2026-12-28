// Bài 4.4 - Bài 4: PhanTu, DaThuc, QLDT
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH4.Bai4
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

namespace BTTH4.Bai4
{
    class PhanTu
    {
        private double heso;
        private int mu;
        public PhanTu() : this(0, 0) { }
        public PhanTu(double heso, int mu) { this.heso = heso; this.mu = mu; }
        public double HeSo => heso;
        public int Mu => mu;
        public void Nhap() { heso = Doc.Thuc("Hệ số: "); mu = Doc.Nguyen("Số mũ: ", 0); }
        public void HienThi() => Console.Write($"({heso})x^{mu}");
    }
    class DaThuc
    {
        private int n;
        private PhanTu[] p;
        public DaThuc() : this(0) { }
        public DaThuc(int n) { this.n = n; p = Enumerable.Range(0, n + 1).Select(i => new PhanTu(0, n - i)).ToArray(); }
        public void Nhap()
        {
            n = Doc.Nguyen("Bậc đa thức: ", 0, 50);
            p = new PhanTu[n + 1];
            for (int i = 0; i <= n; i++) p[i] = new PhanTu(Doc.Thuc($"a{i} (của x^{n - i}): "), n - i);
        }
        public void HienThi()
        {
            for (int i = 0; i <= n; i++) { if (i > 0) Console.Write(" + "); p[i].HienThi(); }
            Console.WriteLine();
        }
        public double Tinh(double x) => p.Sum(t => t.HeSo * Math.Pow(x, t.Mu));
        public DaThuc Cong(DaThuc b)
        {
            var c = new DaThuc(Math.Max(n, b.n));
            for (int i = 0; i <= c.n; i++)
            {
                int mu = c.n - i;
                double h = p.Concat(b.p).Where(t => t.Mu == mu).Sum(t => t.HeSo);
                c.p[i] = new PhanTu(h, mu);
            }
            return c;
        }
    }
    class QLDT
    {
        private readonly List<DaThuc> ds = new List<DaThuc>();
        public void Nhap()
        {
            int m = Doc.Nguyen("Số đa thức: ", 1, 50);
            for (int i = 0; i < m; i++) { var d = new DaThuc(); d.Nhap(); ds.Add(d); }
        }
        public DaThuc Tong() => ds.Aggregate((a, b) => a.Cong(b));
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
            var q = new QLDT(); q.Nhap();
            var t = q.Tong();
            Console.Write("Tổng các đa thức: "); t.HienThi();
            double x = Doc.Thuc("Nhập x: ");
            Console.WriteLine($"Giá trị của tổng tại x = {t.Tinh(x)}");
        }
    }
}
