// Bài 4.5 - Bài 5: Quản lý World Cup 32 đội
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH4.Bai5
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

namespace BTTH4.Bai5
{
    class DoiBong
    {
        public string Ten, HuanLuyenVien;
        public List<string> CauThu = new List<string>();
        public int Diem, BanThang, BanThua;
        public int HieuSo => BanThang - BanThua;
    }
    class TranDau
    {
        public string Vong;
        public DoiBong A, B;
        public int BanA, BanB;
        public bool DaDa;
        public DoiBong Thang, Thua;
        public override string ToString() =>
            $"[{Vong}] {A.Ten} {(DaDa ? $"{BanA}-{BanB}" : "vs")} {B.Ten}" + (DaDa && BanA == BanB && Thang != null ? $" (luân lưu: {Thang.Ten} thắng)" : "");
    }
    class BangThiDau
    {
        public string TenBang;
        public List<DoiBong> Doi = new List<DoiBong>();
        public List<DoiBong> XepHang() =>
            Doi.OrderByDescending(d => d.Diem).ThenByDescending(d => d.HieuSo).ThenByDescending(d => d.BanThang).ToList();
    }
    class GiaiDau
    {
        private readonly List<BangThiDau> bang = new List<BangThiDau>();
        private readonly List<TranDau> lich = new List<TranDau>();   // lịch thi đấu
        private readonly Random rd = new Random();
        private bool tuDong;

        public void KhoiTao()
        {
            tuDong = Doc.Nguyen("1. Tự sinh dữ liệu để chạy thử  2. Nhập tay: ", 1, 2) == 1;
            for (int b = 0; b < 8; b++)
            {
                var bg = new BangThiDau { TenBang = ((char)('A' + b)).ToString() };
                for (int i = 1; i <= 4; i++)
                {
                    var d = new DoiBong { Ten = $"Doi {bg.TenBang}{i}", HuanLuyenVien = "HLV" };
                    if (!tuDong)
                    {
                        d.Ten = Doc.Chuoi($"Bảng {bg.TenBang} - tên đội {i}: ");
                        d.HuanLuyenVien = Doc.Chuoi("Huấn luyện viên: ");
                        d.CauThu = Doc.Chuoi("Cầu thủ (cách nhau bằng dấu phẩy): ").Split(',').Select(s => s.Trim()).ToList();
                    }
                    bg.Doi.Add(d);
                }
                bang.Add(bg);
                for (int i = 0; i < 4; i++)
                    for (int j = i + 1; j < 4; j++)
                        lich.Add(new TranDau { Vong = "Bảng " + bg.TenBang, A = bg.Doi[i], B = bg.Doi[j] });
            }
        }
        private void Da(TranDau t, bool loaiTrucTiep)
        {
            Console.WriteLine(t);
            t.BanA = tuDong ? rd.Next(5) : Doc.Nguyen($"  Bàn thắng {t.A.Ten}: ", 0, 99);
            t.BanB = tuDong ? rd.Next(5) : Doc.Nguyen($"  Bàn thắng {t.B.Ten}: ", 0, 99);
            t.DaDa = true;
            t.A.BanThang += t.BanA; t.A.BanThua += t.BanB;
            t.B.BanThang += t.BanB; t.B.BanThua += t.BanA;
            bool aThang = t.BanA > t.BanB;
            if (loaiTrucTiep)
            {
                if (t.BanA == t.BanB)
                    aThang = tuDong ? rd.Next(2) == 0 : Doc.Nguyen("  Hòa. Đội thắng luân lưu (1 hoặc 2): ", 1, 2) == 1;
                t.Thang = aThang ? t.A : t.B; t.Thua = aThang ? t.B : t.A;
            }
            else if (t.BanA == t.BanB) { t.A.Diem++; t.B.Diem++; }
            else (aThang ? t.A : t.B).Diem += 3;
        }
        private List<TranDau> Vong(string ten, List<DoiBong> doi)
        {
            var ds = new List<TranDau>();
            for (int i = 0; i + 1 < doi.Count; i += 2) ds.Add(new TranDau { Vong = ten, A = doi[i], B = doi[i + 1] });
            lich.AddRange(ds);
            foreach (var t in ds) { Da(t, true); XemThongTin(); }
            return ds;
        }
        private void XemThongTin()
        {
            if (tuDong) return;
            while (true)
            {
                int c = Doc.Nguyen("0. Tiếp tục  1. Bảng xếp hạng  2. Lịch và kết quả: ", 0, 2);
                if (c == 0) return;
                if (c == 1) InBang(); else foreach (var t in lich) Console.WriteLine(t);
            }
        }
        private void InBang()
        {
            foreach (var b in bang)
            {
                Console.WriteLine($"Bảng {b.TenBang}");
                foreach (var d in b.XepHang())
                    Console.WriteLine($"  {d.Ten,-15} {d.Diem} điểm, hiệu số {d.HieuSo}");
            }
        }
        public void ThiDau()
        {
            foreach (var t in lich.ToList()) { Da(t, false); XemThongTin(); }
            InBang();
            var q = bang.Select(b => b.XepHang()).ToList();
            var doi = new List<DoiBong>();
            // Nhất bảng này gặp nhì bảng kia; hai nhánh tách nhau
            foreach (var (x, y) in new[] { (0, 1), (2, 3), (4, 5), (6, 7), (1, 0), (3, 2), (5, 4), (7, 6) })
            { doi.Add(q[x][0]); doi.Add(q[y][1]); }
            var v = Vong("Vòng 1/8", doi);
            v = Vong("Tứ kết", v.Select(t => t.Thang).ToList());
            v = Vong("Bán kết", v.Select(t => t.Thang).ToList());
            Vong("Tranh hạng ba", v.Select(t => t.Thua).ToList());
            var ck = Vong("Chung kết", v.Select(t => t.Thang).ToList())[0];
            foreach (var t in lich.Where(t => !t.Vong.StartsWith("Bảng"))) Console.WriteLine(t);
            Console.WriteLine($"VÔ ĐỊCH: {ck.Thang.Ten}");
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

        public static void Run() { var g = new GiaiDau(); g.KhoiTao(); g.ThiDau(); }
    }
}
