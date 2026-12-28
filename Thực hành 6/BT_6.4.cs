// Bài 6.4 - Bài 4: Hóa đơn dịch vụ khách sạn
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH6.Bai4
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

namespace BTTH6.Bai4
{
    abstract class DichVu
    {
        public abstract string Ten { get; }
        public abstract double TinhTien();
    }
    class GiatTay : DichVu
    {
        private readonly double soKg, donGia;
        public GiatTay(double kg, double gia) { soKg = kg; donGia = gia; }
        public override string Ten => "Giặt tẩy";
        public override double TinhTien() => soKg * donGia * (soKg > 10 ? 0.95 : 1);
    }
    class ThueXe : DichVu
    {
        private readonly double soGio, donGia;
        public ThueXe(double gio, double gia) { soGio = gio; donGia = gia; }
        public override string Ten => "Thuê xe";
        public override double TinhTien() => soGio * donGia * (soGio > 7 ? 0.9 : 1);
    }
    class HoaDon
    {
        private string maKH, tenKH;
        private readonly List<DichVu> dv = new List<DichVu>();
        public double TriGia => dv.Sum(d => d.TinhTien());
        public void Nhap()
        {
            maKH = Doc.Chuoi("Mã khách hàng: "); tenKH = Doc.Chuoi("Họ tên: ");
            while (true)
            {
                int c = Doc.Nguyen("Thêm dịch vụ (1: giặt tẩy, 2: thuê xe, 0: xong): ", 0, 2);
                if (c == 0) break;
                if (c == 1) dv.Add(new GiatTay(Doc.Thuc("Số kg: ", 0), Doc.Thuc("Đơn giá/kg: ", 0)));
                else dv.Add(new ThueXe(Doc.Thuc("Số giờ: ", 0), Doc.Thuc("Đơn giá/giờ: ", 0)));
            }
        }
        public void Xuat()
        {
            Console.WriteLine($"Khách: {maKH} - {tenKH}");
            foreach (var d in dv) Console.WriteLine($"  {d.Ten}: {d.TinhTien():N0}");
            Console.WriteLine($"Trị giá hóa đơn: {TriGia:N0}");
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

        public static void Run() { var h = new HoaDon(); h.Nhap(); h.Xuat(); }
    }
}
