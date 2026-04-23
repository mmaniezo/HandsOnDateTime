using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static List<(string descricao, DateTimeOffset dataHora)> agenda
        = new List<(string, DateTimeOffset)>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== AGENDA ===");
            Console.WriteLine("1 - Adicionar");
            Console.WriteLine("2 - Ver HOJE");
            Console.WriteLine("3 - Ver por DATA");
            Console.WriteLine("0 - Sair");

            Console.Write("Escolha: ");
            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Adicionar(); break;
                case 2: VerHoje(); break;
                case 3: VerPorData(); break;
                case 0: return;
            }
        }
    }

    static void Adicionar()
    {
        Console.Write("Descrição: ");
        string desc = Console.ReadLine();

        Console.Write("Data e hora (yyyy-MM-dd HH:mm): ");
        DateTime dt = DateTime.ParseExact(
            Console.ReadLine(),
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture
        );

        Console.Write("Timezone: ");
        string tzId = Console.ReadLine();

        TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

        DateTimeOffset dto = new DateTimeOffset(dt, tz.GetUtcOffset(dt));

        var utc = dto.ToUniversalTime();

        agenda.Add((desc, utc));

        Console.WriteLine("Salvo!");
    }

    static void VerHoje()
    {
        Console.Write("Timezone (Enter = local): ");
        string tzId = Console.ReadLine();

        TimeZoneInfo tz = string.IsNullOrEmpty(tzId)
            ? TimeZoneInfo.Local
            : TimeZoneInfo.FindSystemTimeZoneById(tzId);

        DateTime hoje = TimeZoneInfo
            .ConvertTime(DateTimeOffset.UtcNow, tz)
            .Date;

        Console.WriteLine("\n--- HOJE ---");

        foreach (var item in agenda)
        {
            var local = TimeZoneInfo.ConvertTime(item.dataHora, tz);

            if (local.Date == hoje)
            {
                Console.WriteLine($"{local:yyyy-MM-dd HH:mm} - {item.descricao}");
            }
        }
    }

    static void VerPorData()
    {
        Console.Write("Data (yyyy-MM-dd): ");
        DateTime data = DateTime.ParseExact(
            Console.ReadLine(),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture
        );

        Console.Write("Timezone: ");
        string tzId = Console.ReadLine();

        TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

        Console.WriteLine("\n--- RESULTADO ---");

        foreach (var item in agenda)
        {
            var local = TimeZoneInfo.ConvertTime(item.dataHora, tz);

            if (local.Date == data.Date)
            {
                Console.WriteLine($"{local:yyyy-MM-dd HH:mm} - {item.descricao}");
            }
        }
    }
}