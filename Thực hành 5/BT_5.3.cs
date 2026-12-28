// Bài 5.3 - Bài 3: Ma trận vuông (k bắt đầu từ 0)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH5.Bai3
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

namespace BTTH5.Bai3
{
    class MaTran
    {
        protected int sh, sc;
        protected double[,] a;
        public MaTran(int sh, int sc) { this.sh = sh; this.sc = sc; a = new double[sh, sc]; }
        public void Nhap()
        {
            for (int i = 0; i < sh; i++)
                for (int j = 0; j < sc; j++) a[i, j] = Doc.Thuc($"  a[{i},{j}] = ");
        }
    }
    class MaTranVuong : MaTran
    {
        public MaTranVuong(int n) : base(n, n) { }
        public double getDeterminant()      // khử Gauss
        {
            var m = (double[,])a.Clone();
            double det = 1;
            for (int c = 0; c < sh; c++)
            {
                int p = c;
                for (int r = c + 1; r < sh; r++) if (Math.Abs(m[r, c]) > Math.Abs(m[p, c])) p = r;
                if (Math.Abs(m[p, c]) < 1e-12) return 0;
                if (p != c)
                {
                    for (int j = 0; j < sh; j++) (m[p, j], m[c, j]) = (m[c, j], m[p, j]);
                    det = -det;
                }
                det *= m[c, c];
                for (int r = c + 1; r < sh; r++)
                {
                    double f = m[r, c] / m[c, c];
                    for (int j = c; j < sh; j++) m[r, j] -= f * m[c, j];
                }
            }
            return det;
        }
        private double Tong(Func<int, int, bool> chon)
        {
            double s = 0;
            for (int i = 0; i < sh; i++)
                for (int j = 0; j < sc; j++) if (chon(i, j)) s += a[i, j];
            return s;
        }
        public double duongCheoChinh() => duongCheoChinhK(0);
        public double duongCheoPhu() => duongCheoPhuK(0);
        public double duongCheoChinhK(int k) => Tong((i, j) => j - i == k);
        public double duongCheoPhuK(int k) => Tong((i, j) => i + j == sh - 1 + k);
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
            int n = Doc.Nguyen("Cấp n: ", 1, 20);
            var m = new MaTranVuong(n); m.Nhap();
            int k = Doc.Nguyen("Đường chéo thứ k (âm: phía dưới/trên): ", 1 - n, n - 1);
            Console.WriteLine($"Định thức = {m.getDeterminant():0.###}");
            Console.WriteLine($"Chéo chính = {m.duongCheoChinh()}, chéo phụ = {m.duongCheoPhu()}");
            Console.WriteLine($"Chéo chính thứ k = {m.duongCheoChinhK(k)}, chéo phụ thứ k = {m.duongCheoPhuK(k)}");
        }
    }
}
