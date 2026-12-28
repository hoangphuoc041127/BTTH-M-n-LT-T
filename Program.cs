// BÀI THỰC HÀNH 1: Lớp và đối tượng
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH1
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

    static class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            while (true)
            {
                int c = Doc.Nguyen("\n=== BÀI THỰC HÀNH 1 === Chọn bài (1-5, 0 để thoát): ", 0, 5);
                if (c == 0) return;
                switch (c)
                {
                    case 1: Bai1.Demo.Run(); break;
                    case 2: Bai2.Demo.Run(); break;
                    case 3: Bai3.Demo.Run(); break;
                    case 4: Bai4.Demo.Run(); break;
                    case 5: Bai5.Demo.Run(); break;
                }
            }
        }
    }
}

// ===== Bài 1: Lớp Diem =====
namespace BTTH1.Bai1
{
    class Diem
    {
        private double x;
        private double y;
        public Diem() : this(0, 0) { }
        public Diem(double x, double y) { this.x = x; this.y = y; }
        public void nhap() { x = Doc.Thuc("  x = "); y = Doc.Thuc("  y = "); }
        public void hienThi() => Console.WriteLine($"({x}, {y})");
        public double khoangCach(Diem d) => Math.Sqrt(Math.Pow(x - d.x, 2) + Math.Pow(y - d.y, 2));
    }
    static class Demo
    {
        public static void Run()
        {
            Diem a = new Diem(), b = new Diem();
            Console.WriteLine("Điểm A:"); a.nhap();
            Console.WriteLine("Điểm B:"); b.nhap();
            a.hienThi(); b.hienThi();
            Console.WriteLine($"Khoảng cách AB = {a.khoangCach(b):0.###}");
        }
    }
}

// ===== Bài 2: Lớp Employee =====
namespace BTTH1.Bai2
{
    class Employee
    {
        private static int nextId = 1;
        private static double basicSalary = 2340000;   // dùng chung cho mọi đối tượng
        private readonly int id;
        private readonly int yearOfBirth;               // không đổi sau khi tạo
        private string name;
        private double salaryLevel;

        public Employee(string name, int yearOfBirth, double salaryLevel)
        {
            id = nextId++;
            this.name = name;
            this.yearOfBirth = yearOfBirth;
            this.salaryLevel = salaryLevel;
        }
        public int getId() => id;
        public string getName() => name;
        public int getYearOfBirth() => yearOfBirth;
        public double getIncome() => salaryLevel * basicSalary;
        public void setSalaryLevel(double level) => salaryLevel = level;
        public static void setBasicSalary(double salary) => basicSalary = salary;
        public void display() =>
            Console.WriteLine($"{id}\t{name}\t{yearOfBirth}\t{basicSalary:N0}\t{getIncome():N0}");
    }
    static class Demo
    {
        public static void Run()
        {
            int n = Doc.Nguyen("Số người lao động: ", 1, 100);
            var ds = new Employee[n];
            for (int i = 0; i < n; i++)
                ds[i] = new Employee(Doc.Chuoi("Họ tên: "), Doc.Nguyen("Năm sinh: ", 1900, DateTime.Now.Year),
                                     Doc.Thuc("Bậc lương: ", 0));
            Employee.setBasicSalary(Doc.Thuc("Lương cơ bản: ", 0));
            Console.WriteLine("Mã\tHọ tên\tNăm sinh\tLương CB\tThu nhập");
            foreach (var e in ds) e.display();
        }
    }
}

// ===== Bài 3: Lớp Stack =====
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

