// Bài 8.1 - Bài 1: Đội xe
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH8.Bai1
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

namespace BTTH8.Bai1
{
    abstract class Xe
    {
        public string MaSo;
        public bool DangBan;     // true: đang vận chuyển
        public virtual void Nhap()
        {
            MaSo = Doc.Chuoi("Mã số: ");
            DangBan = Doc.Nguyen("Trạng thái (1: bận, 0: rảnh): ", 0, 1) == 1;
        }
        public override string ToString() => $"{MaSo}\t{(DangBan ? "Bận" : "Rảnh")}";
    }
    class XeTai : Xe
    {
        public double TrongTai;
        public override void Nhap() { base.Nhap(); TrongTai = Doc.Thuc("Trọng tải (tấn): ", 0); }
        public override string ToString() => $"{base.ToString()}\t{TrongTai} tấn";
    }
    class XeKhach : Xe
    {
        public int SoCho;
        public override void Nhap() { base.Nhap(); SoCho = Doc.Nguyen("Số chỗ: ", 1, 100); }
        public override string ToString() => $"{base.ToString()}\t{SoCho} chỗ";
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
            var ds = new List<Xe>();
            int n = Doc.Nguyen("Số xe: ", 1, 500);
            for (int i = 0; i < n; i++)
            {
                Xe x = Doc.Nguyen("1. Xe tải  2. Xe khách: ", 1, 2) == 1 ? new XeTai() : (Xe)new XeKhach();
                x.Nhap(); ds.Add(x);
            }
            Console.WriteLine("-- Xe tải --"); foreach (var x in ds.OfType<XeTai>()) Console.WriteLine(x);
            Console.WriteLine("-- Xe khách --"); foreach (var x in ds.OfType<XeKhach>()) Console.WriteLine(x);
            Console.WriteLine($"Đáp ứng hành khách: {ds.OfType<XeKhach>().Where(x => !x.DangBan).Sum(x => x.SoCho)} chỗ");
            Console.WriteLine($"Đáp ứng hàng hóa: {ds.OfType<XeTai>().Where(x => !x.DangBan).Sum(x => x.TrongTai)} tấn");
        }
    }
}
