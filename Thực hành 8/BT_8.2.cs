// Bài 8.2 - Bài 2: Bưu phẩm
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH8.Bai2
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

namespace BTTH8.Bai2
{
    abstract class BuuPham
    {
        public string DiaChi, NguoiNhan;
        public abstract double Phi { get; }
        public virtual void Nhap() { DiaChi = Doc.Chuoi("Địa chỉ nhận: "); NguoiNhan = Doc.Chuoi("Người nhận: "); }
        public override string ToString() => $"{NguoiNhan}\t{DiaChi}\tphí {Phi:N0}";
    }
    class Thu : BuuPham
    {
        public bool Nhanh;
        public override double Phi => Nhanh ? 3000 : 500;
        public override void Nhap() { base.Nhap(); Nhanh = Doc.Nguyen("Gửi nhanh? (1: có, 0: không): ", 0, 1) == 1; }
        public override string ToString() => $"Thư {(Nhanh ? "nhanh" : "thường")}\t{base.ToString()}";
    }
    class HangHoa : BuuPham
    {
        public double TrongLuong;
        public override double Phi => 10000 * TrongLuong;
        public override void Nhap() { base.Nhap(); TrongLuong = Doc.Thuc("Trọng lượng: ", 0); }
        public override string ToString() => $"Hàng {TrongLuong} kg\t{base.ToString()}";
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        static void Them(List<BuuPham> ds, BuuPham b) { b.Nhap(); ds.Add(b); }
        static void In(IEnumerable<BuuPham> ds) { foreach (var b in ds) Console.WriteLine(b); }
        static void NhapTuDong(List<BuuPham> ds)
        {
            ds.Add(new HangHoa { NguoiNhan = "Lan", DiaChi = "Hà Nội", TrongLuong = 2 });
            ds.Add(new HangHoa { NguoiNhan = "An", DiaChi = "Hưng Yên", TrongLuong = 0.5 });
            ds.Add(new Thu { NguoiNhan = "Bình", DiaChi = "Huế", Nhanh = true });
            ds.Add(new Thu { NguoiNhan = "An", DiaChi = "Đà Nẵng", Nhanh = false });
        }
        public static void Run()
        {
            var ds = new List<BuuPham>();
            while (true)
            {
                int c = Doc.Nguyen("1.Nhập/xuất 2.Nhập tự động 3.Đếm hàng 4.Thư theo người nhận 5.Sắp xếp 6.Xóa thư thường 7.Tổng phí 0.Thoát: ", 0, 7);
                switch (c)
                {
                    case 0: return;
                    case 1: Them(ds, Doc.Nguyen("1. Thư  2. Hàng: ", 1, 2) == 1 ? new Thu() : (BuuPham)new HangHoa()); In(ds); break;
                    case 2: NhapTuDong(ds); In(ds); break;
                    case 3: Console.WriteLine($"Số hàng hóa: {ds.OfType<HangHoa>().Count()}"); break;
                    case 4:
                        string x = Doc.Chuoi("Tên người nhận: ");
                        In(ds.OfType<Thu>().Where(t => t.NguoiNhan.Equals(x, StringComparison.OrdinalIgnoreCase))); break;
                    case 5: ds = ds.OrderBy(b => b.NguoiNhan).ThenBy(b => b.Phi).ToList(); In(ds); break;
                    case 6: ds.RemoveAll(b => b is Thu t && !t.Nhanh); In(ds); break;
                    case 7: Console.WriteLine($"Tổng phí: {ds.Sum(b => b.Phi):N0}"); break;
                }
            }
        }
    }
}
