// Bài 4.1 - Bài 1: Tổng dãy ma trận cùng cấp n
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH4.Bai1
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

namespace BTTH4.Bai1
{
    class MaTran
    {
        public static int N { get; set; }          // cấp, dùng chung
        private readonly double[,] a;
        public MaTran() { a = new double[N, N]; }
        public double this[int i, int j] { get => a[i, j]; set => a[i, j] = value; }
        public void Nhap()
        {
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++) a[i, j] = Doc.Thuc($"  a[{i},{j}] = ");
        }
        public void Hien()
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++) Console.Write($"{a[i, j],8:0.##}");
                Console.WriteLine();
            }
        }
        public MaTran Cong(MaTran b)
        {
            var c = new MaTran();
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++) c.a[i, j] = a[i, j] + b.a[i, j];
            return c;
        }
    }
    class QuanLy
    {
        private MaTran[] ds;
        public void Nhap()
        {
            MaTran.N = Doc.Nguyen("Cấp ma trận n: ", 1, 20);
            ds = new MaTran[Doc.Nguyen("Số ma trận: ", 1, 50)];
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine($"Ma trận {i + 1}:");
                ds[i] = new MaTran(); ds[i].Nhap();
            }
        }
        public void Hien() { foreach (var m in ds) { m.Hien(); Console.WriteLine(); } }
        public MaTran Tong() => ds.Aggregate(new MaTran(), (t, m) => t.Cong(m));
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
            var q = new QuanLy(); q.Nhap(); q.Hien();
            Console.WriteLine("Tổng:"); q.Tong().Hien();
        }
    }
}
