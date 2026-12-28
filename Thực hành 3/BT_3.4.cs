// Bài 3.4 - Bài 4: Học sinh thi lại (có môn dưới 5)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH3.Bai4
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

namespace BTTH3.Bai4
{
    class HocSinh
    {
        public string HoTen { get; }
        public double Toan { get; }      // thuộc tính chỉ đọc
        public double Ly { get; }
        public double Hoa { get; }
        public HocSinh(string ten, double toan, double ly, double hoa) { HoTen = ten; Toan = toan; Ly = ly; Hoa = hoa; }
    }
    class QuanLy
    {
        private readonly List<HocSinh> ds = new List<HocSinh>();
        public void Nhap()
        {
            int n = Doc.Nguyen("Số học sinh: ", 1, 1000);
            for (int i = 0; i < n; i++)
                ds.Add(new HocSinh(Doc.Chuoi("Họ tên: "), Doc.Thuc("Toán: ", 0, 10),
                                   Doc.Thuc("Lý: ", 0, 10), Doc.Thuc("Hóa: ", 0, 10)));
        }
        public void HienThiLai()
        {
            var tl = ds.Where(h => h.Toan < 5 || h.Ly < 5 || h.Hoa < 5).ToList();
            if (tl.Count == 0) Console.WriteLine("Không có học sinh nào phải thi lại");
            else foreach (var h in tl) Console.WriteLine($"{h.HoTen}\t{h.Toan}\t{h.Ly}\t{h.Hoa}");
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

        public static void Run() { var q = new QuanLy(); q.Nhap(); q.HienThiLai(); }
    }
}
