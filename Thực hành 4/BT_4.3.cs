// Bài 4.3 - Bài 3: Xét luận văn, thi tốt nghiệp
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH4.Bai3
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

namespace BTTH4.Bai3
{
    class Person
    {
        public string HoTen;
        public int NamSinh;
        public double[] Diem = new double[9];
        public double TB => Diem.Average();
        public bool ThiLai => Diem.Any(d => d < 5);
        public bool LuanVan => !ThiLai && TB > 7;
        public bool ThiTotNghiep => !ThiLai && TB <= 7;
        public void Nhap()
        {
            HoTen = Doc.Chuoi("Họ tên: ");
            NamSinh = Doc.Nguyen("Năm sinh: ", 1900, DateTime.Now.Year);
            for (int i = 0; i < 9; i++) Diem[i] = Doc.Thuc($"Điểm môn {i + 1}: ", 0, 10);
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
            var ds = new Person[Doc.Nguyen("Số học viên: ", 1, 200)];
            for (int i = 0; i < ds.Length; i++) { ds[i] = new Person(); ds[i].Nhap(); }
            Console.WriteLine($"Làm luận văn: {ds.Count(p => p.LuanVan)}");
            Console.WriteLine($"Thi tốt nghiệp: {ds.Count(p => p.ThiTotNghiep)}");
            Console.WriteLine($"Thi lại: {ds.Count(p => p.ThiLai)}");
            foreach (var p in ds.Where(p => p.ThiLai))
                Console.WriteLine($"  {p.HoTen}: " + string.Join(", ",
                    Enumerable.Range(0, 9).Where(i => p.Diem[i] < 5).Select(i => $"môn {i + 1}")));
        }
    }
}
