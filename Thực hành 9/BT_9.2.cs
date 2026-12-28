// Bài 9.2 - Bài 2: Trận đấu bóng rổ
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH9.Bai2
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

namespace BTTH9.Bai2
{
    interface BasketballListener
    {
        void homeTeamScored(int diem);
        void visitingTeamScored(int diem);
        void endOfQuarter();
        void setHomeTeam(string ten);
        void setVisitingTeam(string ten);
    }
    class ScoreBoard : BasketballListener
    {
        private string home = "Đội nhà", visit = "Đội khách";
        private int diemNha, diemKhach;
        public int Hiep { get; private set; } = 1;
        public bool KetThuc => Hiep > 4;
        public void setHomeTeam(string ten) => home = ten;
        public void setVisitingTeam(string ten) => visit = ten;
        public void homeTeamScored(int d) { diemNha += d; Hien(); }
        public void visitingTeamScored(int d) { diemKhach += d; Hien(); }
        public void endOfQuarter() { Console.WriteLine($"Hết hiệp {Hiep}"); Hiep++; Hien(); }
        public void Hien() => Console.WriteLine($"[{(KetThuc ? "Kết thúc" : "Hiệp " + Hiep)}] {home} {diemNha} - {diemKhach} {visit}");
    }
    class BasketballGame
    {
        private readonly ScoreBoard board = new ScoreBoard();
        public void Play()
        {
            board.setHomeTeam(Doc.Chuoi("Tên đội nhà: "));
            board.setVisitingTeam(Doc.Chuoi("Tên đội khách: "));
            board.Hien();
            while (!board.KetThuc)
            {
                int c = Doc.Nguyen("1. Đội nhà ghi điểm  2. Đội khách ghi điểm  3. Hết hiệp: ", 1, 3);
                if (c == 3) board.endOfQuarter();
                else
                {
                    int d = Doc.Nguyen("Số điểm (1-3): ", 1, 3);
                    if (c == 1) board.homeTeamScored(d); else board.visitingTeamScored(d);
                }
            }
        }
    }
    static class Demo { static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }
        public static void Run() => new BasketballGame().Play(); }
}
