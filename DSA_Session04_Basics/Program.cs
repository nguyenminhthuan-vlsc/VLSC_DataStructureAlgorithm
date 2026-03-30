using System;
using System.Diagnostics;
// Author: Nguyen Minh Thuan-2500114700
// Bai 1: Loi chao thong minh
// Yeu cau: Nhap ten va MSSV, in ra loi chao
// Code:
// Su dung Console.ReadLine() de gan bien.
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("\n\t ====Bai 1: Loi chao thong minh====");
        Console.Write("Nhap ho ten: ");
        String name = Console.ReadLine()!;
        Console.Write("Nhap MSSV: ");
        String mssv = Console.ReadLine()!;
        Console.WriteLine($"Chao mung sinh vien {name} (MSSV: {mssv} den voi lop CTDL&GT!)");
        //Bai2: May tinh co ban
        Console.WriteLine("\n\t ====Bai 2: May tinh co ban====");
        Console.Write("Nhap so a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Nhap so b: ");
        int b = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Tong: {a + b}");
        Console.WriteLine($"Hieu: {a - b}");
        Console.WriteLine($"Tich: {a * b}");
        if (b != 0)
        {
            Console.WriteLine($"Thuong: {(double)a / b}");
        }else
        {
            Console.WriteLine("Khong the chia cho 0!");
        }
        //Bai 3: Ky thuat Hoan Doi
        Console.WriteLine("\n\t ====Bai 3: Ky thuat Hoan Doi====");
        int x = 5, y = 10;
        Console.WriteLine($"Truoc khi swap: x={x}, y={y}");
        int temp = x; // temp = 5
        x = y;
        y = temp;
        Console.WriteLine($"Sau khi swap: x={x}, y={y}");
    }
}

