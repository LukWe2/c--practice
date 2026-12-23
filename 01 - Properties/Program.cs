// Allgemein: Jedes Objekt einer Klasse besitzt dieselben Instanz-Properties und seine eigenen dazugehörigen Backing Fields,
// in denen die individuellen Werte des jeweiligen Objekts gespeichert werden.
// Ein Backing Field ist ein gewöhnliches Field, dessen Zugriff über Getter und Setter kontrolliert werden kann.
// Bei einer Auto-Property erstellt der Compiler automatisch das private Backing Field und die definierten Zugriffsmethoden.
// Dies entspricht funktional der manuellen Implementierung eines privaten Fields mit zugehörigem Getter und Setter.

// 1.
class Person
{
    public string Name { get; set; } = ""; // Initialwert ist ein leerer String, da man sonst bei aktivierten Nullable Reference Types
                                           // eine Compilerwarnung erhält, weil Name zunächst null ist.
                                           // Bei Properties vom Typ int ist keine explizite Initialisierung notwendig,
                                           // da int ein Werttyp (Value Type) ist und standardmäßig mit 0 initialisiert wird.

    public int Age { get; set; }
}

// 2.
class Player
{
    // Bei einer Auto-Property wird der Initialwert direkt dem vom Compiler automatisch erzeugten privaten Backing Field zugewiesen, 
    // während bei einer manuellen Property das Backing Field selbst deklariert und initialisiert werden muss.
    public string Username { get; set; } = "Guest";

    public int Level { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}

// 3.
class ScoreManager {
    public int Score {get; private set;}
    /*
    private int _score;

    public int Score
    {
        get
        {
            return _score;
        }
        private set
        {
            _score = value;
        }
    }

    kurz:

    private int _score;

    public int Score
    {
        get => _score;
        private set => _score = value;
    }
    */



    public void AddPoints(int points)
    {
        Score += points;
    }
}

// 4.
class Product
{
    // Read-only Property ist eine Property, die ausschließlich einen Getter besitzt
    // Ihr Wert kann nach der Initialisierung nicht mehr über die Property verändert werden
    public int ProductId { get; }

    public string ProductName { get; }

    // C# erlaubt es, einer Read-only Auto-Property innerhalb des Konstruktors einen Wert zuzuweisen, obwohl sie keinen Setter besitzt
    // Dabei wird direkt das automatisch generierte Backing Field initialisiert
    // 
    // Man kann auch direkt bei der Deklaration einen Initialwert festlegen: public int ProductId { get; } = 100;
    // Der Konstruktor ist sinnvoll, wenn jedes Objekt einen individuellen Wert erhalten soll, mit der Version oben hat ProductId immer den Wert 100,
    // mit einem Konstruktor kann man diesen bei jedem Erstellen eines Objekts der Klasse einzeln setzen.
    // Unterschied zu private set: public int ProductId { get; private set; }:
    // Von außen ausschließlich lesbar ABER innerhalb der Klasse jederzeit veränderbar (readonly Properties anschließend auch innerhalb gewöhnlicher Methoden der Klasse nicht mehr veränderbar)
    public Product(int id, string name)
    {
        ProductId = id;
        ProductName = name;
    }
}

// 5.
class Car
{
// init ist ein spezieller Setter, der eine Zuweisung ausschließlich
// während der Initialisierungsphase eines Objekts erlaubt.
//
// Eine init-Property kann bei der Deklaration, im Konstruktor oder
// über einen Object Initializer initialisiert werden.
//
// Ein Object Initializer ermöglicht es, direkt bei der Objekterstellung
// Properties und zugängliche Fields mit Werten zu belegen.
// Dabei wird zuerst der Konstruktor ausgeführt.
//
// Es müssen nicht alle Properties explizit initialisiert werden,
// sofern diese nicht als required gekennzeichnet sind.
//
// Jedes Objekt besitzt trotzdem alle Instanz-Properties der Klasse.
// Wurde kein Initialwert festgelegt und auch im Konstruktor kein Wert
// zugewiesen, bleibt der Standardwert des jeweiligen Datentyps bestehen
// (z. B. int = 0, bool = false, string = null).
//
// Nach Abschluss der Initialisierung können init-Properties weder von
// außen noch durch gewöhnliche Methoden innerhalb der Klasse neu
// zugewiesen werden. Dies gilt auch dann, wenn ihnen während der
// Initialisierung überhaupt kein Wert explizit zugewiesen wurde.
//
// init bestimmt, wann eine Property gesetzt werden darf.
// required bestimmt, dass eine Property gesetzt werden muss.
    public string Brand { get; init; } = "";

