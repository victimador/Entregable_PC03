using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== CÁLCULO DE SLA (ACUERDOS DE NIVEL DE SERVICIO) ===\n");

        while (true)
        {
            // Solicitar y validar fecha de creación
            DateTime fechaCreacion = PedirFecha("Ingrese la fecha y hora de creación (formato: dd/MM/yyyy HH:mm): ");

            // Solicitar y validar fecha de resolución
            DateTime fechaResolucion = PedirFecha("Ingrese la fecha y hora de resolución (formato: dd/MM/yyyy HH:mm): ");

            // Validar que la resolución sea posterior a la creación
            if (fechaResolucion <= fechaCreacion)
            {
                Console.WriteLine("Error: la fecha de resolución debe ser mayor que la de creación.\n");
                continue; // vuelve a pedir ambas fechas
            }

            // Calcular desglose de horas por día laboral y total
            var desglose = ObtenerDesgloseHoras(fechaCreacion, fechaResolucion);
            double horasTotales = 0;
            foreach (var item in desglose)
                horasTotales += item.Horas;

            // Formatear fechas para mostrar en la salida
            string creacionStr = FormatearFechaHora(fechaCreacion);
            string resolucionStr = FormatearFechaHora(fechaResolucion);

            // Construir desglose de horas por día
            string desgloseStr = ConstruirDesglose(desglose);

            // Mostrar resultados
            Console.WriteLine($"● Creación: {creacionStr}");
            Console.WriteLine($"● Resolución: {resolucionStr}");

            double limite = 8.0;
            if (horasTotales < limite)
            {
                Console.WriteLine($"● Salida: Cumplido (Horas laborales: {desgloseStr} = {horasTotales:F2}h).");
            }
            else
            {
                Console.WriteLine($"● Salida: Incumplido (Horas laborales: {desgloseStr} = {horasTotales:F2}h).");
            }

            Console.WriteLine(); // separador entre consultas
        }
    }

    /// <summary>
    /// Pide al usuario una fecha/hora en formato dd/MM/yyyy HH:mm y la valida.
    /// Repite hasta que se ingrese un valor correcto.
    /// </summary>
    static DateTime PedirFecha(string mensaje)
    {
        DateTime fecha;
        bool esValido;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            esValido = DateTime.TryParseExact(
                entrada,
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out fecha
            );

            if (!esValido)
            {
                Console.WriteLine("Fecha no válida. Use el formato: dd/MM/yyyy HH:mm (ejemplo: 01/06/2026 14:30)\n");
            }
        } while (!esValido);

        return fecha;
    }

    /// <summary>
    /// Obtiene el desglose de horas laborales por día entre dos fechas.
    /// Retorna una lista de tuplas (Fecha, Horas) para cada día laboral con horas > 0.
    /// </summary>
    static List<(DateTime Fecha, double Horas)> ObtenerDesgloseHoras(DateTime inicio, DateTime fin)
    {
        var resultado = new List<(DateTime, double)>();

        // Ajustar horas de inicio y fin al rango laboral (9:00 - 17:00)
        DateTime inicioLaboral = inicio;
        DateTime finLaboral = fin;

        // Ajustar inicio
        if (inicioLaboral.TimeOfDay < new TimeSpan(9, 0, 0))
            inicioLaboral = inicioLaboral.Date.AddHours(9);
        if (inicioLaboral.TimeOfDay > new TimeSpan(17, 0, 0))
        {
            inicioLaboral = inicioLaboral.Date.AddDays(1);
            while (EsFinDeSemana(inicioLaboral))
                inicioLaboral = inicioLaboral.AddDays(1);
            inicioLaboral = inicioLaboral.Date.AddHours(9);
        }

        // Ajustar fin
        if (finLaboral.TimeOfDay < new TimeSpan(9, 0, 0))
        {
            finLaboral = finLaboral.Date.AddDays(-1);
            while (EsFinDeSemana(finLaboral))
                finLaboral = finLaboral.AddDays(-1);
            finLaboral = finLaboral.Date.AddHours(17);
        }
        if (finLaboral.TimeOfDay > new TimeSpan(17, 0, 0))
            finLaboral = finLaboral.Date.AddHours(17);

        if (finLaboral <= inicioLaboral)
            return resultado;

        // Recorrer día por día
        DateTime actual = inicioLaboral;
        while (actual < finLaboral)
        {
            // Saltar fines de semana
            if (EsFinDeSemana(actual))
            {
                actual = actual.Date.AddDays(1);
                while (EsFinDeSemana(actual))
                    actual = actual.AddDays(1);
                actual = actual.Date.AddHours(9);
                continue;
            }

            DateTime finDia = actual.Date.AddHours(17);
            if (finDia > finLaboral)
                finDia = finLaboral;

            if (finDia > actual)
            {
                double horasDia = (finDia - actual).TotalHours;
                resultado.Add((actual.Date, horasDia));
            }

            // Avanzar al siguiente día hábil a las 9:00
            actual = actual.Date.AddDays(1);
            while (EsFinDeSemana(actual))
                actual = actual.AddDays(1);
            actual = actual.Date.AddHours(9);
        }

        return resultado;
    }

    /// <summary>
    /// Construye la cadena de desglose: "3h el martes + 1h el miércoles"
    /// </summary>
    static string ConstruirDesglose(List<(DateTime Fecha, double Horas)> desglose)
    {
        if (desglose.Count == 0)
            return "0h";

        var partes = new List<string>();
        foreach (var item in desglose)
        {
            string nombreDia = ObtenerNombreDia(item.Fecha.DayOfWeek);
            partes.Add($"{item.Horas:F2}h el {nombreDia}");
        }
        return string.Join(" + ", partes);
    }

    /// <summary>
    /// Formatea una fecha/hora para mostrar: "dd/MM/yyyy hh:mm tt (NombreDia)"
    /// </summary>
    static string FormatearFechaHora(DateTime fecha)
    {
        string fechaStr = fecha.ToString("dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
        string nombreDia = ObtenerNombreDia(fecha.DayOfWeek);
        return $"{fechaStr} ({nombreDia})";
    }

    /// <summary>
    /// Devuelve el nombre del día en español.
    /// </summary>
    static string ObtenerNombreDia(DayOfWeek dia)
    {
        switch (dia)
        {
            case DayOfWeek.Monday: return "lunes";
            case DayOfWeek.Tuesday: return "martes";
            case DayOfWeek.Wednesday: return "miércoles";
            case DayOfWeek.Thursday: return "jueves";
            case DayOfWeek.Friday: return "viernes";
            case DayOfWeek.Saturday: return "sábado";
            case DayOfWeek.Sunday: return "domingo";
            default: return dia.ToString();
        }
    }

    /// <summary>
    /// Determina si una fecha cae en fin de semana (sábado o domingo).
    /// </summary>
    static bool EsFinDeSemana(DateTime fecha)
    {
        return fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday;
    }
}