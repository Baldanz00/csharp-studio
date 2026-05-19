# 📘 C# — Guida Rapida per chi viene da Java

## 🔄 Differenze principali Java → C#

| Concetto | Java | C# |
|---|---|---|
| Stampa a console | `System.out.println()` | `Console.WriteLine()` |
| Tipo stringa | `String` | `string` (alias, minuscolo) |
| Tipo booleano | `boolean` | `bool` |
| Cast | `(int) x` | `(int) x` ✅ uguale |
| Null check | `obj == null` | `obj is null` (moderno) |
| Getter/Setter | metodi `getX()` / `setX()` | Properties `{ get; set; }` |
| Main method | `public static void main(String[] args)` | `static void Main(string[] args)` |
| Package | `package com.esempio` | `namespace NomeProgetto` |
| Import | `import java.util.List` | `using System.Collections.Generic` |
| List | `ArrayList<String>` | `List<string>` |
| For-each | `for (String s : lista)` | `foreach (var s in lista)` |
| Ternario | `x > 0 ? "pos" : "neg"` | uguale ✅ |
| Interfaccia | `implements` | `:` |
| Ereditarietà | `extends` | `:` |
| Override | `@Override` | `override` (keyword) |
| Classe astratta | `abstract class` | `abstract class` ✅ uguale |

---

## 🏠 Properties — La grande differenza da Java

```csharp
// JAVA — devi scrivere getter e setter a mano
private String nome;
public String getNome() { return nome; }
public void setNome(String nome) { this.nome = nome; }

// C# — property auto-implementata in una riga
public string Nome { get; set; }

// Property con setter privato (solo la classe può cambiarlo)
public int Id { get; private set; }

// Property con logica personalizzata
private int _eta;
public int Eta
{
    get { return _eta; }
    set { _eta = value > 0 ? value : 0; }  // "value" è il nuovo valore
}
```

---

## 💬 String Interpolation

```csharp
string nome = "Gioia";
int eta = 25;

// Metodo classico (come Java format)
string s1 = string.Format("Ciao {0}, hai {1} anni", nome, eta);

// String interpolation con $ — il modo moderno ✅
string s2 = $"Ciao {nome}, hai {eta} anni";

// Formattazione dentro interpolazione
DateTime oggi = DateTime.Now;
string s3 = $"Oggi è {oggi:dd/MM/yyyy}";
```

---

## 🔀 Switch Expression (C# 8+)

```csharp
// Switch classico — uguale a Java
switch (stato)
{
    case "attivo": Console.WriteLine("Online"); break;
    default:       Console.WriteLine("Offline"); break;
}

// Switch EXPRESSION — moderno, restituisce un valore
string messaggio = stato switch
{
    "attivo"   => "Online",
    "inattivo" => "Offline",
    _          => "Sconosciuto"   // _ è il default
};
```

---

## 📦 LINQ — come gli Stream di Java

```csharp
List<int> numeri = new List<int> { 1, 2, 3, 4, 5, 6 };

// JAVA stream:   numeri.stream().filter(n -> n > 3).collect(...)
// C# LINQ:
var grandi = numeri.Where(n => n > 3).ToList();

// Altri metodi utili
var primo   = numeri.FirstOrDefault(n => n > 3);  // null se non trovato
var somma   = numeri.Sum();
var media   = numeri.Average();
var ordine  = numeri.OrderByDescending(n => n).ToList();
var conta   = numeri.Count(n => n % 2 == 0);      // quanti pari
```

---

## ❓ Null Handling moderno in C#

```csharp
string? nome = null;   // il ? indica che può essere null (nullable)

// Null-coalescing operator ?? — restituisce il valore di destra se null
string risultato = nome ?? "anonimo";

// Null-conditional operator ?. — non lancia NullPointerException
int? lunghezza = nome?.Length;   // null se nome è null, altrimenti la lunghezza

// Null check moderno
if (nome is null) { ... }
if (nome is not null) { ... }
```

---

## 🎯 var — Type Inference

```csharp
// var funziona come in Java (var introdotto in Java 10)
var numero = 42;               // int
var testo  = "ciao";           // string
var lista  = new List<int>();  // List<int>

// Il tipo viene inferito a compile-time — NON è una variabile dinamica
```

---

## 🏗️ Costruttori e this

```csharp
class Persona
{
    public string Nome { get; set; }
    public int Eta { get; set; }

    // Costruttore principale
    public Persona(string nome, int eta)
    {
        Nome = nome;   // in C# non serve "this." a meno di ambiguità
        Eta = eta;
    }

    // Costruttore che richiama l'altro con : this(...)
    public Persona(string nome) : this(nome, 0) { }
}
```

---

## 🔑 Parole chiave importanti

| Keyword | Significato |
|---|---|
| `readonly` | come `final` per i campi in Java |
| `const` | costante a compile-time |
| `static` | uguale a Java |
| `abstract` | uguale a Java |
| `virtual` | il metodo può essere sovrascritto (serve per l'override!) |
| `override` | sovrascrive un metodo virtual/abstract |
| `sealed` | come `final` per le classi in Java |
| `partial` | classe divisa su più file |
| `async/await` | programmazione asincrona |

---

## 📁 Struttura di un file .cs

```csharp
// 1. Using (come import in Java)
using System;
using System.Collections.Generic;

// 2. Namespace (come package in Java)
namespace MioProgetto
{
    // 3. Classe
    class MiaClasse
    {
        // 4. Main (entry point)
        static void Main(string[] args)
        {
            Console.WriteLine("Ciao mondo!");
        }
    }
}
```

---

## 💡 Cose da ricordare al colloquio

1. **C# nasce in Microsoft** come risposta a Java — condividono moltissimo
2. **.NET è il framework** su cui gira C# (come la JVM per Java)
3. **Properties** sono la caratteristica più visibile rispetto a Java
4. **LINQ** è potentissimo per lavorare con collezioni
5. **Visual Studio / VS Code + C# extension** sono gli IDE principali
6. **NuGet** è il package manager (come Maven/Gradle in Java)
