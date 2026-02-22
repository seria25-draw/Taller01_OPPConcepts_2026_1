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
        _year = year;
        _month = month;
        _day = day;

    }
    //propiedades publicas
    public int Year 
    { 
        get => _year;
        set => _year = value;
    }
    public int Month 
    { 
        get => _month;
        set => _month = value;
    }
    public int Day 
    { 
        get => _day;
        set => _day = value;
    }

}


