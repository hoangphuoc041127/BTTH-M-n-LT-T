// Bài 1.2 - Bài 2: Lớp Employee
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH1.Bai2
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
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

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