// ===== Bài 4: Số phức =====
namespace BTTH1.Bai4
{
    class ComplexNumber
    {
        private double thuc, ao;
        public ComplexNumber(double thuc, double ao) { this.thuc = thuc; this.ao = ao; }
        public ComplexNumber tong(ComplexNumber t2) => new ComplexNumber(thuc + t2.thuc, ao + t2.ao);
        public ComplexNumber hieu(ComplexNumber t2) => new ComplexNumber(thuc - t2.thuc, ao - t2.ao);
        public ComplexNumber tich(ComplexNumber t2) =>
            new ComplexNumber(thuc * t2.thuc - ao * t2.ao, ao * t2.thuc + thuc * t2.ao);
        public override string ToString() => ao >= 0 ? $"{thuc} + {ao}i" : $"{thuc} - {-ao}i";
        public void hienThi() => Console.WriteLine(this);
    }
    static class Demo
    {
        static ComplexNumber Nhap(string ten) =>
            new ComplexNumber(Doc.Thuc($"Phần thực {ten}: "), Doc.Thuc($"Phần ảo {ten}: "));
        public static void Run()
        {
            var a = Nhap("z1"); var b = Nhap("z2");
            Console.WriteLine($"Tổng: {a.tong(b)}\nHiệu: {a.hieu(b)}\nTích: {a.tich(b)}");
        }
    }
}

// ===== Bài 5: Ma trận =====
namespace BTTH1.Bai5
{
    class MaTran
    {
        private readonly int sh, sc;
        private readonly double[,] a;
        public MaTran(int sh, int sc) { this.sh = sh; this.sc = sc; a = new double[sh, sc]; }
        public void nhap()
        {
            for (int i = 0; i < sh; i++)
                for (int j = 0; j < sc; j++) a[i, j] = Doc.Thuc($"  a[{i},{j}] = ");
        }
        public void print()
        {
            for (int i = 0; i < sh; i++)
            {
                for (int j = 0; j < sc; j++) Console.Write($"{a[i, j],8:0.##}");
                Console.WriteLine();
            }
        }
        public bool tuongThich(MaTran b) => sc == b.sh;                    // nhân được
        public bool cungCo(MaTran b) => sh == b.sh && sc == b.sc;          // cộng, trừ được
        public bool maTranVuong() => sh == sc;
        private MaTran Tao(int h, int c, Func<int, int, double> f)
        {
            var m = new MaTran(h, c);
            for (int i = 0; i < h; i++)
                for (int j = 0; j < c; j++) m.a[i, j] = f(i, j);
            return m;
        }
        public MaTran cong(MaTran b) => Tao(sh, sc, (i, j) => a[i, j] + b.a[i, j]);
        public MaTran hieu(MaTran b) => Tao(sh, sc, (i, j) => a[i, j] - b.a[i, j]);
        public MaTran doiDau() => Tao(sh, sc, (i, j) => -a[i, j]);
        public MaTran chuyenVi() => Tao(sc, sh, (i, j) => a[j, i]);
        public MaTran tich(MaTran b) => Tao(sh, b.sc, (i, j) =>
        {
            double s = 0;
            for (int k = 0; k < sc; k++) s += a[i, k] * b.a[k, j];
            return s;
        });
    }
    static class Demo
    {
        static MaTran Nhap(string ten)
        {
            var m = new MaTran(Doc.Nguyen($"Số hàng {ten}: ", 1, 20), Doc.Nguyen($"Số cột {ten}: ", 1, 20));
            m.nhap();
            return m;
        }
        public static void Run()
        {
            MaTran a = Nhap("A"), b = Nhap("B");
            if (a.cungCo(b))
            {
                Console.WriteLine("A + B:"); a.cong(b).print();
                Console.WriteLine("A - B:"); a.hieu(b).print();
            }
            else Console.WriteLine("Không cộng, trừ được.");
            if (a.tuongThich(b)) { Console.WriteLine("A x B:"); a.tich(b).print(); }
            else Console.WriteLine("Không nhân được.");
            Console.WriteLine("-A:"); a.doiDau().print();
            Console.WriteLine("Chuyển vị A:"); a.chuyenVi().print();
            Console.WriteLine("A vuông: " + (a.maTranVuong() ? "Có" : "Không"));
        }
    }
}