    public string Model { get; init; } = "";

    public int Year {get; init; }
}

// Verwendung innerhalb einer anderen Methode:
// (hier auskommentiert weil bräuchte sonst Main-Methode oder andere Klasse)
/*
Car car = new Car
{
    Brand = "Mercedes",
    Model = "G-Klasse",
    Year = 2018
};
*/

// 6.
class Thermometer
{
    private double _temperature;

    public double Temperature
    {
        get
        {
            return _temperature;
        }

        set
        {
            // value ist ein Schlüsselwort und ist vorher nicht definiert sondern von C# direkt
            _temperature = value;
        }
    }
}

// 7.
class AudioManager
{
    private int _volume;

    public int Volume
    {
        get
        {
            return _volume;
        }

        set
        {
            if (value >= 0 && value <= 100)
            {
                _volume = value;
            } else if (value > 100)
            {
                _volume = 100;
            } else
            {
                _volume = 0;
            }
        }

        /*
        Oder kürzer:

        set
        {
            _volume = Math.Clamp(value, 0, 100);
        }

        oder noch kürzer:

        set => _volume = Math.Clamp(value, 0, 100);
        */
    }
}

// 8.
class Rectangle
{
    public double Width { get; set; }

    public double Height { get; set; }

    // bei dieser Schreibweise nur Getter + hier wird berechnet und zurückgegeben

    // WICHTIG: Eine Read-only Auto-Property { get; } besitzt ein automatisch
    // generiertes, privates readonly Backing Field, in dem der Wert gespeichert wird.
    //
    // Eine Computed Property mit => besitzt dagegen kein automatisch generiertes
    // Backing Field. Der Ausdruck wird bei jedem Zugriff erneut ausgewertet.
    //
    // Der => Operator ist hierbei lediglich eine Kurzschreibweise für einen
    // manuell implementierten Getter mit return und ohne Backing Field.
    public double Area => 
        Width * Height;

    public double Perimeter =>
        2 * Width + 2 * Height;

    // Eigentlich nach Aufgabe die ausführlichere Variante:
    /*
    public double Area
    {
        get
        {
            return Width * Height;
        }
    }

    public double Perimeter
    {
        get
        {
            return 2 * Width + 2 * Height;
        }
    }
    */
}

// 9.
class User
{
    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public int Age { get; set; }


    public string FullName => 
        $"{FirstName} {LastName}";
        // oder: FirstName + " " + LastName;

    public bool IsAdult =>
        Age >= 18;
}

// 10.
class Character
{

    private int _health;

    public string Name { get; init; } = "";

    public int MaxHealth { get; }

    public int Health {

        get
        {
            return _health;
        }
        
        /*
        kürzere Version von:
        private set
        {
            if (value <= 0)
            {
                _health = 0;
            } else if (value >= MaxHealth)
            {
                _health = MaxHealth;
            } else
            {
                _health = value;
            }
        }
        */

        private set { _health = Math.Clamp(value, 0, MaxHealth); }
    }

    public bool IsAlive =>
        // Health > 0 ? true : false;
        Health > 0;

    public double HealthPercentage =>
    // Expliziter Cast zu double notwendig, da Health und MaxHealth beide vom Typ int sind und andernfalls eine Ganzzahldivision
    // durchgeführt wird, bei der die Nachkommastellen abgeschnitten werden
        (double)Health / MaxHealth * 100;


    public void TakeDamage(int damage)
    {
        Health -= damage;
    }

    public void Heal(int amount)
    {
        Health += amount;
    }

    // Konstruktor zur Initialisierung der Objekte der Klasse Character.
    // Da MaxHealth eine Read-only Auto-Property ohne Setter ist, kann ihr Wert nur bei der Deklaration oder innerhalb des Konstruktors festgelegt werden.
    // Ohne explizite Initialisierung würde MaxHealth dauerhaft den Standardwert 0 besitzen.
    // Ohne eine Initialisierung besitzt MaxHealth den Wert 0
    // Achtung: Reihenfolge ist hier besonders wichtig!
    // Setter von Health verwendet bereits MaxHealth: _health = Math.Clamp(value, 0, MaxHealth);, würde man Health zuerst setzen, hätte MaxHealth zu diesem Zeitpunkt noch den Standardwert 0
    public Character(int maxHealth)
    {
        MaxHealth = maxHealth;
        Health = MaxHealth;
    }
}
