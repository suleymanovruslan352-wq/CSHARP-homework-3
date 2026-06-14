using System.Linq;

//1 A

//int[] arr = [1,7,3,5,9,10,34,21,12,8];
//int i = 0;
//foreach (int item in arr)
//{
//    Console.WriteLine($"ELEMENT [{i}]:{item}");
//    i++;
//}
//Console.WriteLine("\n\n");


////===================================================

//int sum = 0;
//foreach (int item in arr)
//{
//    sum = sum + item;
//}

//Console.WriteLine($"SUM: {sum}");

//Console.WriteLine("\n\n");

////===================================================

//int count = 0;
//foreach (int item in arr)
//{
//    count = count + 1;
//}

//Console.WriteLine($"SUM AVERAGE: {sum/count}");

//Console.WriteLine("\n\n");

////===================================================

//int min = arr[0];
//foreach (int item in arr)
//{
//    if (item < min)
//    {
//        min = item;
//    }
//}

//Console.WriteLine($"MIN: {min}");

//Console.WriteLine("\n\n");


////===================================================

//int max = arr[0];
//foreach (int item in arr)
//{
//    if (item > max)
//    {
//        max = item;
//    }
//}

//Console.WriteLine($"MAX: {max}");

//Console.WriteLine("\n\n");


////===================================================


//int odd = 0;
//int even = 0;

//foreach (int item in arr)
//{
//    if (item%2==0) { even++; }
//    else {  odd++; }
//}

//Console.WriteLine($"COUNT OF EVEN: {even}");
//Console.WriteLine($"COUNT OF ODD: {odd}");


//1 B

//int[] arr = [1,7,3,5,9,10,34,21,12,8];
//int i = 0;
//foreach (int item in arr)
//{
//    Console.WriteLine($"ELEMENT [{i}]:{item}");
//    i++;
//}
//Console.WriteLine("\n\n");


////==============================================

//Console.WriteLine($"SUM: { arr.Sum() }");

////==============================================

//Console.WriteLine($"SUM AVERAGE: {arr.Sum() / arr.Length}");

////==============================================

//Console.WriteLine($"MIN: {arr.Min()}");

////==============================================

//Console.WriteLine($"MIN: {arr.Max()}");

////==============================================

//int odd = 0;
//int even = 0;

//foreach (int item in arr)
//{
//    if (item % 2 == 0) { even++; }
//    else { odd++; }
//}

//Console.WriteLine($"COUNT OF EVEN: {even}");
//Console.WriteLine($"COUNT OF ODD: {odd}");



//2 A

//int[] arr = new int[15];
//for (int i = 0; i < 15; i++)
//{
//    Console.WriteLine($"Input number {i + 1}: ");
//    arr[i] = int.Parse(Console.ReadLine());
//}

//Console.WriteLine("\n\n");
//Console.WriteLine("OUTPUT: ");

//foreach (int item in arr)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine("\n\n");


////====================


////for (int i = 0; i < 15; i++)
////{
////    if (arr[i] < 0)
////    {
////        arr[i] = 0;
////    }
////}


////for (int i = 0; i < 15; i++)
////{
////    Console.WriteLine($"Output number {i + 1}: {arr[i]}");

////}



////====================

//int countminus = 0;
//int countplus = 0;
//int countnull = 0;

//foreach (int item in arr)
//{
//    if (item > 0)
//    {
//        countplus++;
//    }
//    else if (item < 0)
//    {
//        countminus++;
//    }
//    else
//    {
//        countnull++;
//    }



//}

//Console.WriteLine($"amount of + numbers: {countplus}");
//Console.WriteLine($"amount of - numbers: {countminus}");
//Console.WriteLine($"amount of null: {countnull}");

////zakommentiruyte proshloe zadaniye tak kak on zamenyaet na nuli otricatelniye cisla

//Console.WriteLine("\n\n");


////========================================

//int index = 0;
//int max = arr[0];
//for (int i = 0; i < 15; i++)
//{
//    if (arr[i] > max)
//    {
//        max = arr[i];
//        index = i;
//    }
//}

//Console.WriteLine($"INDEX OF MAX: {index}");

//Console.WriteLine("\n\n");


//=====================================

//2 B

//int[] arr = new int[15];
//for (int i = 0; i < 15; i++)
//{
//    Console.WriteLine($"Input number {i + 1}: ");
//    arr[i] = int.Parse(Console.ReadLine());
//}


//Console.WriteLine("\n\n");
//Console.WriteLine("OUTPUT: ");


//foreach (int item in arr)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine("\n\n");

////=================================== 


//int positive = arr.Count(x => x > 0);
//int negative = arr.Count(x => x < 0);
//int zero = arr.Count(x => x == 0);
//Console.WriteLine($"ALL  +: {positive}");
//Console.WriteLine($"ALL  -: {negative}");
//Console.WriteLine($"ALL  ZERO: {zero}");


////=================================== 


//int max = arr.Max();
//int maxIndex = Array.IndexOf(arr, max);
//Console.WriteLine($"INDEX OF MAX: {maxIndex}");




//3 A

//int[] arr = new int[10];
//for (int i = 0; i < 10; i++)
//{
//    Console.WriteLine($"Input number {i + 1}: ");
//    arr[i] = int.Parse(Console.ReadLine());
//}

//Console.WriteLine("\n\n");
//Console.WriteLine("OUTPUT: ");

//foreach (int item in arr)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine("\n\n");

//Console.WriteLine($"OUTPUT FIRST ELEMENT: {arr[0]}");

//Console.WriteLine("\n\n");


//int temp = 0;
//int index = 0;

//for (int i = 9; i > 4; i--)
//{
//    temp = arr[i];
//    arr[i] = arr[index];
//    arr[index] = temp;
//    index++;
//}

//Console.WriteLine("\n\nREVERSED:\n\n");

//foreach (int item in arr)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine("\n\n");

//Console.WriteLine($"OUTPUT FIRST ELEMENT AFTER REVERSED: {arr[0]}");




//3 B

//int[] arr = new int[10];
//for (int i = 0; i < 10; i++)
//{
//    Console.WriteLine($"Input number {i + 1}: ");
//    arr[i] = int.Parse(Console.ReadLine());
//}

//Console.WriteLine("\n\n");
//Console.WriteLine("OUTPUT: ");

//foreach (int item in arr)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine("\n\n");

//Console.WriteLine($"OUTPUT FIRST ELEMENT: {arr[0]}");

//Console.WriteLine("\n\n");


//Array.Reverse(arr);

//Console.WriteLine("\n\nREVERSED:\n\n");

//foreach (int item in arr)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine("\n\n");

//Console.WriteLine($"OUTPUT FIRST ELEMENT AFTER REVERSED: {arr[0]}");