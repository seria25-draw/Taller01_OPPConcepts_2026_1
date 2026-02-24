namespace Taller01_OPPConcepts_Backend;

public class Date
{   //atributo clase
    private int  _year;
    private int  _month;    
    private int  _day;

    //constructor sin parametros
    public Date() 
    {
        _year = 1900;
        _month = 1;
        _day = 1;
    }
    //constructor con parametros
    public Date(int year, int month, int day)
    {
        Year = year;
        Month = month;
        Day = day;

    }
    //propiedades publicas
    public int Year 
    { 
        get => _year;
        set => _year = ValiderYear(value);
    }
    public int Month 
    { 
        get => _month;
        set => _month = ValiderMonth(value);
    }
    public int Day 
    { 
        get => _day;
        set => _day = ValiderDay( value);
    }

    public override string ToString()
    {
        return $"{Year:0000}/{Month:00}/{Day:00}";
    }

    //metodo privado para validar el año
    private int ValiderYear(int year)
    {
        if (year < 0 || year > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Year must be greathest than 0");
        }
        return year;
    }

    private int ValiderMonth(int month)
    {
        if (month < 1 || month > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12");
        }
        return month;
    }

    private int ValiderDay(int day)
    {
        if (day < 1 )
        {
            throw new ArgumentOutOfRangeException(nameof(day), "Day must be greathest than 0 ");
        }
        if (day == 29 && Month== 2 && IsLeapYear(Year))
        {
            return Day;
        }
        int[] daysInMonth = {31,28,31,30,31,30,31,31,30,31,30,31 };
        if (day > daysInMonth[Month - 1])
        {
            throw new ArgumentOutOfRangeException(nameof(day), $"Day must be between 1 and {daysInMonth[Month - 1]} for month {Month}");
        }

        return day;
    }

    private bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }
}   



