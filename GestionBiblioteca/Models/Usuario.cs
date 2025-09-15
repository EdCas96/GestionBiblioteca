// Archivo: Models/Usuario.cs
using System;
using System.Collections.Generic;

namespace GestionBiblioteca.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int LibrosPrestados { get; set; } // Contador actual
        public int TotalPrestamos { get; set; } // Total histórico para estadísticas

        public Usuario()
        {
            FechaRegistro = DateTime.Now;
            LibrosPrestados = 0;
            TotalPrestamos = 0;
        }

        public Usuario(int id, string nombre, string correo, string telefono = "")
        {
            Id = id;
            Nombre = nombre;
            CorreoElectronico = correo;
            Telefono = telefono;
            FechaRegistro = DateTime.Now;
            LibrosPrestados = 0;
            TotalPrestamos = 0;
        }

        public override string ToString()
        {
            return $"{Nombre} ({CorreoElectronico})";
        }
    }
}
