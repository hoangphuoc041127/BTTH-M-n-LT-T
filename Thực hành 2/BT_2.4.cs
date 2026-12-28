// Bài 2.4 - Bài 4: Đa thức
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH2.Bai4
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

namespace BTTH2.Bai4
{
    class DaThuc
    {
        private int n;          // bậc
        private double[] a;     // a[i] là hệ số của x^i
        public DaThuc() { n = 0; a = null; }
        public DaThuc(int n) { this.n = n; a = new double[n + 1]; }   // bậc n cần n+1 hệ số
        public void Nhap()
        {
            for (int i = n; i >= 0; i--) a[i] = Doc.Thuc($"  Hệ số x^{i}: ");
        }
        public void Hien()
        {
            if (a == null) { Console.WriteLine("0"); return; }
            var so = Enumerable.Range(0, n + 1).Reverse().Where(i => a[i] != 0).Select(i => $"({a[i]})x^{i}").ToList();
            Console.WriteLine(so.Count == 0 ? "0" : string.Join(" + ", so));
        }
        private double HeSo(int i) => a != null && i <= n ? a[i] : 0;
        private DaThuc Gop(DaThuc b, int dau)
        {
            var c = new DaThuc(Math.Max(n, b.n));
            for (int i = 0; i <= c.n; i++) c.a[i] = HeSo(i) + dau * b.HeSo(i);
            return c;
        }
        public DaThuc Cong(DaThuc b) => Gop(b, 1);
        public DaThuc Tru(DaThuc b) => Gop(b, -1);
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        static DaThuc Nhap(string ten)
        {
            var p = new DaThuc(Doc.Nguyen($"Bậc của {ten}: ", 0, 50));
            p.Nhap();
            return p;
        }
        public static void Run()
        {
            DaThuc p = Nhap("P"), q = Nhap("Q");
            Console.Write("P + Q = "); p.Cong(q).Hien();
            Console.Write("P - Q = "); p.Tru(q).Hien();
        }
    }
}
