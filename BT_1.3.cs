// Bài 1.3 - Bài 3: Lớp Stack
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH1.Bai3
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

namespace BTTH1.Bai3
{
    class Stack
    {
        private int top = -1;
        private readonly int[] s;
        public Stack() : this(20) { }
        public Stack(int n) { s = new int[n]; }
        public bool isEmpty() => top == -1;
        public bool isFull() => top == s.Length - 1;
        public void push(int x)
        {
            if (isFull()) throw new InvalidOperationException("Stack đầy");
            s[++top] = x;
        }
        public int pop()
        {
            if (isEmpty()) throw new InvalidOperationException("Stack rỗng");
            return s[top--];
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
            var st = new Stack(Doc.Nguyen("Kích thước stack: ", 1, 1000));
            while (!st.isFull())
            {
                int x = Doc.Nguyen("Nhập số cần đẩy vào (0 để dừng): ");
                if (x == 0) break;
                st.push(x);
            }
            Console.Write("Lấy ra: ");
            while (!st.isEmpty()) Console.Write(st.pop() + " ");
            Console.WriteLine();
        }
    }
}
