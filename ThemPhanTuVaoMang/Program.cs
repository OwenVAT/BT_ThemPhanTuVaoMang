using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemPhanTuVaoMang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size;
            bool checkSize = false;
            do
            {
                Console.Write("Nhap vao kich thuoc mang: ");
                checkSize = int.TryParse(Console.ReadLine(), out size);
            }
            while (checkSize==false);
            int[] a= new int[size];
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write("Nhap vao a[{0}]: ", i);
                a[i] = int.Parse(Console.ReadLine());
            } 
            Console.Write("Nhap vao gia tri can chen: ");
            int x = int.Parse(Console.ReadLine());
            bool checkIndex = false;
            int index;
            do
            {
                Console.Write("Nhap vao vi tri can chen trong mang (lon hon 1 va nho hon " + (size-1) + "): ");
                checkIndex = int.TryParse(Console.ReadLine(),out index);
            }
            while (checkIndex==false);
            int[] b= new int[size+1];
            for (int i=0; i < (index -1); i++) 
            {
                b[i] = a[i];
            }
            b[index-1] = x;
            for (int i = index; i < size+1; i++)
            {
                b[i] = a[i-1];
            }
            Console.WriteLine("Mang da co: ");
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(" " + a[i]);
            }
            Console.WriteLine();
            Console.WriteLine("Mang sau khi chen {0} vao vi tri {1}: ", x, index);
            foreach (int i in b) 
            {  
                Console.Write(" " +  i); 
            }
        }
    }
}
