# 🎯 C# Studio — Preparazione Colloquio

## Struttura della cartella

```
csharp-studio/
├── progetto/
│   └── TaskManager.cs      ← il progetto da mostrare al colloquio
└── teoria/
    └── CSharp_CheatSheet.md ← ripasso rapido Java → C#
```

---

## 🚀 Come eseguire il progetto

### Opzione 1 — .NET SDK (consigliato)
```bash
# Installa .NET SDK da https://dotnet.microsoft.com/download
dotnet new console -n TaskManagerApp
# Sostituisci il contenuto di Program.cs con TaskManager.cs
dotnet run
```

### Opzione 2 — Online (zero installazione)
Vai su **https://dotnetfiddle.net** e incolla il codice di `TaskManager.cs` → clicca Run

---

## 📚 Piano di studio (ordine consigliato)

1. **Leggi `CSharp_CheatSheet.md`** — 20 minuti, mappa tutto quello che già sai da Java
2. **Leggi `TaskManager.cs`** — analizza i commenti riga per riga
3. **Eseguilo online** su dotnetfiddle.net per vedere che funziona
4. **Prova a modificarlo** — es. aggiungi un campo "scadenza" (DateTime)

---

## 💬 Come presentarlo al colloquio

> *"Ho un background in Java con cui ho studiato OOP e realizzato alcuni progetti universitari.
> Per prepararmi a lavorare con C# ho creato questo Task Manager da console, che mi ha permesso
> di confrontare direttamente la sintassi: le Properties al posto di getter/setter, LINQ al posto
> degli Stream, il switch expression moderno. La logica OOP è la stessa — classi, incapsulamento,
> ereditarietà — solo la sintassi cambia."*

---

## 🔑 Concetti chiave da sapere spiegare

- **Properties** `{ get; set; }` vs getter/setter Java
- **LINQ** `Where`, `FirstOrDefault`, `Count` — come gli Stream
- **String interpolation** `$"testo {variabile}"`
- **Switch expression** con `=>`
- **var** per type inference
- **namespace** vs package
