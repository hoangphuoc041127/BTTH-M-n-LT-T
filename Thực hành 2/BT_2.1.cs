// Bài 2.1 - Bài 1: Đổi hệ 10 sang hệ 16 bằng stack
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH2.Bai1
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

namespace BTTH2.Bai1
{
    class Stack
    {
        private readonly int[] s = new int[64];
        private int top = -1;
        public bool IsEmpty => top == -1;
        public void Push(int x) => s[++top] = x;
        public int Pop() => s[top--];
    }
    class Hexa
    {
        private int n;
        private readonly Stack s = new Stack();
        private string kq = "";
        public void Nhap() => n = Doc.Nguyen("Số nguyên không âm (hệ 10): ", 0);
        public void ChuyenCoSo()
        {
            int m = n;
            do { s.Push(m % 16); m /= 16; } while (m > 0);
            var sb = new StringBuilder();
            while (!s.IsEmpty) sb.Append("0123456789ABCDEF"[s.Pop()]);
            kq = sb.ToString();
        }
        public void Hien() => Console.WriteLine($"{n} (hệ 10) = {kq} (hệ 16)");
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        public static void Run() { var h = new Hexa(); h.Nhap(); h.ChuyenCoSo(); h.Hien(); }
    }
}
