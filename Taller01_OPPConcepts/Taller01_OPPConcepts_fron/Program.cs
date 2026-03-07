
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

    var employee1 = new SalaryEmployee(1010, "Maria", "perez", true, new Date(1990, 5, 15), new Date(2020, 1, 1), 2500000);

    var employee2 = new SalaryEmployee(3010, "Juaqui", "Gonzalez", true, new Date(1990, 5, 15), new Date(2020, 1, 1), 10395876);
    Console.WriteLine(employee1);
    Console.WriteLine(employee2);


}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}

