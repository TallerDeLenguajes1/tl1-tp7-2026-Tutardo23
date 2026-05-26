namespace EspacioCalculadora;

class Calculadora
{
    private double dato = 0;
    public void Suma(double termino)
    {
        dato = dato + termino;
    }
    public void Resta(double termino)
    {
       dato -= termino;
    }
    public void Multiplicar(double termino)
    {
        dato = dato * termino;
    }
    public void Dividor(double termino)
    {
        dato = dato / termino;
    }
    public void Limpiar()
    {
        dato = 0;
    }
    public double Resultado
    {
        get => dato;
    }
}