using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nazuben_masiv_05._02._el_dnevnik
{
    internal class Program
    {
        static void Input(ArrayList class10A)
        {

            ArrayList s1 = new ArrayList();
            s1.Add("Ivan");
            s1.Add(new int[] { 5, 6, 6, 5 });

            ArrayList s2 = new ArrayList();
            s2.Add("Maria");
            s2.Add(new int[] { 6, 6, 5 });

            ArrayList s3 = new ArrayList();
            s3.Add("Georgi");
            s3.Add(new int[] { 4, 5 });

            class10A.Add(s1);
            class10A.Add(s2);
            class10A.Add(s3);
        }
        static void SrAritmUchenik(ArrayList class10A, List<string> names, int[][] grades, int studentsCount)
        {
            int[] studentGrades = null;
            for (int i = 0; i < class10A.Count; i++)
            {
                ArrayList student = (ArrayList)class10A[i];
                string name = "";
               
                foreach (object item in student)
                {
                    if (item is string)
                        name = (string)item;
                    if (item is int[])
                        studentGrades = (int[])item;
                }
                names.Add(name);
                grades[i] = studentGrades;
            }
            for (int i = 0; i < grades.Length; i++)
            {
                double all = 0;
                for (int j = 0; j < grades[i].Length; j++)
                {
                    all += grades[i][j];
                }
                double average = all / grades[i].Length;

                Console.WriteLine($"Name: {names[i]} >>>> AverageGrade: {average:F2} ");
            }
        }

        static void Kontrolni(int[][] grades)
        {

            int kontrolniMAX = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i].Length > kontrolniMAX)
                {
                    kontrolniMAX = grades[i].Length;
                }
            }

            for (int kontrolna = 0; kontrolna < kontrolniMAX; kontrolna++)
            {
                double sum = 0;
                int count = 0;
                for (int j = 0; j < grades.Length; j++)
                {
                    if (kontrolna < grades[j].Length)
                    {
                        sum += grades[j][kontrolna];
                        count++;
                    }

                }

                double average = sum / count;
                Console.WriteLine($"Kontrolna {kontrolna + 1} >>>>> Average: {average:F2}");
            }
        }

        static void OcenkiMAX(List<string> names, int[][] grades)
        {
            int ocenkiMAX = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i].Length > ocenkiMAX)
                {
                    ocenkiMAX = grades[i].Length;
                }
            }
            Console.Write($"Max ocenki -> ");
            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i].Length == ocenkiMAX)
                {
                    Console.WriteLine(string.Join(", ", names[i]));
                }
            }
        }


        static void Main(string[] args)
        {
            ArrayList class10A = new ArrayList();
            List<string> names = new List<string>();
            Input(class10A);
            int studentsCount = class10A.Count;
            int[][] grades = new int[studentsCount][];
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Средноаритметично на всеки ученик");
            Console.ResetColor();
            SrAritmUchenik(class10A, names, grades, studentsCount);

            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine("Средноаритметично по контролни");
            Console.ResetColor();
            Kontrolni(grades);

            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Ученик с най-много оценки");
            Console.ResetColor();
            OcenkiMAX(names, grades);
        }
    }
}
