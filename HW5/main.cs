using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW5
{
    public interface IMotor
    {
        void inputInfor();     // Nhập thông tin
        void displayInfor();   // Hiển thị thông tin
        void changeInfor();    // Thay đổi thông tin
    }

    // Lớp Motor thực thi interface IMotor
    public class Motor : IMotor
    {
        // Thuộc tính
        private string code;
        private string name;
        private double capacity;
        private int num;

        // Constructor không tham số
        public Motor()
        {
            code = "";
            name = "";
            capacity = 0;
            num = 0;
        }

        // Constructor có tham số
        public Motor(string code, string name, double capacity, int num)
        {
            this.code = code;
            this.name = name;
            this.capacity = capacity;
            this.num = num;
        }

        // Getter và Setter
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Capacity
        {
            get { return capacity; }
            set { capacity = value; }
        }

        public int Num
        {
            get { return num; }
            set { num = value; }
        }

        // Cài đặt các phương thức của IMotor
        public void inputInfor()
        {
            Console.Write("Nhập mã xe: ");
            code = Console.ReadLine();

            Console.Write("Nhập tên loại xe: ");
            name = Console.ReadLine();

            Console.Write("Nhập dung tích xi-lanh: ");
            capacity = double.Parse(Console.ReadLine());

            Console.Write("Nhập kiểu truyền lực (1: tay ga, 2: xe số): ");
            num = int.Parse(Console.ReadLine());
        }

        public void displayInfor()
        {
            Console.WriteLine("\n--- THÔNG TIN XE ---");
            Console.WriteLine("Mã xe: " + code);
            Console.WriteLine("Tên loại xe: " + name);
            Console.WriteLine("Dung tích xi-lanh: " + capacity);
            Console.WriteLine("Kiểu truyền lực: " + (num == 1 ? "Tay ga" : "Xe số"));
        }

        public void changeInfor()
        {
            Console.WriteLine("\n--- CẬP NHẬT THÔNG TIN XE ---");
            Console.Write("Nhập tên loại xe mới: ");
            name = Console.ReadLine();
            Console.Write("Nhập dung tích xi-lanh mới: ");
            capacity = double.Parse(Console.ReadLine());
        }
    }
}
