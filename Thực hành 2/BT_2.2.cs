// Bài 2.2 - Bài 2: Lớp phân số PS
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH2.Bai2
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

namespace BTTH2.Bai2
{
    class PS
    {
        private int tu, mau;
        public PS() : this(0, 1) { }
        public PS(int tu, int mau)
        {
            if (mau == 0) throw new ArgumentException("Mẫu số phải khác 0");
            this.tu = tu; this.mau = mau;
            ChuanHoa();
        }
        public PS(PS p) : this(p.tu, p.mau) { }
        private static int Ucln(int a, int b)          // phương thức công cụ
        {
            a = Math.Abs(a); b = Math.Abs(b);
            while (b != 0) (a, b) = (b, a % b);
            return a;
        }
        private int SoSanh(PS p) => ((long)tu * p.mau).CompareTo((long)p.tu * mau);
        public void ChuanHoa()
        {
            int u = Ucln(tu, mau);
            tu /= u; mau /= u;
            if (mau < 0) { tu = -tu; mau = -mau; }
        }
        public PS Cong(PS p) => new PS(tu * p.mau + p.tu * mau, mau * p.mau);
        public PS Tru(PS p) => new PS(tu * p.mau - p.tu * mau, mau * p.mau);
        public PS Nhan(PS p) => new PS(tu * p.tu, mau * p.mau);
        public PS Chia(PS p) => new PS(tu * p.mau, mau * p.tu);
        public bool BangNhau(PS p) => SoSanh(p) == 0;
        public bool BangKhong => tu == 0;
        public override string ToString() => mau == 1 ? tu.ToString() : $"{tu}/{mau}";
        public void In() => Console.WriteLine(this);
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        static PS Nhap(string ten)
        {
            int tu = Doc.Nguyen($"Tử số {ten}: "), mau;
            do mau = Doc.Nguyen($"Mẫu số {ten} (khác 0): "); while (mau == 0);
            return new PS(tu, mau);
        }
        public static void Run()
        {
            PS a = Nhap("A"), b = Nhap("B");
            Console.WriteLine($"A+B = {a.Cong(b)}\nA-B = {a.Tru(b)}\nA*B = {a.Nhan(b)}");
            Console.WriteLine(b.BangKhong ? "Không chia được cho 0" : $"A:B = {a.Chia(b)}");
            Console.WriteLine("A bằng B: " + (a.BangNhau(b) ? "Có" : "Không"));
        }
    }
}
