namespace EspacioEmpleado;

public enum Cargos
{
    Auxiliar,
    Administrativo,
    Ingeniero,
    Especialista,
    Investigador
}

public class Empleado
{
    private string? nombre;
    private string? apellido;
    private DateTime nacimiento;
    private char estadoCivil;
    private DateTime ingreso;
    private double sueldoBase;
    private Cargos cargo;

    public string? Nombre { get => nombre; set => nombre = value; }
    public string? Apellido { get => apellido; set => apellido = value; }
    public DateTime Nacimiento { get => nacimiento; set => nacimiento = value; }
    public char EstadoCivil { get => estadoCivil; set => estadoCivil = value; }
    public DateTime Ingreso { get => ingreso; set => ingreso = value; }
    public double SueldoBase { get => sueldoBase; set => sueldoBase = value; }
    public Cargos Cargo { get => cargo; set => cargo = value; }

    public int Antiguedad()
    {
        int antiguedad = DateTime.Now.Year - ingreso.Year;
        return antiguedad;
    }

    public int edad()
    {
        int edad =  DateTime.Now.Year - nacimiento.Year;
        return edad;
    }

    public int falta()
    {
        int jubi = 65;
        int falta = jubi - edad();
        return falta;
    }

    public double Salario()
    {
        double adicional = 0;
        
        if (Antiguedad() <= 20)
        {
            adicional = sueldoBase * (0.01 * Antiguedad());
        }
        else
        {
            adicional = sueldoBase * 0.25;
        }
        
        if (cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)
        {
            adicional = adicional * 1.50; 
        }
        
        if (estadoCivil == 'C' || estadoCivil == 'c')
        {
            adicional = adicional + 150000;
        }
        
        double salarioTotal = sueldoBase + adicional;
        return salarioTotal;
    }
}