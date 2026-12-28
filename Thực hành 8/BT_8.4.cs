// Bài 8.4 - Bài 4: Công ty bảo hiểm
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH8.Bai4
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

namespace BTTH8.Bai4
{
    abstract class BaoHiem
    {
        protected string nguoiMua;
        protected int soThang;
        public double SoTien;
        public abstract double HoaHong { get; }
        public virtual void Nhap(int minThang, int maxThang)
        {
            nguoiMua = Doc.Chuoi("  Tên người mua: ");
            soThang = Doc.Nguyen("  Thời hạn (tháng): ", minThang, maxThang);
            SoTien = Doc.Thuc("  Số tiền phải đóng (USD): ", 0);
        }
        public override string ToString() => $"  {GetType().Name}: {nguoiMua}, {soThang} tháng, {SoTien} USD, hoa hồng {HoaHong:0.##}";
    }
    class NganHan : BaoHiem { public override double HoaHong => SoTien * 0.05; }
    class DaiHan : BaoHiem
    {
        private double hangThang;
        public override double HoaHong => hangThang * 0.5;
        public override void Nhap(int a, int b) { base.Nhap(a, b); hangThang = Doc.Thuc("  Đóng hàng tháng: ", 0); }
    }
    class NhanVien
    {
        private string ten;
        private double heSo;
        private readonly List<BaoHiem> ds = new List<BaoHiem>();
        public double HoaHong => ds.Sum(b => b.HoaHong);
        private double TongBan => ds.Sum(b => b.SoTien);
        public bool DuocThuong => ds.Any(b => b.SoTien > 10000);
        public bool BiPhat => TongBan < 10000;
        // Công thức theo đề, cộng thưởng và trừ phạt (đề không cộng riêng hoa hồng)
        public double Luong => 40 * heSo + 0.01 * (TongBan - HoaHong) + (DuocThuong ? 100 : 0) - (BiPhat ? 30 : 0);
        public void Nhap()
        {
            ten = Doc.Chuoi("Tên nhân viên: "); heSo = Doc.Thuc("Hệ số lương: ", 0);
            int n = Doc.Nguyen("Số bảo hiểm đã bán: ", 0, 500);
            for (int i = 0; i < n; i++)
            {
                bool ngan = Doc.Nguyen("  1. Ngắn hạn  2. Dài hạn: ", 1, 2) == 1;
                BaoHiem b = ngan ? new NganHan() : (BaoHiem)new DaiHan();
                b.Nhap(ngan ? 1 : 13, ngan ? 12 : 1200); ds.Add(b);
            }
        }
        public void Xuat()
        {
            Console.WriteLine($"{ten}: hệ số {heSo}, hoa hồng {HoaHong:0.##}, lương {Luong:0.##} USD");
            foreach (var b in ds) Console.WriteLine(b);
        }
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
            var ds = new NhanVien[Doc.Nguyen("Số nhân viên: ", 1, 200)];
            for (int i = 0; i < ds.Length; i++) { ds[i] = new NhanVien(); ds[i].Nhap(); }
            foreach (var v in ds) v.Xuat();
            Console.WriteLine("-- Hoa hồng > 50 USD --"); foreach (var v in ds.Where(v => v.HoaHong > 50)) v.Xuat();
            Console.WriteLine("-- Bị phạt --"); foreach (var v in ds.Where(v => v.BiPhat)) v.Xuat();
            Console.WriteLine("-- Được thưởng --"); foreach (var v in ds.Where(v => v.DuocThuong)) v.Xuat();
        }
    }
}
