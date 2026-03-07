using System;
using System.Collections.Generic;
using System.Text;

namespace Taller01_OPPConcepts_Backend;

public class HourlyEmployee: Employee
{
    // campos

    private decimal _hourlyValue;
    private float _workingHours;

    //constructor
    public HourlyEmployee(int id, string firstName, string lastName, bool isActive, Date bornDate, Date hireDate, decimal hourlyValue, float workingHours)
        : base(id, firstName, lastName, isActive, bornDate, hireDate)
    {
        HourlyValue = hourlyValue;
        WorkingHours = workingHours;
    }

    //propiedades

    public decimal HourlyValue
    { 
        get => _hourlyValue; 
        set => _hourlyValue = ValidateHourlyValue(value);
    }
    public float WorkingHours
    { 
        get => _workingHours; 
        set => _workingHours = ValidateWorkingHours(value);
    }

    //metodos
    public override decimal GetValueToPay() =>(decimal) WorkingHours * HourlyValue;



    override public string ToString() => base.ToString() + $"\n\t" +
        $"Hourly Value.....: {HourlyValue:C2}\n\t" +
        $"Working Hours....: {WorkingHours:N2}";

    private decimal ValidateHourlyValue(decimal hourlyValue)
    {
        if (hourlyValue < 10000)
        {
            throw new ArgumentException("Hourly value must be greater than or equal to $10,000.");
        }
        return hourlyValue;
    }
     private float ValidateWorkingHours(float workingHours)
    {
        if (workingHours < 0 )
        {
            throw new ArgumentException("Working hours must be between 0");
        }
        return workingHours;
    }
}
