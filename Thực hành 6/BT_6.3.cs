// Bài 6.3 - Bài 3: Lương cán bộ trường
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH6.Bai3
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

namespace BTTH6.Bai3
{
    abstract class CanBo
    {
        protected string hoTen, queQuan;
        protected double heSo, luongCB;
        public virtual void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên: "); queQuan = Doc.Chuoi("Quê quán: ");
            heSo = Doc.Thuc("Hệ số lương: ", 0); luongCB = Doc.Thuc("Lương cơ bản: ", 0);
        }
        public abstract double Luong();
        public void Xuat() => Console.WriteLine($"{hoTen}\t{queQuan}\t{heSo}\t{luongCB:N0}\t{Luong():N0}");
    }
    class GiaoVien : CanBo { public override double Luong() => heSo * luongCB * 1.4; }
    class HanhChinh : CanBo { public override double Luong() => heSo * luongCB + 300000; }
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
            var ds = new List<CanBo>();
            int n = Doc.Nguyen("Số cán bộ: ", 1, 500);
            for (int i = 0; i < n; i++)
            {
                CanBo c = Doc.Nguyen("1. Giáo viên  2. Hành chính: ", 1, 2) == 1 ? new GiaoVien() : (CanBo)new HanhChinh();
                c.Nhap(); ds.Add(c);
            }
            foreach (var c in ds) c.Xuat();
        }
    }
}
