/*SRP -- Single Responsibility Principle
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
    public void SaveEmployeeDetails(){
        // code to save employee details
    }
class ReportGenerator{
    public void GenerateReport(){
        // code to generate report
    }

Here in this example we have created separate classes for each job which is following the SRP principle. Each class has a single responsibility and can be changed independently without affecting other classes.
 */

