// List<string> fruits1 = [];

// fruits1.Add("apple");
// fruits1.Add("banana");
// fruits1.Add("orange");
// // System.Console.WriteLine(fruits1.Count);

// fruits1.Remove("banana");
// // System.Console.WriteLine(fruits1.Contains("apple"));

// // List<string> fruits2 = [];

// // fruits2.Add("apple");
// // fruits2.Add("banana");
// // fruits2.Add("orange");
// // System.Console.WriteLine(fruits2.Count);
// // foreach (string item in fruits2)
// // {
// //     System.Console.WriteLine(item);
// // }
// // fruits2.Remove("banana");
// // System.Console.WriteLine(fruits2.Contains("apple"));
// // fruits2.Clear();
// fruits1.Insert(0, "grape");

// fruits1.RemoveAt(1);

// bool b = fruits1.Count == 0;
// System.Console.WriteLine(b);

// fruits1.Sort();
// fruits1.Reverse();

// List<string> fruits3 = ["abricose", "chary", "limon", "apple"];

// fruits1.AddRange(fruits3);
// int isapple = fruits1.FindIndex(p => p == "apple");

// System.Console.WriteLine(isapple);
// fruits1.RemoveAll(p => p.Length > 5);

// System.Console.WriteLine(fruits1.Count(p => p[0] == 'a'));

// fruits1.Reverse();
// fruits1.Sort();

// foreach (string? item in fruits1) 
// {
//     System.Console.Write($"{item}  ");
// }







// // foreach (string item in fruits1)
// // {
// //     System.Console.WriteLine(item);
// 




//                              Home Tasks \\


//                              Tsak 1 \\

// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// int sum = 0;
// for (int i = 0; i < numbers.Count; i++)
// {
//     sum += numbers[i];
// }
// Console.WriteLine("The sum of all the elements in the list is: " + sum);

//                              Tsak 2 \\

// List<string> words = new List<string>{ "hello", "world", "!" };
// string concat = "";

// foreach (string item in words)
// {
//     concat += item + " ";
// }
// Console.WriteLine("The concatenated string is: " + concat);



//                              Tsak 3 \\

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2020, 10, 1),
//     new DateTime(2022, 8, 15),
//     new DateTime(2021, 4, 28)
// };
// Console.WriteLine("The sorted dates are:");
// foreach (DateTime date in dates)
// {
//     Console.WriteLine(date.ToShortDateString());
// }


//                              Tsak 4 \\


// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// double average = 0;
// double cnt = 0;
// foreach (int item in numbers)
// {
//     average += item;
//     cnt ++ ;
// }
// Console.WriteLine("The average value of all the elements in the list is: " + average/cnt);


//                              Tsak 5 \\


// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// Console.WriteLine("The filtered numbers are:");


// List<int> numbers1 =  numbers.FindAll(p => p % 2 == 0);

// foreach (int item in numbers1)
// {
//     System.Console.WriteLine(item);
// }


//                              Tsak 6 \\


// List<bool> values = [true, true, true];

// bool result = values.All(x => x == true);

// System.Console.WriteLine(result);


//                              Tsak 7 \\

// List<string> items = new List<string>{ "apple", "banana", "cherry" };

// items.Remove("banana");

// Console.WriteLine("List after removal:");
// foreach (var item in items)
// {
//     Console.WriteLine(item);
// }


//                              Tsak 8 \\


// List<string> items = new List<string>{ "apple", "banana", "cherry" };
// bool found = items.Contains("apple");
// Console.WriteLine("Is the element found? " + found);


//                              Tsak 9 \\


// List<int> numbers = new List<int>();

// numbers.Add(1);
// numbers.Add(2);
// numbers.Add(3);
// numbers.Add(4);
// numbers.Add(5);

// Console.WriteLine("All numbers in the list:");
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }


//                              Tsak 10 \\


// List<int> numbers = new List<int>();

// numbers.Add(1);
// numbers.Add(2);
// numbers.Add(3);
// numbers.Add(4);
// numbers.Add(5);
// numbers.Add(6);
// numbers.Add(7);
// numbers.Add(8);
// numbers.Add(9);
// numbers.Add(10);

// Console.WriteLine("All numbers in the list:");
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }