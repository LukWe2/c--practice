// 1.
class Player
{
    public string name = "";

    public static int playerCount = 0;
}

class Main
{
    static void Main(string[] args)
    {

        // 1.
        Player player1 = new Player();
        player1.name = "Lukas";
        Player.playerCount++;

        Player player2 = new Player();
        player2.name = "Anna";
        Player.playerCount++;

        Player player3 = new Player();
        player3.name = "Peter";
        Player.playerCount++;

        Console.WriteLine($"Player1: {player1.name}, Player 2: {player2.name}, Player 3: {player3.name}");
        Console.WriteLine($"Player Count: {Player.playerCount}");

        // kann nicht auf ein Objekt aufgerufen werden, weil Field static ist und nur einmal pro Klasse existiert für alle Objekte zusammen
        // und nicht für alle Objekte jeweils einzeln wie name
        player1.playerCount++;


        // 2.
        // Property Difficulty ist static und ist für die Klasse insgesamt und nicht pro Objekt wie Username
        // zeigt sich auch weil: können Properties Difficulty und SoundEnabled schon ändern, bevor überhaupt ein Objekt der Klassee GameSettings erstellt wurde
        GameSettings.Difficulty = "Hard"; 
        GameSettings.SoundEnabled = false;

        GameSettings gameSettings01 = new GameSettings();
        gameSettings01.Username = "LukWe";


        // Objekt Initialisierung kann vereinfacht werden direkt mit Object Initializier:
        GameSettings gameSettings02 = new GameSettings
        {
            Username = "Fireball2"
        };
        // richtig:
        GameSettings.Difficulty = "Easy";
        // falsch:
        // gameSettings02.Difficulty = "Hard"; -> Difficulty ist static und gehört zur Klasse und nicht zu jedem Objekt wie Username
        GameSettings.SoundEnabled = true;
    }
}



// 2.
class GameSettings
{
    public string Username { get; set; } = "Guest";

    public static string Difficulty { get; set; } = "Normal";

    public static bool SoundEnabled { get; set; } = true;
}


// 3.
class User
{
    // so nur über Deklaration oder Konstruktor initialisierbar und dann nicht mehr veränderbar
    public string Name { get; };

    // Bei der Deklaration und im Instanzkonstruktor initialisierbar.
    // Keine Zuweisung über einen Object Initializer von außerhalb der Klasse.
    // Nachträglich nur innerhalb der eigenen Klasse direkt veränderbar.
    // Von außen indirekt über öffentliche Methoden der Klasse veränderbar.
    public static int UserCount { get; private set; }

    public User(string name) {
        this.Name = name;

        // statische Property UserCount wird automatisch beim Erstellen eines Objekts hochgezählt,
        // weil der Konstruktor beim Erstellen eines Objekts ausgeführt wird und der Code ausgeführt wird somit
        // UserCount ist statisch und wird nicht für jedes Objekt, sondern für die Klasse angelegt und existiert nur einmal
        // für die Klasse selbst, gilt also für alle Objekte dieser Wert, ein gemeinsamer Wert für alle Objekte
        UserCount++;
    }

    // Nach jedem Erstellen eines Objekts geht UserCount bzw. dessen Backing Field um eins hoch, da
    // der Konstruktor ausgeführt wird und automatisch hochgezählt wird beim Erstellen eines Objekts
    // (Konstruktor wird bei jedem Erstellen eines Objekts der Klasse ausgeführt)
    // Kann UserCount nicht außerhalb der Klasse verändern weil der Setter mit private set privat ist,
    // geht nur innerhalb der eigenen Klasse
}


// 4.
class static MathHelper {
    public static int Add(int a, int b){
        return a + b;
    }

    public static int Multiply(int a, int b){
        return a * b;
    }

    public static double CalculatePercentage(double value, double total){
        return value / total;
    }

    public static bool IsEven(int number){
        return number % 2 != 0 ? true : false;
    }
}


// 5.
class Character
{
    public string Name { get; };

    public int Health { get; private set; } = 100;

    public void TakeDamage(int damage){
        if (Health > 0 && Health < 100){
            this.Health--;
        }
    }

    // weil Methode static ist und somit zu keinem Objekt gehört aber trotzdem die Health eines bestimmten
    // Objekts erhöhen soll muss ein Objekt übergeben werden
    // kann also nicht einfach Character.Heal machen, weil wir nicht Health += amount machen innerhalb der Methode machen können,
    // weil die Property Health zu einer Instanz also Objekt der Klasse ist aber Heal() static ist und auf der Klasse und nicht
    // einem Objekt gecalled wird -> Compiler weiß nicht welche Health Property welches Objekts er erhöhen soll, ohne die übergebene 
    // character Objektinstanz
    public static void Heal(Character character, int amount){
        if (Health > 0 && Health < 100){
            character.Health += amount;
        }
}


// 6.
class GameConstants
{
    public const int MaxPlayers = 8;
    public const int MaxLevel = 100;
    public const string GameName = "Training Simulator";
    public const double Gravity = 9.81;
    public const int DoubleMaxPlayers = MaxPlayers * 2;


}


// 7.
class Vehicle
{
    public readonly int Id;
    public readonly string Name;
    public readonly Datetime CreationTime = DateTime.Now;
    public readonly double MaxSpeed = 120;


    public Vehicle(int Id, string Name) {
        this.Id = Id;
        this.Name = Name;
    }
}