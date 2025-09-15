// Archivo: Utils/Validaciones.cs
using System;
using System.Text.RegularExpressions;

namespace GestionBiblioteca.Utils
{
    public static class Validaciones
    {
        /// <summary>
        /// Valida si una cadena de email tiene formato correcto
        /// </summary>
        public static bool EsEmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Valida si una cadena contiene solo letras y espacios
        /// </summary>
        public static bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false;

            string pattern = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$";
            return Regex.IsMatch(nombre.Trim(), pattern);
        }

        /// <summary>
        /// Valida si un ISBN tiene formato correcto (10 o 13 dígitos)
        /// </summary>
        public static bool EsISBNValido(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return true; // ISBN es opcional

            // Remover guiones y espacios
            string cleanISBN = isbn.Replace("-", "").Replace(" ", "");

            // Verificar longitud (10 o 13 dígitos)
            if (cleanISBN.Length != 10 && cleanISBN.Length != 13)
                return false;

            // Verificar que sean todos números
            return long.TryParse(cleanISBN, out _);
        }

        /// <summary>
        /// Valida si un número de teléfono tiene formato básico
        /// </summary>
        public static bool EsTelefonoValido(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return true; // Teléfono es opcional

            string cleanPhone = telefono.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            return cleanPhone.Length >= 8 && long.TryParse(cleanPhone, out _);
        }

        /// <summary>
        /// Valida si un año está en rango válido para libros
        /// </summary>
        public static bool EsAñoValido(int año)
        {
            return año >= 1000 && año <= DateTime.Now.Year + 10;
        }

        /// <summary>
        /// Limpia y formatea una cadena removiendo espacios extra
        /// </summary>
        public static string LimpiarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            return texto.Trim().Replace("  ", " ");
        }
    }
}