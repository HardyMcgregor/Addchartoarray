using System;

class Program
{
    static void Main(string[] args)
    {
        // Bước 1: Khai báo mảng có sẵn 10 phần tử
        int[] arr = new int[10] { 10, 4, 6, 7, 8, 0, 0, 0, 0, 0 };

        Console.WriteLine("Mảng ban đầu:");
        PrintArray(arr);

        // Bước 2: Nhập X là số cần chèn
        Console.Write("Nhập giá trị X cần chèn: ");
        int X = Convert.ToInt32(Console.ReadLine());

        // Bước 3: Nhập vào vị trí index cần chèn
        Console.Write("Nhập vị trí index cần chèn (0-9): ");
        int index = Convert.ToInt32(Console.ReadLine());

        // Bước 4: Kiểm tra điều kiện
        if (index <= 0 || index >= arr.Length - 1)
        {
            Console.WriteLine("Không chèn được phần tử vào mảng!");
        }
        else
        {
            // Bước 5: Dịch các phần tử sang phải để tạo chỗ trống
            for (int i = arr.Length - 1; i > index; i--)
            {
                arr[i] = arr[i - 1];
            }

            // Chèn X vào vị trí index
            arr[index] = X;

            // Bước 6: In mảng sau khi chèn
            Console.WriteLine("Mảng sau khi chèn:");
            PrintArray(arr);
        }
    }

    // Hàm in mảng
    static void PrintArray(int[] arr)
    {
        foreach (int value in arr)
        {
            Console.Write(value + " ");
        }
        Console.WriteLine();
    }
}
