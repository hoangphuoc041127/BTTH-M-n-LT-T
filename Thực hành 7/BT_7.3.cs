// Bài 7.3 - Bài 3: Cho thuê xe
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH7.Bai3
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

namespace BTTH7.Bai3
{
    abstract class Xe
    {
        public abstract void Nhap();
        public abstract void Hien();
        public abstract double TinhTien(int soGio);
    }
    class XeKhach : Xe        // xe du lịch
    {
        public override void Nhap() { }
        public override void Hien() => Console.Write("Du lịch");
        public override double TinhTien(int h) => 250000 + 70000.0 * (h - 1);
    }
    class XeTai : Xe
    {
        public override void Nhap() { }
        public override void Hien() => Console.Write("Xe tải");
        public override double TinhTien(int h) => 220000 + 85000.0 * (h - 1);
    }
    class Khach
    {
        private string hoTen;
        private int soGio;
        private Xe xe;
        public void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên: ");
            soGio = Doc.Nguyen("Số giờ thuê: ", 1, 10000);
            xe = Doc.Nguyen("1. Xe du lịch  2. Xe tải: ", 1, 2) == 1 ? new XeKhach() : (Xe)new XeTai();
        }
        public double TinhTien() => xe.TinhTien(soGio);
        public void Hien() { Console.Write($"{hoTen}\t{soGio}\t{TinhTien():N0}\t"); xe.Hien(); Console.WriteLine(); }
    }
    class QuanLy
    {
        private readonly List<Khach> ds = new List<Khach>();
        public void Nhap()
        {
            int n = Doc.Nguyen("Số lượt thuê: ", 1, 500);
            for (int i = 0; i < n; i++) { var k = new Khach(); k.Nhap(); ds.Add(k); }
        }
        public void Hien() { foreach (var k in ds) k.Hien(); }
        public double TongTien() => ds.Sum(k => k.TinhTien());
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
            Console.WriteLine($"Tổng tiền: {q.TongTien():N0} đ");
        }
    }
}
