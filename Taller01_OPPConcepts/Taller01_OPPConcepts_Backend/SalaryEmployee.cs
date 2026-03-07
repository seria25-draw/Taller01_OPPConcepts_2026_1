using System;
using System.Collections.Generic;
using System.Text;

namespace Taller01_OPPConcepts_Backend;

public class SalaryEmployee : Employee
{
    // campos

    private decimal _salary;

    //constructores


    public SalaryEmployee(int id, string firstName, string lastName, bool isActive, Date bornDate, Date hireDate, Decimal salary) : 
        base(id, firstName, lastName, isActive, bornDate, hireDate)
    {
        Salary = salary;
    }


    //propiedades
    public decimal Salary 
    { 
        get => _salary;
        set => _salary = ValidateSalary(value); 
    }

    //metodos

    public override decimal GetValueToPay() => Salary;

    public override string ToString() => base.ToString();


    private decimal ValidateSalary(decimal salary)
    {
        if (salary < 2000000)
        {
            throw new ArgumentException("Salary must be greater than or equal to $2,000,000.");
        }
        return salary;
    }
}
