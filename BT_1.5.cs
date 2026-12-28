// Bài 1.5 - Bài 5: Ma trận
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH1.Bai5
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

namespace BTTH1.Bai5
{
    class MaTran
    {
        private readonly int sh, sc;
        private readonly double[,] a;
        public MaTran(int sh, int sc) { this.sh = sh; this.sc = sc; a = new double[sh, sc]; }
        public void nhap()
        {
            for (int i = 0; i < sh; i++)
                for (int j = 0; j < sc; j++) a[i, j] = Doc.Thuc($"  a[{i},{j}] = ");
        }
        public void print()
        {
            for (int i = 0; i < sh; i++)
            {
                for (int j = 0; j < sc; j++) Console.Write($"{a[i, j],8:0.##}");
                Console.WriteLine();
            }
        }
        public bool tuongThich(MaTran b) => sc == b.sh;                    // nhân được
        public bool cungCo(MaTran b) => sh == b.sh && sc == b.sc;          // cộng, trừ được
        public bool maTranVuong() => sh == sc;
        private MaTran Tao(int h, int c, Func<int, int, double> f)
        {
            var m = new MaTran(h, c);
            for (int i = 0; i < h; i++)
                for (int j = 0; j < c; j++) m.a[i, j] = f(i, j);
            return m;
        }
        public MaTran cong(MaTran b) => Tao(sh, sc, (i, j) => a[i, j] + b.a[i, j]);
        public MaTran hieu(MaTran b) => Tao(sh, sc, (i, j) => a[i, j] - b.a[i, j]);
        public MaTran doiDau() => Tao(sh, sc, (i, j) => -a[i, j]);
        public MaTran chuyenVi() => Tao(sc, sh, (i, j) => a[j, i]);
        public MaTran tich(MaTran b) => Tao(sh, b.sc, (i, j) =>
        {
            double s = 0;
            for (int k = 0; k < sc; k++) s += a[i, k] * b.a[k, j];
            return s;
        });
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        static MaTran Nhap(string ten)
        {
            var m = new MaTran(Doc.Nguyen($"Số hàng {ten}: ", 1, 20), Doc.Nguyen($"Số cột {ten}: ", 1, 20));
            m.nhap();
            return m;
        }
        public static void Run()
        {
            MaTran a = Nhap("A"), b = Nhap("B");
            if (a.cungCo(b))
            {
                Console.WriteLine("A + B:"); a.cong(b).print();
                Console.WriteLine("A - B:"); a.hieu(b).print();
            }
            else Console.WriteLine("Không cộng, trừ được.");
            if (a.tuongThich(b)) { Console.WriteLine("A x B:"); a.tich(b).print(); }
            else Console.WriteLine("Không nhân được.");
            Console.WriteLine("-A:"); a.doiDau().print();
            Console.WriteLine("Chuyển vị A:"); a.chuyenVi().print();
            Console.WriteLine("A vuông: " + (a.maTranVuong() ? "Có" : "Không"));
        }
    }
}
