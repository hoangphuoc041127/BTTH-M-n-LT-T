// Bài 5.1 - Bài 1: Tiền điện
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH5.Bai1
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

namespace BTTH5.Bai1
{
    class TienDien
    {
        protected string hoTen, diaChi;
        protected int soCu, soMoi;
        public TienDien() : this("", "", 0, 0) { }
        public TienDien(string ht, string dc, int cu, int moi) { hoTen = ht; diaChi = dc; soCu = cu; soMoi = moi; }
        public int SoDaDung => soMoi - soCu;
        public virtual void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên chủ hộ: ");
            diaChi = Doc.Chuoi("Địa chỉ: ");
            soCu = Doc.Nguyen("Số công tơ tháng trước: ", 0);
            soMoi = Doc.Nguyen("Số công tơ tháng này: ", soCu);
        }
        public virtual double TinhTien() => SoDaDung * 500;
        public virtual void Hien() => Console.WriteLine($"{hoTen}\t{diaChi}\t{SoDaDung} số\t{TinhTien():N0} đ");
    }
    class TienDienMoi : TienDien
    {
        private int dinhMuc;
        public override void Nhap() { base.Nhap(); dinhMuc = Doc.Nguyen("Định mức: ", 0); }
        public override double TinhTien() =>
            SoDaDung <= dinhMuc ? SoDaDung * 500 : dinhMuc * 500 + (SoDaDung - dinhMuc) * 600;
        public override void Hien() { Console.Write($"Định mức {dinhMuc}\t"); base.Hien(); }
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
            Console.WriteLine("-- Cách tính cũ --");
            TienDien a = new TienDien(); a.Nhap(); a.Hien();
            Console.WriteLine("-- Cách tính mới --");
            TienDien b = new TienDienMoi(); b.Nhap(); b.Hien();
        }
    }
}
