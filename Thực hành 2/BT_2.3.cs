// Bài 2.3 - Bài 3: Queue (hàng đợi vòng)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH2.Bai3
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

namespace BTTH2.Bai3
{
    class Queue
    {
        private readonly int[] q;
        private int front, rear, dem;
        public Queue(int n) { q = new int[n]; }
        public bool isEmpty() => dem == 0;
        public bool isFull() => dem == q.Length;
        public void push(int x)
        {
            if (isFull()) throw new InvalidOperationException("Queue đầy");
            q[rear] = x; rear = (rear + 1) % q.Length; dem++;
        }
        public int pop()
        {
            if (isEmpty()) throw new InvalidOperationException("Queue rỗng");
            int x = q[front]; front = (front + 1) % q.Length; dem--;
            return x;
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
            var q = new Queue(Doc.Nguyen("Kích thước queue: ", 1, 1000));
            while (!q.isFull())
            {
                int x = Doc.Nguyen("Nhập số (0 để dừng): ");
                if (x == 0) break;
                q.push(x);
            }
            Console.Write("Lấy ra: ");
            while (!q.isEmpty()) Console.Write(q.pop() + " ");
            Console.WriteLine();
        }
    }
}
