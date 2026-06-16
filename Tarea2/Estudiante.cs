using System;

namespace Tarea2
{
    public class Estudiante
    {
        // Atributos privados (Encapsulamiento)
        private string nombre;
        private int edad;
        private double calificacion;

        // Constructor
        public Estudiante(string nombreEstudiante, int edadEstudiante)
        {
            nombre = nombreEstudiante;
            edad = edadEstudiante;
            calificacion = 0.0;
        }

        // Método Público con manejo de excepciones (Exigido en el temario)
        public void AsignarCalificacion(double nuevaCalificacion)
        {
            if (nuevaCalificacion < 0 || nuevaCalificacion > 10)
            {
                throw new ArgumentOutOfRangeException("La calificación debe estar entre 0 y 10.");
            }
            calificacion = nuevaCalificacion;
        }

        // Regresa el texto formateado para la interfaz gráfica
        public string ObtenerInformacion()
        {
            string estado = calificacion >= 6 ? "Aprobado" : "Reprobado";
            return $"Nombre: {nombre}\r\n" +
                   $"Edad: {edad} años\r\n" +
                   $"Calificación: {calificacion}\r\n" +
                   $"Estado: {estado}";
        }
    }
}