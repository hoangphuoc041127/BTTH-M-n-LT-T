// Bài 7.4 - Bài 4: Thiết bị gia dụng
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH7.Bai4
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

namespace BTTH7.Bai4
{
    abstract class ThietBi
    {
        public string NhaSX, Model;
        public double Gia;
        public virtual void Nhap()
        {
            NhaSX = Doc.Chuoi("Nhà sản xuất: "); Model = Doc.Chuoi("Model: "); Gia = Doc.Thuc("Giá: ", 0);
        }
        public override string ToString() => $"{GetType().Name}\t{NhaSX}\t{Model}\t{Gia:N0}";
    }
    class MayLanh : ThietBi
    {
        private double maLuc;
        public override void Nhap() { base.Nhap(); maLuc = Doc.Thuc("Mã lực: ", 0); }
        public override string ToString() => $"{base.ToString()}\t{maLuc} HP";
    }
    class MayGiat : ThietBi
    {
        private double kg;
        public override void Nhap() { base.Nhap(); kg = Doc.Thuc("Khối lượng giặt tối đa (kg): ", 0); }
        public override string ToString() => $"{base.ToString()}\t{kg} kg";
    }
    class Tivi : ThietBi
    {
        private double inch;
        public override void Nhap() { base.Nhap(); inch = Doc.Thuc("Kích cỡ màn hình (inch): ", 0); }
        public override string ToString() => $"{base.ToString()}\t{inch} inch";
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
            var ds = new List<ThietBi>();
            while (true)
            {
                int c = Doc.Nguyen("1.Nhập 2.Xuất tất cả 3.Theo loại 4.Theo nhà SX 0.Thoát: ", 0, 4);
                if (c == 0) return;
                IEnumerable<ThietBi> kq = ds;
                if (c == 1)
                {
                    int l = Doc.Nguyen("1.Máy lạnh 2.Máy giặt 3.Tivi: ", 1, 3);
                    ThietBi t = l == 1 ? new MayLanh() : l == 2 ? new MayGiat() : (ThietBi)new Tivi();
                    t.Nhap(); ds.Add(t); continue;
                }
                if (c == 3)
                {
                    int l = Doc.Nguyen("1.Máy lạnh 2.Máy giặt 3.Tivi: ", 1, 3);
                    kq = ds.Where(t => l == 1 ? t is MayLanh : l == 2 ? t is MayGiat : t is Tivi);
                }
                if (c == 4)
                {
                    string nsx = Doc.Chuoi("Nhà sản xuất: ");
                    kq = ds.Where(t => t.NhaSX.Equals(nsx, StringComparison.OrdinalIgnoreCase));
                }
                foreach (var t in kq) Console.WriteLine(t);
            }
        }
    }
}
