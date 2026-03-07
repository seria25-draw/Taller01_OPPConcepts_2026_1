using System;
using System.Collections.Generic;
using System.Text;

namespace Taller01_OPPConcepts_Backend;

public class BaseCommisionEmployee : CommisionEmployee
{
    // campos
    private decimal _salary;


    //construtores
    public BaseCommisionEmployee(int id, string firstName, string lastName, bool isActive, Date bornDate, Date hireDate, float commissionPercent, decimal sales, decimal salary) :
        base(id, firstName, lastName, isActive, bornDate, hireDate, commissionPercent, sales)
    {
        Salary = salary;
    }

    //propiedades
    public decimal Salary
    {
        get => _salary;
        set => _salary = validateSalary(value);
    }

    //metodos

    public override decimal GetValueToPay() => base.GetValueToPay() + Salary;

    override public string ToString() =>
        $"{base.ToString()}" +
        $"\n\tSalary base.....: {Salary,20:C2}";


    private decimal validateSalary(decimal salary)
    {
        if (salary < 500000)
        {
            throw new ArgumentException("Salary base must be greater than or equal to $500,000.");
        }
        return salary;
    }
}
