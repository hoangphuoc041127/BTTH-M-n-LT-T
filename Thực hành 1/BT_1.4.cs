// Bài 1.4 - Bài 4: Số phức
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH1.Bai4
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

namespace BTTH1.Bai4
{
    class ComplexNumber
    {
        private double thuc, ao;
        public ComplexNumber(double thuc, double ao) { this.thuc = thuc; this.ao = ao; }
        public ComplexNumber tong(ComplexNumber t2) => new ComplexNumber(thuc + t2.thuc, ao + t2.ao);
        public ComplexNumber hieu(ComplexNumber t2) => new ComplexNumber(thuc - t2.thuc, ao - t2.ao);
        public ComplexNumber tich(ComplexNumber t2) =>
            new ComplexNumber(thuc * t2.thuc - ao * t2.ao, ao * t2.thuc + thuc * t2.ao);
        public override string ToString() => ao >= 0 ? $"{thuc} + {ao}i" : $"{thuc} - {-ao}i";
        public void hienThi() => Console.WriteLine(this);
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        static ComplexNumber Nhap(string ten) =>
            new ComplexNumber(Doc.Thuc($"Phần thực {ten}: "), Doc.Thuc($"Phần ảo {ten}: "));
        public static void Run()
        {
            var a = Nhap("z1"); var b = Nhap("z2");
            Console.WriteLine($"Tổng: {a.tong(b)}\nHiệu: {a.hieu(b)}\nTích: {a.tich(b)}");
        }
    }
}
