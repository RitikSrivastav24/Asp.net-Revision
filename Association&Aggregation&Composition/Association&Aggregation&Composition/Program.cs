
/* Association
class Student
{
    public string Name = "Ritik";
}

class Teacher
{
    public void Teach(Student student)
    {
        Console.WriteLine($"{student.Name} is Learning");
    }
}

class Program
{
    static void Main()
    {
        Student s1= new Student();
        Teacher t1= new Teacher();
        t1.Teach(s1);
    }
}
*/


//************************************************************************************************************************************************************************************************

// Aggregation
//class Teacher
//{
//    public string Name;
//    public Teacher(string name)
//    {
//        Name = name;
//    }
//}

//class Department
//{
//    public Teacher Teacher;
//    public Department(Teacher teacher)
//    {
//        Teacher = teacher;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Teacher teach = new Teacher("Alok");
//        Department d1 = new Department(teach);
//        Console.WriteLine($"{teach.Name}");

//    }
//}


// **************************************************************************************************************************************************************************************8


class Employee
{
    public string Name { get; set; }
    public Address EmpAddress { get; set; }
    public Employee(string name, string city)
    {
        Name = name;
        EmpAddress = new Address(city);
    }
}
class Address
{
    public string City { get; set; }
    public Address(string city)
    {
        City = city;
    }
}

class Department
{
    public List<Employee> Employees { get; set; }= new List<Employee>();
}

class Program
{
    static void Main()
    {
        Employee emp1= new Employee("Ritik","Delhi");
        Employee emp2= new Employee("Alok", "Lucknow");
        Address add1= new Address("Delhi");
        Address add2= new Address("Noida");
        Department dep= new Department();
        dep.Employees.Add(emp1);
        dep.Employees.Add(emp2);
        Console.WriteLine($"Employee 1: {dep.Employees[0].Name}, Employee 2: {dep.Employees[1].Name}");
    }
}