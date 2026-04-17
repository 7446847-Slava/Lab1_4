#nullable disable
using System;

namespace Lab1_4
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Discipline { get; set; }
        public int CompletedLabs { get; set; }

        public Student(string lastName, string firstName, string discipline, int completedLabs)
        {
            LastName = lastName;
            FirstName = firstName;
            Discipline = discipline;
            CompletedLabs = completedLabs;
        }

        public void PrintRow()
        {
            Console.WriteLine(string.Format("{0,-12} | {1,-10} | {2,-15} | {3,-10}", LastName, FirstName, Discipline, CompletedLabs));
        }
    }

    class Program
    {
        static void PrintArray(Student[] arr)
        {
            Console.WriteLine(new string('-', 57));
            Console.WriteLine(string.Format("{0,-12} | {1,-10} | {2,-15} | {3,-10}", "Прізвище", "Ім'я", "Дисципліна", "К-ть лаб."));
            Console.WriteLine(new string('-', 57));
            foreach (var student in arr)
            {
                student.PrintRow();
            }
            Console.WriteLine(new string('-', 57));
            Console.WriteLine();
        }

        static Student[] CopyArray(Student[] source)
        {
            Student[] copy = new Student[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }

        static void CountingSortDescending(Student[] arr)
        {
            int n = arr.Length;
            if (n <= 1) return;

            int max = arr[0].CompletedLabs;
            int min = arr[0].CompletedLabs;
            for (int i = 1; i < n; i++)
            {
                if (arr[i].CompletedLabs > max) max = arr[i].CompletedLabs;
                if (arr[i].CompletedLabs < min) min = arr[i].CompletedLabs;
            }

            int range = max - min + 1;
            int[] count = new int[range];
            Student[] output = new Student[n];

            for (int i = 0; i < n; i++)
            {
                count[arr[i].CompletedLabs - min]++;
            }

            for (int i = range - 2; i >= 0; i--)
            {
                count[i] += count[i + 1];
            }

            for (int i = n - 1; i >= 0; i--)
            {
                int val = arr[i].CompletedLabs - min;
                output[count[val] - 1] = arr[i];
                count[val]--;
            }

            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];
            }
        }

        static void RadixSortDescending(Student[] arr)
        {
            int n = arr.Length;
            if (n <= 1) return;

            int max = arr[0].CompletedLabs;
            for (int i = 1; i < n; i++)
            {
                if (arr[i].CompletedLabs > max) max = arr[i].CompletedLabs;
            }

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                CountSortByDigitDescending(arr, n, exp);
            }
        }

        static void CountSortByDigitDescending(Student[] arr, int n, int exp)
        {
            Student[] output = new Student[n];
            int[] count = new int[10];

            for (int i = 0; i < n; i++)
            {
                count[(arr[i].CompletedLabs / exp) % 10]++;
            }

            for (int i = 8; i >= 0; i--)
            {
                count[i] += count[i + 1];
            }

            for (int i = n - 1; i >= 0; i--)
            {
                int digit = (arr[i].CompletedLabs / exp) % 10;
                output[count[digit] - 1] = arr[i];
                count[digit]--;
            }

            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];
            }
        }

        static void BottomUpMergeSortDescending(Student[] arr)
        {
            int n = arr.Length;
            Student[] temp = new Student[n];

            for (int currSize = 1; currSize < n; currSize = 2 * currSize)
            {
                for (int leftStart = 0; leftStart < n - 1; leftStart += 2 * currSize)
                {
                    int mid = Math.Min(leftStart + currSize - 1, n - 1);
                    int rightEnd = Math.Min(leftStart + 2 * currSize - 1, n - 1);

                    MergeDescending(arr, temp, leftStart, mid, rightEnd);
                }
            }
        }

        static void MergeDescending(Student[] arr, Student[] temp, int left, int mid, int right)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if (arr[i].CompletedLabs >= arr[j].CompletedLabs)
                {
                    temp[k++] = arr[i++];
                }
                else
                {
                    temp[k++] = arr[j++];
                }
            }

            while (i <= mid)
            {
                temp[k++] = arr[i++];
            }

            while (j <= right)
            {
                temp[k++] = arr[j++];
            }

            for (i = left; i <= right; i++)
            {
                arr[i] = temp[i];
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Student[] originalArray = new Student[]
            {
                new Student("Діхтяренко", "Вячеслав", "Алгоритми", 15),
                new Student("Петров", "Іван", "Алгоритми", 3),
                new Student("Сидорова", "Марія", "Алгоритми", 22),
                new Student("Коваленко", "Олена", "Алгоритми", 8),
                new Student("Ткаченко", "Юлія", "Алгоритми", 15),
                new Student("Шевченко", "Дарина", "Алгоритми", 0)
            };

            Console.WriteLine("=== ПОЧАТКОВИЙ МАСИВ ===");
            PrintArray(originalArray);

            Console.WriteLine("=== РІВЕНЬ 1: Сортування розподіленим підрахунком (за спаданням) ===");
            Student[] arr1 = CopyArray(originalArray);
            CountingSortDescending(arr1);
            PrintArray(arr1);

            Console.WriteLine("=== РІВЕНЬ 2: Порозрядне сортування (за спаданням) ===");
            Student[] arr2 = CopyArray(originalArray);
            RadixSortDescending(arr2);
            PrintArray(arr2);

            Console.WriteLine("=== РІВЕНЬ 3: Сортування висхідним злиттям (за спаданням) ===");
            Student[] arr3 = CopyArray(originalArray);
            BottomUpMergeSortDescending(arr3);
            PrintArray(arr3);
        }
    }
}