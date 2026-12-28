// Bài 3.3 - Bài 3: Lớp Time
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH3.Bai3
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

namespace BTTH3.Bai3
{
    class Time
    {
        public int Gio { get; set; }
        public int Phut { get; set; }
        public int Giay { get; set; }
        public Time() : this(0, 0, 0) { }
        public Time(int h, int m, int s) { reset(h, m, s); }
        public void normalize()
        {
            long t = Gio * 3600L + Phut * 60L + Giay;
            t = ((t % 86400) + 86400) % 86400;
            Gio = (int)(t / 3600); Phut = (int)(t % 3600 / 60); Giay = (int)(t % 60);
        }
        public void advance(int h, int m, int s) { Gio += h; Phut += m; Giay += s; normalize(); }
        public void reset(int h, int m, int s) { Gio = h; Phut = m; Giay = s; normalize(); }
        public void print() => Console.Write($"{Gio:00}:{Phut:00}:{Giay:00}");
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
            var t = new Time(Doc.Nguyen("Giờ: "), Doc.Nguyen("Phút: "), Doc.Nguyen("Giây: "));
            t.print(); Console.WriteLine();
            t.advance(Doc.Nguyen("Tăng giờ: "), Doc.Nguyen("Tăng phút: "), Doc.Nguyen("Tăng giây: "));
            t.print(); Console.WriteLine();
            Console.WriteLine("Đồng hồ hệ thống (bấm phím bất kỳ để dừng):");
            while (true)
            {
                var n = DateTime.Now;
                t.reset(n.Hour, n.Minute, n.Second);
                Console.Write("\r"); t.print();
                if (Console.IsInputRedirected) break;
                if (Console.KeyAvailable) { Console.ReadKey(true); break; }
                System.Threading.Thread.Sleep(200);
            }
            Console.WriteLine();
        }
    }
}
