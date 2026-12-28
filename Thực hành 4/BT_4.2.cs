// Bài 4.2 - Bài 2: Quản lý lương công ty ABC
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH4.Bai2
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

namespace BTTH4.Bai2
{
    class NhanVien
    {
        public static double LuongCoBan = 2340000;
        public string HoTen { get; set; }
        public string QueQuan { get; set; }
        public double HeSoLuong { get; set; }
        public void Nhap()
        {
            HoTen = Doc.Chuoi("Họ tên: ");
            QueQuan = Doc.Chuoi("Quê quán: ");
            HeSoLuong = Doc.Thuc("Hệ số lương: ", 0);
        }
        public double TinhLuong() => HeSoLuong * LuongCoBan;
        public void Hien() => Console.WriteLine($"{HoTen}\t{QueQuan}\t{HeSoLuong}\t{TinhLuong():N0}");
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
            NhanVien.LuongCoBan = Doc.Thuc("Lương cơ bản: ", 0);
            var ds = new NhanVien[Doc.Nguyen("Số nhân viên: ", 1, 500)];
            for (int i = 0; i < ds.Length; i++) { ds[i] = new NhanVien(); ds[i].Nhap(); }
            Console.WriteLine("-- Bảng lương --");
            foreach (var v in ds) v.Hien();
            double max = ds.Max(v => v.HeSoLuong);
            Console.WriteLine("-- Hệ số lương cao nhất --");
            foreach (var v in ds.Where(v => v.HeSoLuong == max)) v.Hien();
            Console.WriteLine("-- Sắp xếp theo họ tên --");
            foreach (var v in ds.OrderBy(v => v.HoTen, StringComparer.Create(new CultureInfo("vi-VN"), true))) v.Hien();
        }
    }
}
