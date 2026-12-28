// Bài 4.6 - Bài 6: Lớp NGUOI
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH4.Bai6
{
    class NGUOI
    {
        private string hoTen;
        private int namSinh;
        private double chieuCao, trongLuong;
        public NGUOI() : this("Chưa rõ", 2000, 1.6, 55) { }
        public NGUOI(NGUOI p) : this(p.hoTen, p.namSinh, p.chieuCao, p.trongLuong) { }
        public NGUOI(string ten, int nam, double cao, double nang)
        { hoTen = ten; namSinh = nam; ChieuCao = cao; TrongLuong = nang; }
        public string HoTen => hoTen;
        public double ChieuCao
        {
            get => chieuCao;
            set => chieuCao = value >= 1.2 && value <= 1.8 ? value : throw new ArgumentException("Chiều cao phải từ 1,2 đến 1,8 m");
        }
        public double TrongLuong
        {
            get => trongLuong;
            set => trongLuong = value >= 35 && value <= 150 ? value : throw new ArgumentException("Trọng lượng phải từ 35 đến 150 kg");
        }
        public double K => trongLuong / (chieuCao * chieuCao);
        public int SucKhoe() => K < 19 ? -1 : K > 25 ? 1 : 0;
        public override string ToString() =>
            $"{hoTen}, sinh {namSinh}, {chieuCao} m, {trongLuong} kg, " + (SucKhoe() < 0 ? "gầy ốm" : SucKhoe() > 0 ? "béo phì" : "sức khỏe tốt");
        public static double operator +(NGUOI a, NGUOI b) => a.trongLuong + b.trongLuong;
        public static double operator +(NGUOI a, double f) => a.trongLuong + f;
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
            var ds = new[]
            {
                new NGUOI("An", 2004, 1.72, 75), new NGUOI("Bình", 2005, 1.70, 52),
                new NGUOI("Chi", 2004, 1.58, 45), new NGUOI("Dũng", 2003, 1.78, 85),
                new NGUOI("Hoa", 2005, 1.55, 65)
            };
            foreach (var p in ds) Console.WriteLine(p);
            Console.WriteLine("-- Cao từ 1,7 m và nặng từ 70 kg --");
            foreach (var p in ds.Where(p => p.ChieuCao >= 1.7 && p.TrongLuong >= 70)) Console.WriteLine(p);
            Console.WriteLine("-- Cần tăng cân --");
            foreach (var p in ds.Where(p => p.SucKhoe() < 0))
                Console.WriteLine($"{p.HoTen}: thêm {19 * p.ChieuCao * p.ChieuCao - p.TrongLuong:0.##} kg");
            Console.WriteLine($"An + Bình = {ds[0] + ds[1]} kg; An + 2,5 = {ds[0] + 2.5} kg");
            double tong = ds.Sum(p => p.TrongLuong);
            var xe = new[] { 250, 450, 500, 1000 }.Where(t => t >= tong);
            Console.WriteLine($"Tổng {tong} kg. Xe chở được cả 5 người: {string.Join(", ", xe)} kg");
        }
    }
}
