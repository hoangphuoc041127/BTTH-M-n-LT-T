// Bài 2.5 - Bài 5: Lớp Date
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH2.Bai5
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

namespace BTTH2.Bai5
{
    class Date
    {
        private int month, day, year;
        // Tham số mặc định phải là hằng, nên dùng 0 để chỉ "lấy theo ngày hệ thống"
        public Date(int month = 0, int day = 0, int year = 0)
        {
            var t = DateTime.Today;
            this.month = month == 0 ? t.Month : month;
            this.day = day == 0 ? t.Day : day;
            this.year = year == 0 ? t.Year : year;
        }
        public void Nhap()
        {
            year = Doc.Nguyen("Năm: ", 1, 9999);
            month = Doc.Nguyen("Tháng: ", 1, 12);
            day = Doc.Nguyen("Ngày: ", 1, DateTime.DaysInMonth(year, month));
        }
        public void Print() => Console.WriteLine($"{month:00}-{day:00}-{year % 100:00}");
        public void nextDay()
        {
            if (++day > DateTime.DaysInMonth(year, month))
            {
                day = 1;
                if (++month > 12) { month = 1; year++; }
            }
        }
        public int SoSanh(Date d) => (year, month, day).CompareTo((d.year, d.month, d.day));
        public int KhoangCach(Date den)
        {
            Date a = new Date(month, day, year), b = den;
            if (SoSanh(den) > 0) { a = new Date(den.month, den.day, den.year); b = this; }
            int dem = 0;
            while (a.SoSanh(b) < 0) { a.nextDay(); dem++; }
            return dem;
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
            var batDau = new Date(); var homNay = new Date();
            Console.WriteLine("Nhập ngày bắt đầu:"); batDau.Nhap();
            batDau.Print(); homNay.Print();
            Console.WriteLine($"Khoảng cách: {batDau.KhoangCach(homNay)} ngày");
        }
    }
}
