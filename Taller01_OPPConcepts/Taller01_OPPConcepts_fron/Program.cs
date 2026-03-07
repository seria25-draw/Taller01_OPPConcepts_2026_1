
using Taller01_OPPConcepts_Backend;

try
{
    //var date1 = new Date();
    //var date2 = new Date(2026, 2, 28);
    //var date3 = new Date(2012, 11, 30);

    //Console.WriteLine(date1);
    //Console.WriteLine(date2);
    //Console.WriteLine(date3);


    //var t1 = new Time();
    //var t2 = new Time(14);
    //var t3 = new Time(9, 34);
    //var t4 = new Time(19, 45, 56);
    //var t5 = new Time(23, 3, 45, 678);

    //var times = new List<Time> { t1, t2, t3, t4, t5 };

    //foreach (Time time in times)
    //{
    //    Console.WriteLine($"Time: {time}");
    //    Console.WriteLine($"?\tMilliseconds: {time.ToMilliseconds(),15:N0}");
    //    Console.WriteLine($"?\tSeconds     : {time.ToSeconds(),15:N0}");
    //    Console.WriteLine($"?\tMinutes     : {time.ToMinutes(),15:N0}");
    //    Console.WriteLine($"?\tAdd         : {time.Add(t3),15:N0}");
    //    Console.WriteLine($"?\tIs Other day: {time.IsOtherDay(t4)}");
    //    Console.WriteLine();
    //}

    //var t6 = new Time(45, -7, 90, -87);

    var employees = new List<Employee>();
    decimal payroll = 0;
    var employee1 = new SalaryEmployee(1010, "Maria", "perez", true, new Date(1990, 5, 15), new Date(2020, 1, 1), 2500000);
    employees.Add(employee1);
    var employee2 = new SalaryEmployee(3010, "Juaqui", "Gonzalez", true, new Date(1990, 5, 15), new Date(2020, 1, 1), 10395876);
    employees.Add(employee2);
    var employee3 = new HourlyEmployee(2020, "Carlos", "Lopez", true, new Date(1995, 8, 20), new Date(2021, 6, 15), 18000, 95);
    employees.Add(employee3);
    var employee4 = new HourlyEmployee(2020, "Carlos", "Lopez", true, new Date(1995, 8, 20), new Date(2021, 6, 15), 10000, 112);
    employees.Add(employee4);

    var employee5 = new CommisionEmployee(3030, "Ana", "Gomez", true, new Date(1985, 3, 10), new Date(2018, 9, 1), 0.03f, 5000000);
    employees.Add(employee5);
    var employee6 = new CommisionEmployee(4040, "Luis", "Martinez", true, new Date(1988, 12, 5), new Date(2019, 4, 20), 0.10f, 8000000);
    employees.Add(employee6);

    var employee7 = new BaseCommisionEmployee(4040, "Luis", "Martinez", true, new Date(1988, 12, 5), new Date(2019, 4, 20), 0.015f, 25000000, 550000);
    employees.Add(employee7);
    var employee8 = new BaseCommisionEmployee(5050, "Sofia", "Ramirez", true, new Date(1992, 7, 25), new Date(2022, 2, 10), 0.02f, 0, 550000);
    employees.Add(employee8);

    foreach (var employee in employees)
    {
        Console.WriteLine(new string('-', 47));
        Console.WriteLine(employee);
        payroll += employee.GetValueToPay();
    }
    Console.WriteLine(new string('=', 47));
    Console.WriteLine($"Payroll..................: {payroll,20:C2}");


}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}

