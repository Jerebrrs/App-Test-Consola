

namespace test_pruebas
{
public class PreguntaSeleccionMultiple : Pregunta
{
    public List<string> Opciones { get; set; } = new List<string>();
    public List<char> RespuestasCorrectas { get; set; } = new List<char>();

    public override void MostrarPregunta()
    {
        Console.WriteLine(Enunciado);
        char letra = 'a';
        foreach (var opcion in Opciones)
        {
            Console.WriteLine($"{letra}. {opcion}");
            letra++;
        }
        Console.Write("Seleccione una o más opciones (ej: a,c): ");
    }

    public override bool EvaluarRespuesta(string respuestaUsuario)
    {
        var respuestas = respuestaUsuario
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(r => r.Trim().ToLower()[0])
            .ToList();

        bool esCorrecta = !RespuestasCorrectas.Except(respuestas).Any() &&
                          !respuestas.Except(RespuestasCorrectas).Any();

        Console.WriteLine(esCorrecta ? "¡Correcto!" : "Incorrecto.");
        Console.WriteLine(Retroalimentacion);
        return esCorrecta;
    }
}

}