using System;

public class Libro
{
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public string Anio { get; set; }

    public Libro(string nombre, string autor, string anio)
    {
        Nombre = nombre;
        Autor = autor;
        Anio = anio;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre del libro: {Nombre}");
        Console.WriteLine($"Autor: {Autor}");
        Console.WriteLine($"Año: {Anio}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Libro miLibro = new Libro("Mi Año en Oxford", "Julia Whelan", "2018");
        miLibro.MostrarInformacion();
    }
}
