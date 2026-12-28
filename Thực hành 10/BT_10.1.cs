// Bài 10.1 - Quản lý nhân sự
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH10.Bai1
{
    using homework01;
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        // Gọi một thao tác, nếu vi phạm ràng buộc thì báo lỗi
        static void Thu(Action viec)
        {
            try { viec(); }
            catch (Exception e) { Console.WriteLine("Lỗi: " + e.Message); }
        }
        public static void Run()
        {
            var kt = new Department("Ke toan");
            var cn = new Department("Cong nghe");
            var m = new Manager("  nguyen   VAN an ", true, new DateTime(1985, 5, 2), cn, 20, 5, 12);
            var s = new Staff("tran thi binh", false, new DateTime(1998, 1, 20), cn, 12, 2);
            var t = new Trainee("le van cuong", true, new DateTime(2004, 9, 9), null, 4);
            cn.addEmployee(t);
            cn.SortEmployees();
            cn.printAllEmployees();
            Console.WriteLine($"Tổng thu nhập: {cn.getIncome()} triệu, {cn.getNumOfEmployees()} người");
            s.setDepartment(kt);
            Console.WriteLine("Sau khi chuyển 1 nhân viên sang Kế toán:");
            cn.printAllEmployees(); kt.printAllEmployees();
            Console.WriteLine("Thử thêm trưởng phòng thứ hai:");
            Thu(() => new Manager("pham van dung", true, new DateTime(1980, 3, 3), cn, 18, 4, 1));
            cn.removeEmployee(m);
            Console.WriteLine($"Trưởng phòng Công nghệ: {cn.getManager()?.getName() ?? "chưa có"}");
        }
    }
}

namespace homework01
{
    public abstract class Employee
    {
        private string name;
        private bool gender;
        private DateTime dateOfBirth;
        private Department department;
        private float salary;

        protected Employee(string name, bool gender, DateTime dob, Department department, float salary)
        {
            this.name = ChuanHoaTen(name);
            setGender(gender); setDateOfBirth(dob); setSalary(salary);
            this.initialDepartment = department;
        }
        private readonly Department initialDepartment;
        // Lớp con gọi sau khi đã gán xong dữ liệu riêng
        protected void VaoPhongBanDau() => setDepartment(initialDepartment);

        private static string ChuanHoaTen(string s)
        {
            var tu = (s ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 0 || !tu.All(w => w.All(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))))
                throw new ArgumentException("Tên chỉ gồm chữ cái tiếng Anh và dấu cách");
            return string.Join(" ", tu.Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));
        }
        public void setGender(bool g) => gender = g;
        public void setDateOfBirth(DateTime d) =>
            dateOfBirth = d <= DateTime.Today ? d : throw new ArgumentException("Ngày sinh không hợp lệ");
        public void setSalary(float s) => salary = s >= 0 ? s : throw new ArgumentException("Lương không được âm");
        public void setDepartment(Department d)
        {
            if (d == department) return;
            d?.KiemTra(this);          // kiểm tra trước khi rời phòng cũ
            department?.Xoa(this);
            department = d;
            d?.Them(this);
        }
        public string getName() => name;
        public bool getGender() => gender;
        public DateTime getDateOfBirth() => dateOfBirth;
        public Department getDepartment() => department;
        protected float Salary => salary;
        public virtual float getIncome() => salary;
        public virtual void printInformation() =>
            Console.WriteLine($"{GetType().Name}\t{name}\t{(gender ? "Nam" : "Nữ")}\t{dateOfBirth:dd/MM/yyyy}\t{getIncome()} triệu");
    }

    public class Manager : Employee
    {
        private float allowance;
        private int tenure;
        public Manager(string name, bool gender, DateTime dob, Department d, float salary, float allowance, int tenure)
            : base(name, gender, dob, d, salary) { setAllowance(allowance); setTenure(tenure); VaoPhongBanDau(); }
        public void setAllowance(float a) => allowance = a >= 0 ? a : throw new ArgumentException("Phụ cấp không được âm");
        public void setTenure(int t) => tenure = t >= 0 ? t : throw new ArgumentException("Số tháng không được âm");
        public int getTenure() => tenure;
        public override float getIncome() => Salary + allowance;
    }

    public class Staff : Employee
    {
        private int level;
        public Staff(string name, bool gender, DateTime dob, Department d, float salary, int level)
            : base(name, gender, dob, d, salary) { setLevel(level); VaoPhongBanDau(); }
        public void setLevel(int l) => level = l >= 0 ? l : throw new ArgumentException("Bậc không được âm");
        public int getLevel() => level;
    }

    public class Trainee : Employee
    {
        public Trainee(string name, bool gender, DateTime dob, Department d, float salary)
            : base(name, gender, dob, d, salary) { VaoPhongBanDau(); }
    }

    public class Department
    {
        private readonly string name;
        private readonly List<Employee> ds = new List<Employee>();
        public Department(string name) { this.name = name; }
        public string getName() => name;
        public float getIncome() => ds.Sum(e => e.getIncome());
        public int getNumOfEmployees() => ds.Count;
        public Manager getManager() => ds.OfType<Manager>().FirstOrDefault();
        public Employee getEmployee(int index) => ds[index];
        public void addEmployee(Employee e) => e.setDepartment(this);
        public void removeEmployee(int index) => ds[index].setDepartment(null);
        public void removeEmployee(Employee e) { if (e.getDepartment() == this) e.setDepartment(null); }
        public void printAllEmployees()
        {
            Console.WriteLine($"Phòng {name}:");
            foreach (var e in ds) e.printInformation();
        }
        public void SortEmployees() => ds.Sort((a, b) => string.CompareOrdinal(a.getName(), b.getName()));

        internal void KiemTra(Employee e)
        {
            if (e is Manager && getManager() != null) throw new InvalidOperationException($"Phòng {name} đã có trưởng phòng");
        }
        internal void Them(Employee e) => ds.Add(e);
        // Người cuối danh sách được chuyển vào vị trí vừa trống
        internal void Xoa(Employee e)
        {
            int i = ds.IndexOf(e);
            ds[i] = ds[ds.Count - 1];
            ds.RemoveAt(ds.Count - 1);
        }
    }
}
