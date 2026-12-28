// Bài 6.2 - Bài 2: Person và SinhVien
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH6.Bai2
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

namespace BTTH6.Bai2
{
    public class Person
    {
        protected string hoTen, ngaySinh, queQuan;
        public Person() : this("", "", "") { }
        public Person(string ht, string ns, string qq) { hoTen = ht; ngaySinh = ns; queQuan = qq; }
        public virtual void Nhap()
        {
            hoTen = Doc.Chuoi("Họ tên: "); ngaySinh = Doc.Chuoi("Ngày sinh: "); queQuan = Doc.Chuoi("Quê quán: ");
        }
        public virtual void HienThi() => Console.Write($"{hoTen}\t{ngaySinh}\t{queQuan}");
    }
    public class SinhVien : Person
    {
        private string maSV, lop;
        public SinhVien() : base() { maSV = ""; lop = ""; }
        public SinhVien(string ht, string ns, string qq, string maSV, string lop) : base(ht, ns, qq)
        { this.maSV = maSV; this.lop = lop; }
        public override void Nhap() { base.Nhap(); maSV = Doc.Chuoi("Mã SV: "); lop = Doc.Chuoi("Lớp: "); }
        public override void HienThi() { base.HienThi(); Console.WriteLine($"\t{maSV}\t{lop}"); }
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        public static void Run() { Person p = new SinhVien(); p.Nhap(); p.HienThi(); }
    }
}
