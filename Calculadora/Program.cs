using EspacioCalculadora;

Calculadora cal = new Calculadora();
int opcion;
bool esNumero;
do
{
    Console.WriteLine("----Calculadora------");
    Console.WriteLine("Ingrese la operacion a hacer:");
    Console.WriteLine("1:Suma");
    Console.WriteLine("2:Resta");
    Console.WriteLine("3:Dividir");
    Console.WriteLine("4:Multiplicar");
    Console.WriteLine("0:Salir");
    Console.WriteLine("Opcion a seleccionar:");
    string? esTexto = Console.ReadLine();
    esNumero = int.TryParse(esTexto, out opcion);
    if (esNumero)
    {
        if(opcion>= 1 && opcion <= 4)
        {
            Console.WriteLine("Ingrese el primer numero");
            string? primerTexto = Console.ReadLine();
            int primerNumero;
            int.TryParse(primerTexto, out primerNumero);

            Console.WriteLine("Ingrese el Segundo numero");
            string? segundoTexto = Console.ReadLine();
            int segundoNumero;
            int.TryParse(segundoTexto, out segundoNumero);
            cal.Limpiar();

            cal.Suma(primerNumero);

            switch (opcion)
            {
                case 1:
                    cal.Suma(segundoNumero);
                    Console.WriteLine("La suma es:"+ cal.Resultado);
                break;
                case 2:
                    cal.Resta(segundoNumero);
                    Console.WriteLine("La resta es:"+ cal.Resultado);
                break;
                case 3:
                    cal.Dividor(segundoNumero);
                    Console.WriteLine("La division es:"+ cal.Resultado);
                break;
                case 4:
                    cal.Multiplicar(segundoNumero);
                    Console.WriteLine("La multiplicar es:"+ cal.Resultado);
                break;
            }
        }
    }
    
}while(opcion != 0 || esNumero == false);






