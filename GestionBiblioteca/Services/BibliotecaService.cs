using System;
using System.Collections.Generic;
using System.Linq;
using GestionBiblioteca.Models;

namespace GestionBiblioteca.Services
{
    public class BibliotecaService
    {
        // ===== DTOs para reportes =====
        public class LibroTop
        {
            public string Titulo { get; set; }
            public int VecesPrestado { get; set; }
        }

        public class UsuarioTop
        {
            public string Nombre { get; set; }
            public int TotalPrestamos { get; set; }
        }

        // ===== Almacenamiento en memoria =====
        private readonly List<Libro> _libros = new();
        private readonly List<Usuario> _usuarios = new();
        private readonly List<Prestamo> _prestamos = new();

        private int _nextLibroId = 1;
        private int _nextUsuarioId = 1;
        private int _nextPrestamoId = 1;

        public BibliotecaService()
        {
            InicializarDatosPrueba();
        }

        // =========================================================
        // ======================= LIBROS ==========================
        // =========================================================

        public IEnumerable<Libro> ObtenerTodosLosLibros() => _libros;

        public bool AgregarLibro(Libro libro)
        {
            if (libro == null) return false;
            if (string.IsNullOrWhiteSpace(libro.Titulo) || string.IsNullOrWhiteSpace(libro.Autor)) return false;

            libro.Id = _nextLibroId++;
            _libros.Add(libro);
            return true;
        }

        public bool ActualizarLibro(Libro libro)
        {
            if (libro == null) return false;
            var existente = _libros.FirstOrDefault(l => l.Id == libro.Id);
            if (existente == null) return false;

            existente.Titulo = libro.Titulo;
            existente.Autor = libro.Autor;
            existente.Año = libro.Año;
            return true;
        }

        public bool EliminarLibro(int id)
        {
            // No permitir eliminar si hay préstamos (activos o históricos)
            if (_prestamos.Any(p => p.LibroId == id)) return false;

            var libro = _libros.FirstOrDefault(l => l.Id == id);
            if (libro == null) return false;

            _libros.Remove(libro);
            return true;
        }

        // =========================================================
        // ====================== USUARIOS =========================
        // =========================================================

        public IEnumerable<Usuario> ObtenerTodosLosUsuarios() => _usuarios;

        public bool AgregarUsuario(Usuario u)
        {
            if (u == null) return false;
            if (string.IsNullOrWhiteSpace(u.Nombre) || string.IsNullOrWhiteSpace(u.CorreoElectronico)) return false;

            u.Id = _nextUsuarioId++;
            _usuarios.Add(u);
            return true;
        }

        public bool ActualizarUsuario(Usuario u)
        {
            if (u == null) return false;
            var existente = _usuarios.FirstOrDefault(x => x.Id == u.Id);
            if (existente == null) return false;

            existente.Nombre = u.Nombre;
            existente.CorreoElectronico = u.CorreoElectronico;
            return true;
        }

        public bool EliminarUsuario(int id)
        {
            // No eliminar si tiene préstamos registrados
            if (_prestamos.Any(p => p.UsuarioId == id)) return false;

            var u = _usuarios.FirstOrDefault(x => x.Id == id);
            if (u == null) return false;

            _usuarios.Remove(u);
            return true;
        }

        // =========================================================
        // ===================== PRÉSTAMOS =========================
        // =========================================================

        public Prestamo Prestar(int libroId, int usuarioId, DateTime? fecha = null)
        {
            // Validaciones básicas
            if (!_libros.Any(l => l.Id == libroId)) throw new InvalidOperationException("Libro no existe.");
            if (!_usuarios.Any(u => u.Id == usuarioId)) throw new InvalidOperationException("Usuario no existe.");

            var prestamo = new Prestamo
            {
                Id = _nextPrestamoId++,
                LibroId = libroId,
                UsuarioId = usuarioId,
                FechaPrestamo = fecha ?? DateTime.Now,
                FechaDevolucion = null
            };

            _prestamos.Add(prestamo);
            return prestamo;
        }

        public bool Devolver(int prestamoId)
        {
            var p = _prestamos.FirstOrDefault(x => x.Id == prestamoId);
            if (p == null || p.FechaDevolucion != null) return false;

            p.FechaDevolucion = DateTime.Now;
            return true;
        }

        public IEnumerable<Prestamo> ObtenerPrestamosActivos() =>
            _prestamos.Where(p => p.FechaDevolucion == null);

        public IEnumerable<Prestamo> ObtenerTodosLosPrestamos() => _prestamos;

        public int ContarPrestamosDeUsuario(int usuarioId) =>
            _prestamos.Count(p => p.UsuarioId == usuarioId);

        // =========================================================
        // ====================== REPORTES =========================
        // =========================================================

        public IEnumerable<LibroTop> ObtenerLibrosMasPrestados(int top = 5)
        {
            var query =
                from p in _prestamos
                group p by p.LibroId into g
                orderby g.Count() descending
                select new LibroTop
                {
                    Titulo = _libros.FirstOrDefault(l => l.Id == g.Key)?.Titulo ?? "Desconocido",
                    VecesPrestado = g.Count()
                };

            return query.Take(top).ToList();
        }

        public IEnumerable<UsuarioTop> ObtenerUsuariosMasActivos(int top = 5)
        {
            var query =
                from p in _prestamos
                group p by p.UsuarioId into g
                orderby g.Count() descending
                select new UsuarioTop
                {
                    Nombre = _usuarios.FirstOrDefault(u => u.Id == g.Key)?.Nombre ?? "Desconocido",
                    TotalPrestamos = g.Count()
                };

            return query.Take(top).ToList();
        }

        // Para el chart de la pestaña Usuarios
        public int ContarUsuariosActivos() =>
            _prestamos.Select(p => p.UsuarioId).Distinct().Count();

        public int ContarUsuariosRegistrados() => _usuarios.Count;

        // =========================================================
        // =================== DATOS DE PRUEBA =====================
        // =========================================================

        private void InicializarDatosPrueba()
        {
            // NOTA: estas altas usan inicializador de objetos
            // public Libro() { }
            AgregarLibro(new Libro { Titulo = "El Gran Gatsby", Autor = "F. Scott Fitzgerald", Año = 1925 });
            AgregarLibro(new Libro { Titulo = "Matar a un Ruiseñor", Autor = "Harper Lee", Año = 1960 });
            AgregarLibro(new Libro { Titulo = "1984", Autor = "George Orwell", Año = 1949 });
            AgregarLibro(new Libro { Titulo = "Orgullo y Prejuicio", Autor = "Jane Austen", Año = 1813 });

            _usuarios.Add(new Usuario { Id = _nextUsuarioId++, Nombre = "Juan Pérez", CorreoElectronico = "juan@example.com" });
            _usuarios.Add(new Usuario { Id = _nextUsuarioId++, Nombre = "María Gómez", CorreoElectronico = "maria@example.com" });
            _usuarios.Add(new Usuario { Id = _nextUsuarioId++, Nombre = "Ana Torres", CorreoElectronico = "ana@example.com" });

            // Préstamos iniciales (para poblar estadísticas)
            Prestar(libroId: 1, usuarioId: 1);
            Prestar(libroId: 1, usuarioId: 2);
            Prestar(libroId: 3, usuarioId: 1);
            Prestar(libroId: 4, usuarioId: 3);

            // Extras para que luzcan los gráficos
            Prestar(libroId: 1, usuarioId: 1);
            Prestar(libroId: 3, usuarioId: 2);
        }
    }
}
