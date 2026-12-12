// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 12, 7, 25, 3, 18 };
//         int target = 12;

//         int index = -1;

//         for (int i = 0; i < numbers.Length; i++)
//         {
//             if (numbers[i] == target)
//             {
//                 index = i;
//                 break;
//             }
//         }

//         if (index >= 0)
//         {
//             Console.WriteLine($"Число найдено. Индекс: {index}");
//         }
//         else
//         {
//             Console.WriteLine("Число не найдено.");
//         }
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 12, 7, 25, 3, 18 };

//         int index1 = Array.IndexOf(numbers, 25);
//         int index2 = Array.IndexOf(numbers, 100);

//         Console.WriteLine($"Индекс числа 25: {index1}");
//         Console.WriteLine($"Индекс числа 100: {index2}");
//     }
// }

// int[] numbers = { 15, 4, 27, 8, 4, 19 };
// int index1 = Array.IndexOf(numbers, 27);
// int index2 = Array.IndexOf(numbers, 4);
// int index3 = Array.IndexOf(numbers, 100);
// Console.WriteLine($"Индекс числа 25: {index1}");
// Console.WriteLine($"Индекс числа 4: {index2}");
// Console.WriteLine($"Индекс числа 100: {index3}");

// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 31, 8, 42, 17, 3, 23, 12 };

//         Console.WriteLine("Исходный массив:");
//         Console.WriteLine(string.Join(", ", numbers));

//         Array.Reverse(numbers);

//         Console.WriteLine("После сортировки:");
//         Console.WriteLine(string.Join(", ", numbers));
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 31, 8, 42, 17, 3, 23, 12 };
//         int target = 8;

//         Array.Sort(numbers);

//         int left = 0;
//         int right = numbers.Length - 1;
//         int index = -1;

//         while (left <= right)
//         {
//             int mid = left + (right - left) / 2;

//             if (numbers[mid] == target)
//             {
//                 index = mid;
//                 break;
//             }
//             else if (numbers[mid] < target)
//             {
//                 left = mid + 1;
//             }
//             else
//             {
//                 right = mid - 1;
//             }
//         }

//         Console.WriteLine($"Отсортированный массив: {string.Join(", ", numbers)}");

//         if (index >= 0)
//         {
//             Console.WriteLine($"Число найдено. Индекс: {index}");
//         }
//         else
//         {
//             Console.WriteLine("Число не найдено.");
//         }
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 31, 8, 42, 17, 3, 23, 12 };

//         Array.Sort(numbers);

//         int target = 100;

//         int index = Array.BinarySearch(numbers, target);

//         Console.WriteLine($"Массив: {string.Join(", ", numbers)}");

//         if (index >= 0)
//         {
//             Console.WriteLine($"Число найдено. Индекс: {index}");
//         }
//         else
//         {
//             Console.WriteLine("Число не найдено.");
//         }
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         int[] numbers = { 31, 8, 42, 17, 3, 23, 12 };

//         Array.Sort(numbers);

//         Console.WriteLine($"Массив: {string.Join(", ", numbers)}");

//         int target = 12;
//         int index = Array.BinarySearch(numbers, target);
//         Console.WriteLine($"Поиск числа {target}. Индекс: {index}");

//         if (index >= 0)
//         {
//             Console.WriteLine($"Число найдено. Индекс: {index}");
//         }
//         else
//         {
//             Console.WriteLine("Число не найдено.");
//         }
//     }
// }

// Console.WriteLine("Задача А");
// int[] ids = { 103, 107, 101, 112, 105, 109 };
// int target = 105;
// int index = -1;
// for (int i = 0; i < ids.Length; i++){
//     if (ids[i] == target){
//             index = i;
//             break;
//         }
//     }
//     if (index >= 0){
//         Console.WriteLine($"Число найдено. Индекс: {index}");
//     }
//     else{
//         Console.WriteLine("Число не найдено.");
//     }

// Console.WriteLine("Вариант 8");    
// int[] numbers = { 81, 24, 6, 39, 12, 58, 17 };
// int target = 24 ; 
// Console.WriteLine("Исходный массив:");
// Console.WriteLine(string.Join(", ", numbers));
// Array.Sort(numbers);
// Console.WriteLine("Отсортированный массив:");
// Console.WriteLine(string.Join(", ", numbers));

// int left = 0;
// int right = numbers.Length - 1;
// int index = -1;

// while (left <= right){
//     int mid = left + (right - left) / 2;
//     if (numbers[mid] == target){
//         index = mid;
//         break;
//     }
//     else if (numbers[mid] < target){
//         left = mid + 1;
//     }
//     else{
//         right = mid - 1;
//     }
// }
// if (index >= 0){
//     Console.WriteLine($"Индекс найденного числа: {index}");
// }
// else{
//     Console.WriteLine("Число не найдено.");
// }