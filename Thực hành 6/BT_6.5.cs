// Bài 6.5 - Bài 5: Tiền phòng khách sạn
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH6.Bai5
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

namespace BTTH6.Bai5
{
    class Phong
    {
        protected readonly int soNgay;
        protected readonly double donGia;
        protected readonly bool duocGiam;
        public Phong(double donGia, int soNgay, bool duocGiam) { this.donGia = donGia; this.soNgay = soNgay; this.duocGiam = duocGiam; }
        public virtual double TienPhong() => donGia * soNgay * (duocGiam && soNgay >= 5 ? 0.9 : 1);
    }
    class PhongA : Phong
    {
        private readonly double dichVu;
        public PhongA(int soNgay, double dichVu) : base(80, soNgay, true) { this.dichVu = dichVu; }
        public override double TienPhong() => base.TienPhong() + dichVu;   // giảm giá chỉ tính trên tiền phòng
    }
    class PhongB : Phong { public PhongB(int n) : base(60, n, true) { } }
    class PhongC : Phong { public PhongC(int n) : base(40, n, false) { } }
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
            string loai;
            do loai = Doc.Chuoi("Loại phòng (A/B/C): ").ToUpper(); while (loai != "A" && loai != "B" && loai != "C");
            int n = Doc.Nguyen("Số ngày thuê: ", 1, 365);
            Phong p = loai == "A" ? new PhongA(n, Doc.Thuc("Tiền dịch vụ (USD): ", 0))
                    : loai == "B" ? new PhongB(n) : (Phong)new PhongC(n);
            Console.WriteLine($"Phải trả: {p.TienPhong():0.##} USD");
        }
    }
}
