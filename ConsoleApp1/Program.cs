Console.Clear();
Console.ForegroundColor=ConsoleColor.Red;
Console.WriteLine("Tap to get the information of worker's salary");
Console.ForegroundColor=ConsoleColor.White;
Console.ReadKey(true);
await Task.Delay(2000);
Console.Clear();
Console.ForegroundColor=ConsoleColor.Blue;
Console.WriteLine("All the salaries are going to be counted with $3 for each hour");
Console.ForegroundColor=ConsoleColor.Red;
Console.WriteLine("\nPlease enter the number of hours the worker has worked");
Console.ForegroundColor=ConsoleColor.White;
await Task.Delay(2000);
try
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.Write("\nTime: ");
    Console.ResetColor();
    var time=Convert.ToDouble(Console.ReadLine());
    var salary=time*3;
    await Task.Delay(2000);
    if (salary<=100)
    {
        Console.WriteLine("Total tax: 0$");
        Console.WriteLine($"Net salary: {salary}$");
    }
    if (salary<=200)
    {
        if(salary>100)
    
            {
                var tax=(salary-100)*5/100;
                var salary2=salary-tax;
                Console.WriteLine($"Gross salary: {salary}$");
                Console.WriteLine($"Total tax: {tax}$");
                Console.WriteLine($"Net salary: {salary2}$");
            } 
    }
    if (salary>200)
    {   
        var tax1=100*5/100;
        var tax2=(salary-200)*9/100;
        var salary3=salary-(tax1+tax2);
        Console.WriteLine($"Gross salary: {salary}$");
        Console.WriteLine($"Total tax: {tax1+tax2}$");
        Console.WriteLine($"Net salary: {salary3}$");
    }
}
catch(FormatException)
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please enter a number");
}
catch(OverflowException)
{
    Console.WriteLine("Invalid input, please enter a right number");
}
catch
{
    Console.WriteLine("Invalid input, please try again");
    Console.ResetColor();
}    
finally
{
    Console.ForegroundColor=ConsoleColor.Blue;
    Console.WriteLine("Thanks for using salary calculator");
    Console.ResetColor();
}
//base of project is done
//"try-catch" added
//"finally" added
//"if" added  