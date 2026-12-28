// Bài 3.2 - Bài 2: Lớp tiện ích Units
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH3.Bai2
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

namespace BTTH3.Bai2
{
    static class Units
    {
        public static double CanBacBa(double x) => Math.Cbrt(x);
        public static double ChinhHop(int n, int k)
        {
            double r = 1;
            for (int i = n - k + 1; i <= n; i++) r *= i;
            return r;
        }
        public static double ToHop(int n, int k)
        {
            double r = 1;
            for (int i = 1; i <= k; i++) r = r * (n - k + i) / i;
            return r;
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
            double x = Doc.Thuc("x = ");
            Console.WriteLine($"Căn bậc ba = {Units.CanBacBa(x):0.######}");
            int n = Doc.Nguyen("n = ", 0, 170), k = Doc.Nguyen("k = ", 0, n);
            Console.WriteLine($"C(n,k) = {Units.ToHop(n, k):0}\nA(n,k) = {Units.ChinhHop(n, k):0}");
        }
    }
}
