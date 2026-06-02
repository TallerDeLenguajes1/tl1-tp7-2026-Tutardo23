using EspacioEmpleado;

// Creamos el arreglo de 3 posiciones
Empleado[] misEmpleados = new Empleado[3];

// Usamos un for simple para cargar cada empleado
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"\n--- Cargando datos del Empleado {i + 1} ---");
    
    // 1. Instanciamos el empleado
    misEmpleados[i] = new Empleado();

    // 2. Cargamos los datos usando TryParse
    Console.WriteLine("Ingrese el nombre:");
    misEmpleados[i].Nombre = Console.ReadLine();

    Console.WriteLine("Ingrese el estado civil (C para casado, S para soltero):");
    string? textoCivil = Console.ReadLine();
    char civil;
    char.TryParse(textoCivil, out civil);
    misEmpleados[i].EstadoCivil = civil;

    Console.WriteLine("Ingrese el año de nacimiento:");
    string? textoNac = Console.ReadLine();
    int anioNac;
    int.TryParse(textoNac, out anioNac);
    misEmpleados[i].Nacimiento = new DateTime(anioNac, 1, 1);

    Console.WriteLine("Ingrese el año de ingreso a la empresa:");
    string? textoIng = Console.ReadLine();
    int anioIng;
    int.TryParse(textoIng, out anioIng);
    misEmpleados[i].Ingreso = new DateTime(anioIng, 1, 1);

    Console.WriteLine("Ingrese el sueldo base:");
    string? textoSueldo = Console.ReadLine();
    double sueldo;
    double.TryParse(textoSueldo, out sueldo);
    misEmpleados[i].SueldoBase = sueldo;

    // Asignamos un cargo de ejemplo
    misEmpleados[i].Cargo = Cargos.Ingeniero; 
}
int bandera = 0;
int menorFalta = 100; // Cambié 'max' por 'menorFalta' por claridad

for(int k = 0; k < 3; k++)
{
    if (misEmpleados[k].falta() < menorFalta)
    {
        menorFalta = misEmpleados[k].falta();
        bandera = k;
    }
}

// 2.e: Mostrar por pantalla los datos del empleado encontrado
Console.WriteLine("\n--- Empleado más próximo a jubilarse ---");
Console.WriteLine("Nombre:" + misEmpleados[bandera].Nombre);
Console.WriteLine("Antigüedad:" + misEmpleados[bandera].Antiguedad() + "años");
Console.WriteLine("Edad :"+ misEmpleados[bandera].edad()+  "años");
Console.WriteLine("Años faltantes:"+ misEmpleados[bandera].falta()+ "años");
Console.WriteLine("Salario correspondiente:"+ misEmpleados[bandera].Salario());
Console.WriteLine("\n¡Los 3 empleados fueron cargados con éxito!");