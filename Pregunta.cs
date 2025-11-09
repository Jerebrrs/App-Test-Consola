using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace test_pruebas
{
    public abstract class Pregunta
    {
        public int Id { get; set; }
        public string? Enunciado { get; set; }
        public string? Retroalimentacion { get; set; }
        public double Puntuacion { get; set; }

        public abstract bool EvaluarRespuesta(string respuestaUsuario);

        public abstract void MostrarPregunta();
    }

        
}