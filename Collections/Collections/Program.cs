/*int[] numbers= [1,2,3, 4, 5];
Console.WriteLine(numbers.Length);

List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
Console.WriteLine(nums.Count);
 Array uses length whereas list uses count
*/


/*  Write a C# program that:
    1. Creates an integer array containing 5 numbers.
    2. Creates a List containing 5 numbers.
    3. Adds one more number to the List.
    4. Prints the total number of elements in both.
    5. Prints all List elements using foreach.


int[] numbers = [1, 2, 3, 4, 5];
List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
nums.Add(6);
Console.WriteLine($"The total elements in the array is : {numbers.Length}");
Console.WriteLine($"The total elements in the list is : {nums.Count}");
foreach(var num in nums)
{
    Console.WriteLine(num);
}

*/

/* Question 2-  Write a C# program that:
1. Creates an integer array containing 5 numbers.
2. Creates a List containing 5 numbers.
3. Adds one more number to the List.
4. Prints the total number of elements in both.
5. Prints all List elements using foreach.


int[] arrayNumbers = { 10, 20, 30, 40, 50 };
List<int> ListNumbers= new List<int> { 10, 20, 30, 40, 50 };
ListNumbers.Add(60);
Console.WriteLine($"Total numbers in arrays: {arrayNumbers.Length}");
Console.WriteLine($"Total numbers in List: {ListNumbers.Count}");

foreach(var num in ListNumbers)
{
    Console.WriteLine(num);
}
*/



// *******************************************************************************************************************
// Dictionary
/* 1. Create a Dictionary<int, string> named employees.
2. Add these records:
   - 3316 → Ritik
   - 3317 → Aman
   - 3318 → Rahul
3. Print the employee name using key 3316.
4. Check whether key 3319 exists using ContainsKey().
5. Use TryGetValue() to search for employee 3319.
6. Print all employees using foreach.

*/
Dictionary<int, string> Employess= new Dictionary<int, string>();
Employess.Add(3316, "Ritik");
Employess.Add(3317, "Aman");
Employess.Add(3318, "Rahul");
Console.WriteLine($"Employee name with key 3316:{Employess[3316]}");
Employess.ContainsKey(3319);

if (Employess.TryGetValue(3319, out string employeeName))
{
    Console.WriteLine($"Employee name with key 3319:{employeeName}");
}
else
{
    Console.WriteLine("Employee with key 3319 does not exist.");
}
    foreach (var emp in Employess)
{
    Console.WriteLine($"EmpliyeeId:{emp.Key}, EmployeeName: {emp.Value}");
}

/*
Employess.TryGetValue(3319, out string employeeName);
It returns a Boolean:
-true → Key exists; value is assigned to employeeName.
- false → Key doesn't exist; employeeName gets the default value (null for string).

*/

Dictionary<int, string> employees = new()
{
    { 101, "Ritik" },
    { 102, "Aman" }
};

if (employees.TryGetValue(103, out string name))
{
    Console.WriteLine(name);
}
else
{
    Console.WriteLine("Not Found");
}

bool result = employees.TryGetValue(999, out string named);

Console.WriteLine(result);
Console.WriteLine(named == null);