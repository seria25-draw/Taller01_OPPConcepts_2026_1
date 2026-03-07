using System;
using System.Collections.Generic;
using System.Text;

namespace Taller01_OPPConcepts_Backend;

public abstract class Employee
{
    protected Employee(int id, string firstName, string lastName, bool isActive, Date bornDate, Date hireDate)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        IsActive = isActive;
        BornDate = bornDate;
        HireDate = hireDate;
    }

    // constructores

    //public Employee(int id, string firstName, string lastName, bool isActive, Date bornDate, Date hireDate)forma larga de hacerlo
    //sin ctrl + . para generar el constructor
    //{
    //    Id = id;
    //    FirstName = firstName;
    //    LastName = lastName;
    //    IsActive = isActive;
    //    BornDate = bornDate;
    //    HireDate = hireDate;
    //}



    //propiedades 
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsActive { get; set; }

    public Date BornDate { get; set; } = null!;
    public Date HireDate { get; set; } = null!;

    //metodos => todo lo q represente dinero va tipo decimal, no float ni double

    public override string ToString()
    {
        return $"{Id}\t{FirstName} {LastName}\n\t" +
            $"Value to pay.....: {GetValueToPay(),20:C2}";
    }

    public abstract decimal GetValueToPay();
    
        
    
}
