using System;
using System.Collections.Generic;
using System.Linq;

public class Biblioteca
{
    public List<Libro> Libros { get; private set; }
    public List<Kaliumuser> Usuarios { get; private set; }

    public Biblioteca()
    {
        Libros = new List<Libro>();
        Usuarios = new List<Kaliumuser>();
        InicializarDatos();
    }

    private void InicializarDatos()
    {
        Libros.Add(new Libro("El Quijote", "Miguel de Cervantes", "978-84-376-0494-7"));
        Libros.Add(new Libro("Cien años de soledad", "Gabriel García Márquez", "978-84-376-0495-4"));
        Libros.Add(new Libro("1984", "George Orwell", "978-84-376-0496-1"));
        Libros.Add(new Libro("El principito", "Antoine de Saint-Exupéry", "978-84-376-0497-8"));
        Libros.Add(new Libro("Orgullo y prejuicio", "Jane Austen", "978-84-376-0498-5"));

        Usuarios.Add(new Kaliumuser("Stefan", "User1"));
    }

    public List<Libro> ObtenerLibrosDisponibles()
    {
        return Libros.Where(libro => libro.Disponibilidad).ToList();
    }

    public List<Libro> ObtenerTodosLosLibros()
    {
        return new List<Libro>(Libros);
    }

    public void AgregarLibro(Libro libro)
    {
        if (Libros.Any(l => l.ISBN == libro.ISBN))
            throw new InvalidOperationException("Ya existe un libro con este ISBN");

        Libros.Add(libro);
    }

    public Kaliumuser ObtenerUsuario(string idUsuario)
    {
        return Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
    }
}