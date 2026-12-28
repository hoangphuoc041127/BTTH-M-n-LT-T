// Bài 6.1 - Bài 1: Quản lý nhân sự và tính lương
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH6.Bai1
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

namespace BTTH6.Bai1
{
    class NhanVien
    {
        protected string hoTen, ngaySinh, diaChi;
        public virtual void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên: "); ngaySinh = Doc.Chuoi("Ngày sinh: "); diaChi = Doc.Chuoi("Địa chỉ: ");
        }
        public virtual double TinhLuong() => 0;
        public virtual void Xuat() => Console.WriteLine($"{hoTen}\t{ngaySinh}\t{diaChi}\t{TinhLuong():N0} đ");
    }
    class NVSX : NhanVien
    {
        private int soSanPham;
        public override void Nhap() { base.Nhap(); soSanPham = Doc.Nguyen("Số sản phẩm: ", 0); }
        public override double TinhLuong() => soSanPham * 20000.0;
        public override void Xuat() { Console.Write("Sản xuất\t"); base.Xuat(); }
    }
    class NVCN : NhanVien
    {
        private int soNgayCong;
        public override void Nhap() { base.Nhap(); soNgayCong = Doc.Nguyen("Số ngày công: ", 0, 31); }
        public override double TinhLuong() => soNgayCong * 50000.0;
        public override void Xuat() { Console.Write("Công nhật\t"); base.Xuat(); }
    }
    class NVQL : NhanVien
    {
        private double heSoLuong, luongCoBan;
        public override void Nhap()
        {
            base.Nhap();
            heSoLuong = Doc.Thuc("Hệ số lương: ", 0); luongCoBan = Doc.Thuc("Lương cơ bản: ", 0);
        }
        public override double TinhLuong() => heSoLuong * luongCoBan;
        public override void Xuat() { Console.Write("Quản lý\t\t"); base.Xuat(); }
    }
    class DSNV
    {
        private readonly List<NhanVien> ds = new List<NhanVien>();
        public void NhapDS()
        {
            int n = Doc.Nguyen("Số nhân viên: ", 1, 500);
            for (int i = 0; i < n; i++)
            {
                int loai = Doc.Nguyen("Loại (1: sản xuất, 2: công nhật, 3: quản lý): ", 1, 3);
                NhanVien nv = loai == 1 ? new NVSX() : loai == 2 ? new NVCN() : (NhanVien)new NVQL();
                nv.Nhap(); ds.Add(nv);
            }
        }
        public void XuatDS() { foreach (var nv in ds) nv.Xuat(); }
        public void XuatLuong() => Console.WriteLine($"Tổng lương: {ds.Sum(v => v.TinhLuong()):N0} đ");
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        public static void Run() { var d = new DSNV(); d.NhapDS(); d.XuatDS(); d.XuatLuong(); }
    }
}
