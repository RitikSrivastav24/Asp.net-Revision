/* 1. SRP -- Single Responsibility Principle
A class should have only one reason to change, meaning that a class should have only one job or responsibility.
This principle is about separating concerns and ensuring that each class has a clear and focused purpose.
Example 

class EmployeeP{
     public void CalculateSalary(){
         // code to calculate salary
     }
     public void SaveEmployeeDetails(){
         // code to save employee details
     }
     public void GenerateReport(){
         // code to generate report
     }
}
This is the bad way to work here a single class is doing multiple jobs which is against the SRP principle. So we can refactor this code to follow the SRP principle.

Example of good way to work here we can create separate classes for each job.
class EmployeeP{
    public void CalculateSalary(){
        // code to calculate salary
    }
class EmployeeRepository{
    public void SaveEmployeeDetails(){3
        // code to save employee details
    }
class ReportGenerator{
    public void GenerateReport(){
        // code to generate report
    }

Here in this example we have created separate classes for each job which is following the SRP principle. Each class has a single responsibility and can be changed independently without affecting other classes.
 */



//*********************************************************************************************************************************************************************************************************************************

/* 2. OCP -- Open/Closed Principle
 * Software entities(classes, models, function, etc...) should be open for extension but closed for modification. This means that the behavior of a class can be extended without modifying its source code. This principle is about designing classes that can be easily extended to accommodate new requirements without changing existing code.
 * In simple words we can add new functionality to a class without changing its existing code.

Example of bad way to work here we have a class that is not following the OCP principle.
 *** Payment System***
 class Payment{
    public void Pay(string type){
        if(type == "UPI"{
           Console.WriteLine("Payment done using UPI");
             }
        else if(type == "Card"){
           Console.WriteLine("Payment done using Card");
             }
        else if(type == "NetBanking"){
            Console.WriteLine("Payment done using NetBanking");
            }
         }
     }
In the above we have to modify existing class to add new payment type which is against the OCP principle. So we can refactor this code to follow the OCP principle.

Better Approach is to create an interface and implement it in different classes for each payment type. This way we can add new payment types without modifying the existing code.
        intergace IPayment{
            void Pay();
        }
        class UpiPayment : IPayment{
            public void Pay(){
                Console.WriteLine("Payment done using UPI");
            }
        }
        class CardPayment : IPayment{
            public void Pay(){
                Console.WriteLine("Payment done using Card");
            }
        }
        class NetBankingPayment : IPayment{
            public void Pay(){
                Console.WriteLine("Payment done using NetBanking");
            }
        }

So this is the better way to write code which is following the OCP principle. We can add new payment types by creating new classes that implement the IPayment interface without modifying the existing code.
 */


// *************************************************************************************************************************************************************************************************************************8

/* 3. LSP -- Liskov Substitution Principle
 */

// If a child class inherits from a parent class, we should be able to use that child class wherever the parent class is expected, without unexpected errors or incorrect behavior.


/* Interface Segregation Principle (ISP)
 Clients shoud not be forced to depend on interfaces they do not use. This principle is about creating small, focused interfaces that are specific 
to the needs of the clients that use them. It encourages developers to create multiple, smaller interfaces rather than a single, large interface 
that contains methods that may not be relevant to all clients.

Imaging if we are developing a software for university printers.
We have three types of printers:
1. Normal Printer – Only prints.
2. Scanner – Only scans.
3. Multifunction Printer – Prints, scans and faxes.
Suppose we create one interface:

Bad design (Violates ISP)

public interface IPrinter{
    void Print();
    void Scan();
    void Fax();

Now our normal printer must implement all three methods.
public class NormalPrinter : IPrinter
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }

    public void Scan()
    {
        throw new NotImplementedException();
    }

    public void Fax()
    {
        throw new NotImplementedException();
    }
}
Our NormalPrinter doesn't support scanning or faxing, but we're forcing it to implement those methods.
This violates ISP.

*** Correct design (Follows ISP) ***
public interface IPrint
{
    void Print();
}

public interface IScan
{
    void Scan();
}

public interface IFax
{
    void Fax();
}

public class NormalPrinter : IPrint
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }
}
public class Scanner : IScan
{
    public void Scan()
    {
        Console.WriteLine("Scanning...");
    }
}

public class MultiFunctionPrinter : IPrint, IScan, IFax
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }

    public void Scan()
    {
        Console.WriteLine("Scanning...");
    }

    public void Fax()
    {
        Console.WriteLine("Sending fax...");
    }
}

*4- Dependency Inversion Principle (DIP)
High-level modules should not depend on low-level modules. Both should depend on abstractions.
In simple words: Instead of directly depending on a specific class, depend on an interface or abstraction.
 */
