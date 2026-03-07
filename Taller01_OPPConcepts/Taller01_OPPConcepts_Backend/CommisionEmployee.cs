using System;
using System.Collections.Generic;
using System.Text;

namespace Taller01_OPPConcepts_Backend;

public class CommisionEmployee : Employee
{
    // campos
    private float _commissionPercent;
    private decimal _sales;


    //construtores

    public CommisionEmployee(int id, string firstName, string lastName, bool isActive, Date bornDate, Date hireDate, float commissionPercent, decimal sales) : base(id, firstName, lastName, isActive, bornDate, hireDate)
    {
        CommissionPercent = commissionPercent;
        Sales = sales;
    }

    //propiedades
    public float CommissionPercent
    {
        get => _commissionPercent;
        set => _commissionPercent = ValidateCommissionPercent(value);
    }
    public decimal Sales
    {
        get => _sales;
        set => _sales = ValidateSales(value);
    }



    //metodos
    public override decimal GetValueToPay() => (decimal) CommissionPercent * Sales;     

    public override string ToString() => base.ToString() + $"\n\t" +
        $"Commission Percent.....: {CommissionPercent,20:P2}\n\t" +
        $"Sales.................: {Sales,20:C2}";

    private float ValidateCommissionPercent(float commissionPercent)
    {
        if (commissionPercent < 0 || commissionPercent > 1)
        {
            throw new ArgumentException("Commission percent must be between 0 and 1.");
        }
        return commissionPercent;
    }
     private decimal ValidateSales(decimal sales)
     {
        if (sales < 0)
        {
            throw new ArgumentException("Sales must be greater than or equal to 0.");
        }
        return sales;
     }
}
