// ============================================================
//  TASK MANAGER — Progetto C# di studio
//  Concetti coperti: classi, enum, properties, collections,
//  costruttori, metodi, null handling, string interpolation,
//  switch expression, LINQ base
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskManagerApp
{
    // ── ENUM ─────────────────────────────────────────────────
    // Come in Java, ma in C# si usa spesso con "switch expression"
    enum Priorita
    {
        Bassa,
        Media,
        Alta
    }

    enum StatoTask
    {
        DaFare,
        InCorso,
        Completata
    }

    // ── CLASSE PRINCIPALE ────────────────────────────────────
    // In C# le properties sostituiscono getter/setter Java
    class TaskItem
    {
        // PROPERTIES — equivalente a getXxx/setXxx in Java
        // { get; set; } genera automaticamente getter e setter
        public int Id { get; private set; }
        public string Titolo { get; set; }
        public string Descrizione { get; set; }
        public Priorita Priorita { get; set; }
        public StatoTask Stato { get; private set; }
        public DateTime DataCreazione { get; private set; }

        // Contatore statico — uguale a Java
        private static int _contatore = 0;

        // COSTRUTTORE
        public TaskItem(string titolo, string descrizione, Priorita priorita)
        {
            _contatore++;
            Id = _contatore;
            Titolo = titolo;
            Descrizione = descrizione;
            Priorita = priorita;
            Stato = StatoTask.DaFare;        // valore di default
            DataCreazione = DateTime.Now;
        }

        // METODO — avanza lo stato del task
        public void AvanzaStato()
        {
            // SWITCH EXPRESSION (C# moderno, non esiste in Java base)
            Stato = Stato switch
            {
                StatoTask.DaFare   => StatoTask.InCorso,
                StatoTask.InCorso  => StatoTask.Completata,
                _                  => Stato   // _ è il "default"
            };
        }

        // OVERRIDE di ToString() — come in Java
        public override string ToString()
        {
            // STRING INTERPOLATION con $ — equivalente a String.format() in Java
            return $"[{Id}] {Titolo} | {Priorita} | {Stato} | {DataCreazione:dd/MM/yyyy}";
        }
    }

    // ── CLASSE MANAGER ───────────────────────────────────────
    // Gestisce la lista dei task con operazioni CRUD
    class TaskManager
    {
        // List<T> — identica a Java
        private List<TaskItem> _tasks = new List<TaskItem>();

        public void AggiungiTask(string titolo, string descrizione, Priorita priorita)
        {
            var nuovoTask = new TaskItem(titolo, descrizione, priorita);
            _tasks.Add(nuovoTask);
            Console.WriteLine($"\n✅ Task \"{titolo}\" aggiunta con ID {nuovoTask.Id}");
        }

        public void MostraTutti()
        {
            if (_tasks.Count == 0)
            {
                Console.WriteLine("\nNessuna task presente.");
                return;
            }

            Console.WriteLine("\n── LISTA TASK ──────────────────────────────");
            foreach (var task in _tasks)
            {
                Console.WriteLine(task); // chiama ToString() automaticamente
            }
            Console.WriteLine("────────────────────────────────────────────");
        }

        public void AvanzaStato(int id)
        {
            // LINQ — molto potente in C#, simile agli Stream di Java
            // FirstOrDefault restituisce null se non trova nulla
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            // NULL CHECK moderno in C# con "is null"
            if (task is null)
            {
                Console.WriteLine($"\n❌ Nessuna task con ID {id}");
                return;
            }

            task.AvanzaStato();
            Console.WriteLine($"\n🔄 Task \"{task.Titolo}\" → {task.Stato}");
        }

        public void FiltraPerPriorita(Priorita priorita)
        {
            // LINQ: Where + ToList — come .stream().filter().collect() in Java
            var filtrate = _tasks.Where(t => t.Priorita == priorita).ToList();

            Console.WriteLine($"\n── TASK CON PRIORITÀ {priorita.ToString().ToUpper()} ──");
            if (filtrate.Count == 0)
                Console.WriteLine("Nessuna task trovata.");
            else
                filtrate.ForEach(t => Console.WriteLine(t));
        }

        public void MostraStatistiche()
        {
            Console.WriteLine("\n── STATISTICHE ─────────────────────────────");
            Console.WriteLine($"Totale task:    {_tasks.Count}");
            Console.WriteLine($"Da fare:        {_tasks.Count(t => t.Stato == StatoTask.DaFare)}");
            Console.WriteLine($"In corso:       {_tasks.Count(t => t.Stato == StatoTask.InCorso)}");
            Console.WriteLine($"Completate:     {_tasks.Count(t => t.Stato == StatoTask.Completata)}");
            Console.WriteLine("────────────────────────────────────────────");
        }
    }

    // ── ENTRY POINT ──────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new TaskManager();
            bool esci = false;

            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║      C# TASK MANAGER 📋      ║");
            Console.WriteLine("╚══════════════════════════════╝");

            while (!esci)
            {
                Console.WriteLine("\n1. Aggiungi task");
                Console.WriteLine("2. Mostra tutte le task");
                Console.WriteLine("3. Avanza stato task");
                Console.WriteLine("4. Filtra per priorità");
                Console.WriteLine("5. Statistiche");
                Console.WriteLine("0. Esci");
                Console.Write("\nScelta: ");

                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        Console.Write("Titolo: ");
                        string titolo = Console.ReadLine() ?? "Senza titolo";

                        Console.Write("Descrizione: ");
                        string desc = Console.ReadLine() ?? "";

                        Console.Write("Priorità (0=Bassa, 1=Media, 2=Alta): ");
                        int.TryParse(Console.ReadLine(), out int p);
                        Priorita priorita = (Priorita)Math.Clamp(p, 0, 2);

                        manager.AggiungiTask(titolo, desc, priorita);
                        break;

                    case "2":
                        manager.MostraTutti();
                        break;

                    case "3":
                        Console.Write("ID task da avanzare: ");
                        int.TryParse(Console.ReadLine(), out int id);
                        manager.AvanzaStato(id);
                        break;

                    case "4":
                        Console.Write("Priorità (0=Bassa, 1=Media, 2=Alta): ");
                        int.TryParse(Console.ReadLine(), out int fp);
                        manager.FiltraPerPriorita((Priorita)Math.Clamp(fp, 0, 2));
                        break;

                    case "5":
                        manager.MostraStatistiche();
                        break;

                    case "0":
                        esci = true;
                        Console.WriteLine("\nArrivederci! 👋");
                        break;

                    default:
                        Console.WriteLine("\nScelta non valida.");
                        break;
                }
            }
        }
    }
}
