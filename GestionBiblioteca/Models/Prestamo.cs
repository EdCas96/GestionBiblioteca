// Archivo: Models/Prestamo.cs
using System;

namespace GestionBiblioteca.Models
{
    public enum EstadoPrestamo
    {
        Activo,
        Devuelto,
        Vencido
    }

    public class Prestamo
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucionEsperada { get; set; }
        public DateTime? FechaDevolucionReal { get; set; }
        public EstadoPrestamo Estado { get; set; }
        public DateTime? FechaDevolucion { get; set; }   // nullable: null = activo

        // Propiedades de navegación para mostrar información
        public string TituloLibro { get; set; }
        public string NombreUsuario { get; set; }

        public Prestamo()
        {
            FechaPrestamo = DateTime.Now;
            FechaDevolucionEsperada = DateTime.Now.AddDays(14); // 2 semanas por defecto
            Estado = EstadoPrestamo.Activo;
        }

        public Prestamo(int id, int libroId, int usuarioId, string tituloLibro = "", string nombreUsuario = "")
        {
            Id = id;
            LibroId = libroId;
            UsuarioId = usuarioId;
            TituloLibro = tituloLibro;
            NombreUsuario = nombreUsuario;
            FechaPrestamo = DateTime.Now;
            FechaDevolucionEsperada = DateTime.Now.AddDays(14);
            Estado = EstadoPrestamo.Activo;
        }

        public bool EstaVencido()
        {
            return DateTime.Now > FechaDevolucionEsperada && Estado == EstadoPrestamo.Activo;
        }

        public int DiasRestantes()
        {
            if (Estado != EstadoPrestamo.Activo)
                return 0;

            return (FechaDevolucionEsperada - DateTime.Now).Days;
        }
    }
}
