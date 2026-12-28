// Bài 7.5 - Bài 5: Nhân viên và người quản lý
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH7.Bai5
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

namespace BTTH7.Bai5
{
    class NhanVien
    {
        protected string hoTen, phong;
        protected double luongCB;
        public virtual void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên: "); phong = Doc.Chuoi("Phòng: "); luongCB = Doc.Thuc("Lương cơ bản: ", 0);
        }
        public virtual double ThuNhap() => luongCB * 500;
        public override string ToString() => $"{hoTen}\t{phong}\t{ThuNhap():N0}";
    }
    class QuanLyVien : NhanVien
    {
        private string chucDanh;
        private double phuCap;
        public override void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên: "); chucDanh = Doc.Chuoi("Chức danh: ");
            luongCB = Doc.Thuc("Lương cơ bản: ", 0); phuCap = Doc.Thuc("Phụ cấp trách nhiệm: ", 0);
        }
        public override double ThuNhap() => base.ThuNhap() + phuCap;
        public override string ToString() => $"{hoTen}\t{chucDanh}\t{ThuNhap():N0}";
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
            var ds = new List<NhanVien>();
            int n = Doc.Nguyen("Số người: ", 1, 500);
            for (int i = 0; i < n; i++)
            {
                NhanVien v = Doc.Nguyen("1. Nhân viên  2. Quản lý: ", 1, 2) == 1 ? new NhanVien() : new QuanLyVien();
                v.Nhap(); ds.Add(v);
            }
            foreach (var v in ds) Console.WriteLine(v);
            Console.WriteLine($"Thu nhập bình quân: {ds.Average(v => v.ThuNhap()):N0}");
        }
    }
}
