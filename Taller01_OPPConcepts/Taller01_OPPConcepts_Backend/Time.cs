
namespace Taller01_OPPConcepts_Backend;

    public class Time
    {
        private int _hour;
        private int _millisecond;
        private int _minute;
        private int _second;
    
    //constructores
    public Time()
    {
        Hour = 0;
        Minute = 0;
        Second = 0;
        Millisecond = 0;
    }
    public Time(int hour)
    {
        Hour = hour;
        Minute = 0;
        Second = 0;
        Millisecond = 0;
    }


    public Time(int hour, int minute)
    {
        Hour = hour;
        Minute = minute;
        Second = 0;
        Millisecond = 0;
    }


    public Time(int hour, int minute, int second)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = 0;
    }

    public Time(int hour, int minute, int second, int millisecond)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
    }

    //propiedades publicas
    public int Hour
    {
        get => _hour;
        set => _hour = ValidHour(value);
    }
    public int Millisecond
    {
        get => _millisecond;
        set => _millisecond = ValidMillisecond(value);
    }
    public int Minute
    {
        get => _minute;
        set => _minute = ValidMinute(value);
    }
    public int Second
    {
        get => _second;
        set => _second = ValidSecond(value);
    }


    //metodos

    public Time Add(Time other)
    {
        int totalMilliseconds = this.ToMilliseconds() + other.ToMilliseconds();

        int millisecondsInOneDay = 24 * 60 * 60 * 1000;
        totalMilliseconds %= millisecondsInOneDay;

        int hour = totalMilliseconds / (60 * 60 * 1000);
        totalMilliseconds %= (60 * 60 * 1000);

        int minute = totalMilliseconds / (60 * 1000);
        totalMilliseconds %= (60 * 1000);

        int second = totalMilliseconds / 1000;
        int millisecond = totalMilliseconds % 1000;

        return new Time(hour, minute, second, millisecond);
    }

    public bool IsOtherDay(Time other)
    {
        int totalMilliseconds = this.ToMilliseconds() + other.ToMilliseconds();
        int millisecondsInOneDay = 24 * 60 * 60 * 1000;

        return totalMilliseconds >= millisecondsInOneDay;
    }

    public int ToMilliseconds()
    {
        try
        {
            return
                (_hour * 60 * 60 * 1000) +
                (_minute * 60 * 1000) +
                (_second * 1000) +
                _millisecond;
        }
        catch
        {
            return 0;
        }
    }

    public int ToMinutes()
    {
        try
        {
            return
                (_hour * 60) +
                _minute;
        }
        catch
        {
            return 0;
        }
    }

    public int ToSeconds()
    {
        try
        {
            return
                (_hour * 60 * 60) +
                (_minute * 60) +
                _second;
        }
        catch
        {
            return 0;
        }
    }

    public override string ToString()
    {
        int displayHour = _hour % 12;
        if (displayHour == 0)
            displayHour = 12;

        string period = _hour < 12 ? "AM" : "PM";

        return $"{displayHour:00}:{_minute:00}:{_second:00}.{_millisecond:000} {period}";
    }


    private int ValidHour(int hour)
    {
        if (hour < 0 || hour > 23)
        {
            throw new Exception($"The hour: {hour}, is not valid.");
        }
        return hour;
    }

    private int ValidMillisecond(int millisecond)
    {
        if (millisecond < 0 || millisecond > 999)
        {
            throw new ArgumentOutOfRangeException(nameof(millisecond), "Millisecond must be between 0 and 999");
        }
        return millisecond;
    }

    private int ValidMinute(int minute)
    {
        if (minute < 0 || minute > 59)
        {
            throw new ArgumentOutOfRangeException(nameof(minute), "Minute must be between 0 and 59");
        }
        return minute;
    }

    private int ValidSecond(int second)
    {
        if (second < 0 || second > 59)
        {
            throw new ArgumentOutOfRangeException(nameof(second), "Second must be between 0 and 59");
        }
        return second;
    }

}

