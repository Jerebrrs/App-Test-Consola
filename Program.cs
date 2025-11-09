using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using test_pruebas;

class Program
{
    static void Main(string[] args)
    {
        string rutaArchivo = "/home/kevin/UTN/Programacion-II/test-pruebas/Preguntas.csv";

        if (!File.Exists(rutaArchivo))
        {
            Console.WriteLine($"No se encontró el archivo {rutaArchivo}");
            return;
        }

        List<Pregunta> preguntas = CargarPreguntasDesdeArchivo(rutaArchivo);

    
        int totalPreguntas = new Random().Next(10, 16); 
        int duracionMinutos = 10;

        Console.WriteLine($"Se seleccionarán {totalPreguntas} preguntas aleatorias.");
        Console.WriteLine($"Tenés {duracionMinutos} minutos para completar el test.\n");

     
        var preguntasAleatorias = preguntas
            .OrderBy(x => Guid.NewGuid())
            .Take(totalPreguntas)
            .ToList();

        double puntajeTotal = 0;
        DateTime inicio = DateTime.Now;
        TimeSpan tiempoLimite = TimeSpan.FromMinutes(duracionMinutos);

        foreach (var pregunta in preguntasAleatorias)
        {
            TimeSpan restante = tiempoLimite - (DateTime.Now - inicio);
            if (restante.TotalSeconds <= 0)
            {
                Console.WriteLine("\n⏰ Se acabó el tiempo.");
                break;
            }

            Console.WriteLine($"\nTiempo restante: {restante.Minutes:D2}:{restante.Seconds:D2}");
            Console.WriteLine("----------------------------------------------------");

            pregunta.MostrarPregunta();
            string respuesta = Console.ReadLine() ?? "";

            if (pregunta.EvaluarRespuesta(respuesta))
                puntajeTotal += pregunta.Puntuacion;
        }

        Console.WriteLine($"\nPuntaje final: {puntajeTotal}/{preguntasAleatorias.Count}");
    }

    static List<Pregunta> CargarPreguntasDesdeArchivo(string ruta)
    {
        var lista = new List<Pregunta>();
        var lineas = File.ReadAllLines(ruta).Skip(1); 

        foreach (var linea in lineas)
        {
            var partes = linea.Split(';');

            if (partes.Length < 6) continue;

            string tipo = partes[0].Trim();
            string enunciado = partes[1].Trim();
            string opciones = partes[2].Trim();
            string respuestaCorrecta = partes[3].Trim();
            string retro = partes[4].Trim();
            double puntuacion = double.Parse(partes[5].Trim());

            if (tipo == "VF")
            {
                lista.Add(new PreguntaVerdaderoFalso
                {
                    Enunciado = enunciado,
                    RespuestaCorrecta = respuestaCorrecta.ToUpper() == "V",
                    Retroalimentacion = retro,
                    Puntuacion = puntuacion
                });
            }
            else if (tipo == "SM")
            {
                lista.Add(new PreguntaSeleccionMultiple
                {
                    Enunciado = enunciado,
                    Opciones = opciones.Split('|').ToList(),
                    RespuestasCorrectas = respuestaCorrecta
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(r => r.Trim().ToLower()[0])
                        .ToList(),
                    Retroalimentacion = retro,
                    Puntuacion = puntuacion
                });
            }
        }

        return lista;
    }
}
