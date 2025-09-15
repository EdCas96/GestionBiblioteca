// Archivo: Models/Libro.cs
using GestionBiblioteca.Models;
using System;

namespace GestionBiblioteca.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Año { get; set; }
        public Libro() { }

        public Libro(int id, string titulo, string autor, int año, string genero = "", string isbn = "")
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
            Año = año;
        }

        public override string ToString()
        {
            return $"{Titulo} - {Autor}";
        }
    }
}

