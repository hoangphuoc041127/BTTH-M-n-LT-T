// Bài 3.1 - Bài 1: Phân số (nạp chồng phương thức)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH3.Bai1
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

namespace BTTH3.Bai1
{
    class Phanso
    {
        private int ts, ms;
        public Phanso() { ts = 0; ms = 1; }
        public Phanso(int ts, int ms)
        {
            if (ms == 0) throw new ArgumentException("Mẫu số phải khác 0");
            this.ts = ts; this.ms = ms;
        }
        public void Nhap()
        {
            ts = Doc.Nguyen("Tử số: ");
            do ms = Doc.Nguyen("Mẫu số (khác 0): "); while (ms == 0);
        }
        public Phanso Cong(Phanso p) => new Phanso(ts * p.ms + p.ts * ms, ms * p.ms);
        public Phanso Cong(int k) => new Phanso(ts + k * ms, ms);
        public Phanso Tru(Phanso p) => new Phanso(ts * p.ms - p.ts * ms, ms * p.ms);
        public Phanso Tru(int k) => new Phanso(ts - k * ms, ms);
        public void In() => Console.WriteLine($"{ts}/{ms}");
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
            Phanso a = new Phanso(), b = new Phanso();
            a.Nhap(); b.Nhap();
            int k = Doc.Nguyen("Số nguyên k: ");
            Console.Write("a + b = "); a.Cong(b).In();
            Console.Write("a + k = "); a.Cong(k).In();
            Console.Write("a - b = "); a.Tru(b).In();
            Console.Write("a - k = "); a.Tru(k).In();
        }
    }
}
