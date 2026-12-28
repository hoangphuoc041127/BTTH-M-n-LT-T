// Bài 7.2 - Bài 2: Các thuật toán sắp xếp
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH7.Bai2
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

namespace BTTH7.Bai2
{
    abstract class DaySo
    {
        protected int[] a = new int[0];
        public void Nhap()
        {
            a = new int[Doc.Nguyen("Số phần tử: ", 1, 1000)];
            for (int i = 0; i < a.Length; i++) a[i] = Doc.Nguyen($"a[{i}] = ");
        }
        public void Chep(DaySo d) => a = (int[])d.a.Clone();
        public void Hien() => Console.WriteLine(string.Join(" ", a));
        public abstract void Sort();
        protected void DoiCho(int i, int j) => (a[i], a[j]) = (a[j], a[i]);
    }
    class QuickSort : DaySo
    {
        public override void Sort() => Sap(0, a.Length - 1);
        private void Sap(int l, int r)
        {
            int i = l, j = r, x = a[(l + r) / 2];
            while (i <= j)
            {
                while (a[i] < x) i++;
                while (a[j] > x) j--;
                if (i <= j) DoiCho(i++, j--);
            }
            if (l < j) Sap(l, j);
            if (i < r) Sap(i, r);
        }
    }
    class BubbleSort : DaySo
    {
        public override void Sort()
        {
            for (int i = 0; i < a.Length - 1; i++)
                for (int j = a.Length - 1; j > i; j--) if (a[j] < a[j - 1]) DoiCho(j, j - 1);
        }
    }
    class SelectionSort : DaySo
    {
        public override void Sort()
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int m = i;
                for (int j = i + 1; j < a.Length; j++) if (a[j] < a[m]) m = j;
                DoiCho(i, m);
            }
        }
    }
    class InsertSort : DaySo
    {
        public override void Sort()
        {
            for (int i = 1; i < a.Length; i++)
            {
                int x = a[i], j = i - 1;
                while (j >= 0 && a[j] > x) { a[j + 1] = a[j]; j--; }
                a[j + 1] = x;
            }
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
            var goc = new QuickSort(); goc.Nhap();
            foreach (DaySo d in new DaySo[] { new QuickSort(), new BubbleSort(), new SelectionSort(), new InsertSort() })
            {
                d.Chep(goc); d.Sort();
                Console.Write($"{d.GetType().Name}: "); d.Hien();
            }
        }
    }
}
