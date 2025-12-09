using System;

namespace StudentServiceCenter
{
    // คลาส StudentService เป็นคลาสหลักที่เก็บเมธอดต่าง ๆ ของศูนย์บริการนักศึกษา
    public class StudentService
    {
        // เมธอด ShowMenu() ใช้แสดงเมนูให้ผู้ใช้เลือก
        public void ShowMenu()
        {
            Console.WriteLine("=== Student Service Menu ===");
            Console.WriteLine("1. Check GPA");
            Console.WriteLine("2. Check Tuition Fee");
            Console.WriteLine("3. Student Information");
            Console.WriteLine("4. Exit Program");
            Console.Write("Select a menu (1-4): "); // แสดงข้อความให้ผู้ใช้กรอกหมายเลขเมนู
        }

        // เมธอด ProcessMenu() ใช้ประมวลผลเมนูตามตัวเลขที่ผู้ใช้เลือก
        // ใช้ switch-case ตามที่โจทย์กำหนด
        public void ProcessMenu(int menu)
        {
            switch (menu)
            {
                case 1:
                    ShowGPA();      // เรียกเมธอดแสดงเกรดเฉลี่ย
                    break;

                case 2:
                    ShowTuitionFee();  // เรียกเมธอดแสดงค่าเทอม
                    break;

                case 3:
                    ShowStudentInfo(); // เรียกเมธอดแสดงข้อมูลนักศึกษา
                    break;

                case 4:
                    Console.WriteLine("Exiting the program..."); // แสดงข้อความออกจากระบบ
                    break;

                default:
                    Console.WriteLine("Invalid menu. Please try again."); // กรณีกรอกเมนูผิด
                    break;
            }
        }

        // เมธอด ShowGPA() แสดงเกรดเฉลี่ย (กำหนดค่าขึ้นมาเองตามโจทย์)
        public void ShowGPA()
        {
            double gpa = 3.25; // ค่าที่กำหนดเอง
            Console.WriteLine($"Your GPA is: {gpa}");
        }

        // เมธอด ShowTuitionFee() แสดงค่าเทอม
        public void ShowTuitionFee()
        {
            double fee = 15000; // ค่าเทอมกำหนดเอง
            Console.WriteLine($"Your tuition fee is: {fee} Baht");
        }

        // เมธอด ShowStudentInfo() แสดงข้อมูลนักศึกษา
        public void ShowStudentInfo()
        {
            Console.WriteLine("=== Student Information ===");
            Console.WriteLine("Name: Ittikorn Sirivejaband");
            Console.WriteLine("Major: Information Technology");
            Console.WriteLine("Student ID: 654XXXXXXX");
        }
    }

    // คลาส MainProgram คือคลาสหลักที่ใช้เริ่มโปรแกรม (จุดเริ่มต้นของ C#)
    class MainProgram
    {
        static void Main(string[] args)
        {
            // สร้างออบเจกต์ service จากคลาส StudentService
            // เพื่อเรียกใช้งานเมธอดต่าง ๆ
            StudentService service = new StudentService();

            int menu = 0;  // ตัวแปรเก็บค่าหมายเลขเมนู

            // วนลูปจนกว่าผู้ใช้จะเลือกเมนู 4 (ออกจากระบบ)
            while (menu != 4)
            {
                service.ShowMenu();  // แสดงเมนู
                menu = int.Parse(Console.ReadLine()); // รับค่าเมนูจากคีย์บอร์ด (เป็นตัวเลข)

                service.ProcessMenu(menu); // ประมวลผลเมนูที่ผู้ใช้เลือก

                Console.WriteLine(); // เพื่อเว้นบรรทัดให้ดูสวยงาม
            }

            // ออกจากลูปแล้ว แสดงข้อความปิดระบบ
            Console.WriteLine("You have exited the system. Thank you!");
        }
    }
}
