using System;

public class Libro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public string ISBN { get; set; }
    public bool Disponibilidad { get; set; }

    public Libro(string titulo, string autor, string isbn)
    {
        Titulo = titulo;
        Autor = autor;
        ISBN = isbn;
        Disponibilidad = true;
    }

    public void Prestar()
    {
        if (!Disponibilidad)
            throw new InvalidOperationException("El libro no esta disponible para prestamo");

        Disponibilidad = false;
    }

    public void Devolver()
    {
        if (Disponibilidad)
            throw new InvalidOperationException("El libro ya esta disponible en la biblioteca");

        Disponibilidad = true;
    }

    public override string ToString()
    {
        string estado = Disponibilidad ? "Disponible" : "No disponible";
        return $"{Titulo} - {Autor} (ISBN: {ISBN}) - {estado}";
    }
}
