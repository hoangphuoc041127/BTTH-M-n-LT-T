// Bài 8.3 - Bài 3: Cán bộ đại học
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH8.Bai3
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

namespace BTTH8.Bai3
{
    abstract class CanBo
    {
        public string HoTen;
        public double HeSo, PhuCap;
        public abstract double Luong { get; }
        public virtual void Nhap() { HoTen = Doc.Chuoi("Họ tên: "); HeSo = Doc.Thuc("Hệ số lương: ", 0); }
        public override string ToString() => $"{HoTen}\thệ số {HeSo:0.##}\tphụ cấp {PhuCap}\tlương {Luong:N0}";
    }
    class GiangVien : CanBo
    {
        public string Khoa, TrinhDo;
        private int soTiet;
        public override double Luong => HeSo * 600 + PhuCap + soTiet * 30;
        public override void Nhap()
        {
            base.Nhap();
            Khoa = Doc.Chuoi("Khoa: ");
            int t = Doc.Nguyen("Trình độ (1: cử nhân, 2: thạc sĩ, 3: tiến sĩ): ", 1, 3);
            TrinhDo = new[] { "Cử nhân", "Thạc sĩ", "Tiến sĩ" }[t - 1];
            PhuCap = new[] { 300, 500, 1000 }[t - 1];
            soTiet = Doc.Nguyen("Số tiết dạy: ", 0);
        }
        public override string ToString() => $"GV\t{Khoa}\t{TrinhDo}\t{base.ToString()}";
    }
    class HanhChinh : CanBo
    {
        private string phong, chucVu;
        private int soNgay;
        public override double Luong => HeSo * 600 + PhuCap + soNgay * 50;
        public override void Nhap()
        {
            base.Nhap();
            phong = Doc.Chuoi("Phòng ban: ");
            int t = Doc.Nguyen("Chức vụ (1: trưởng phòng, 2: phó phòng, 3: nhân viên): ", 1, 3);
            chucVu = new[] { "Trưởng phòng", "Phó phòng", "Nhân viên" }[t - 1];
            PhuCap = new[] { 2000, 1000, 500 }[t - 1];
            soNgay = Doc.Nguyen("Số ngày công: ", 0, 31);
        }
        public override string ToString() => $"HC\t{phong}\t{chucVu}\t{base.ToString()}";
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        static void Them(List<CanBo> ds)
        {
            CanBo c = Doc.Nguyen("1. Giảng viên  2. Hành chính: ", 1, 2) == 1 ? new GiangVien() : (CanBo)new HanhChinh();
            c.Nhap(); ds.Add(c);
        }
        public static void Run()
        {
            var ds = new List<CanBo>();
            while (true)
            {
                int c = Doc.Nguyen("1.Nhập/xuất 2.GV theo khoa 3.Tổng lương 4.Sắp xếp 5.Tăng hệ số 0,1 6.Thêm 0.Thoát: ", 0, 6);
                if (c == 0) return;
                if (c == 1) { int n = Doc.Nguyen("Số cán bộ: ", 1, 500); for (int i = 0; i < n; i++) Them(ds); }
                if (c == 2)
                {
                    string k = Doc.Chuoi("Khoa: ");
                    foreach (var g in ds.OfType<GiangVien>().Where(g => g.Khoa.Equals(k, StringComparison.OrdinalIgnoreCase))) Console.WriteLine(g);
                    continue;
                }
                if (c == 3) { Console.WriteLine($"Tổng lương: {ds.Sum(x => x.Luong):N0}"); continue; }
                if (c == 4) ds = ds.OrderBy(x => x.Luong).ThenBy(x => x.HoTen).ToList();
                if (c == 5) ds.ForEach(x => x.HeSo += 0.1);
                if (c == 6) Them(ds);
                ds.ForEach(Console.WriteLine);
            }
        }
    }
}
