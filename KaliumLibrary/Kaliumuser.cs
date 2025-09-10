using System;
using System.Collections.Generic;
using System.Linq;

public class Kaliumuser
{
    public string Nombre { get; set; }
    public string IdUsuario { get; set; }
    public List<Libro> LibrosPrestados { get; private set; }

    public Kaliumuser(string nombre, string idUsuario)
    {
        Nombre = nombre;
        IdUsuario = idUsuario;
        LibrosPrestados = new List<Libro>();
    }

    public void RegistrarLibro(Libro libro)
    {
        try
        {
            libro.Prestar();
            LibrosPrestados.Add(libro);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException($"No se puede registrar el libro: {ex.Message}");
        }
    }

    public void DevolverLibro(Libro libro)
    {
        var libroEncontrado = LibrosPrestados.FirstOrDefault(l => l.ISBN == libro.ISBN);

        if (libroEncontrado == null)
            throw new InvalidOperationException("Este libro no esta en tu lista de libros prestados");

        try
        {
            libroEncontrado.Devolver();
            LibrosPrestados.Remove(libroEncontrado);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException($"Error al devolver el libro: {ex.Message}");
        }
    }

    public override string ToString()
    {
        return $"{Nombre} (ID: {IdUsuario}) - Libros prestados: {LibrosPrestados.Count}";
    }
}