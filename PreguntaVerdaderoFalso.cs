using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace test_pruebas
{
    public class PreguntaVerdaderoFalso : Pregunta
    {
        public bool RespuestaCorrecta { get; set; }

        public override void MostrarPregunta()
        {
            Console.WriteLine(Enunciado);
            Console.Write("Seleccione (V/F): ");
        }

        public override bool EvaluarRespuesta(string respuestaUsuario)
        {
        bool respuesta = respuestaUsuario.Trim().ToUpper() == "V";
        bool esCorrecta = respuesta == RespuestaCorrecta;

        Console.WriteLine(esCorrecta ? "¡Correcto!" : "Incorrecto.");
        Console.WriteLine(Retroalimentacion);
        return esCorrecta;
        }
    }

}