using System;

public class Vehiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Anio { get; set; }

    public Vehiculo(string marca, string modelo, int anio)
    {
        Marca = marca;
        Modelo = modelo;
        Anio = anio;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Vehiculo miCarro = new Vehiculo("Toyota", "Corolla", 2020);
        miCarro.MostrarInformacion();
    }
}