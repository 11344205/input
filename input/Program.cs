using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace input
{
    internal class Student
    {   
        public int StudentID {get;set; }
        public double Chinese {get;set; }
        public double English {get;set; }
        public double Math {get;set; }
        public double GetAverage()
        {
            return (Chinese + English + Math) / 3.0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            int studentID;

            Console.WriteLine("--- 學生個人及班級成績計算系統 ---");
            Console.WriteLine("提示：學號輸入 0 即可結束資料輸入並計算班級平均。");

            while (true)
            {
                Console.WriteLine("------------------------------------------");

                Console.Write("請輸入學號: ");
                if (!int.TryParse(Console.ReadLine(), out studentID))
                {
                    Console.WriteLine("學號格式錯誤，請重新輸入。");
                    continue;
                }
                if (studentID == 0)
                {
                    break; 
                }

                Console.Write("請輸入國文成績: ");
                if (!double.TryParse(Console.ReadLine(), out double chinese) || chinese < 0 || chinese > 100)
                {
                    Console.WriteLine("成績格式錯誤或範圍不正確 (0-100)，請重新輸入此筆資料。");
                    continue;
                }

                Console.Write("請輸入英文成績: ");
                if (!double.TryParse(Console.ReadLine(), out double english) || english < 0 || english > 100)
                {
                    Console.WriteLine("成績格式錯誤或範圍不正確 (0-100)，請重新輸入此筆資料。");
                    continue;
                }

                Console.Write("請輸入數學成績: ");
                if (!double.TryParse(Console.ReadLine(), out double math) || math < 0 || math > 100)
                {
                    Console.WriteLine("成績格式錯誤或範圍不正確 (0-100)，請重新輸入此筆資料。");
                    continue;
                }

                Student newStudent = new Student
                {
                    StudentID = studentID,
                    Chinese = chinese,
                    English = english,
                    Math = math
                };
                students.Add(newStudent);

                Console.WriteLine($"學號 {studentID} 的個人平均成績: {newStudent.GetAverage():F2}");
            }
            Console.WriteLine("\n==========================================");
            if (students.Count == 0)
            {
                Console.WriteLine("未輸入任何學生資料。程式結束。");
            }
            else
            {
                int totalStudents = students.Count;

                double totalChinese = students.Sum(s => s.Chinese);
                double totalEnglish = students.Sum(s => s.English);
                double totalMath = students.Sum(s => s.Math);

                double avgChinese = totalChinese / totalStudents;
                double avgEnglish = totalEnglish / totalStudents;
                double avgMath = totalMath / totalStudents;

                Console.WriteLine($"班級成績總結：總學生人數 {totalStudents} 人");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"國文班級平均: {avgChinese:F2}");
                Console.WriteLine($"英文班級平均: {avgEnglish:F2}");
                Console.WriteLine($"數學班級平均: {avgMath:F2}");
                Console.WriteLine("==========================================");
            }
        }
    }
}
