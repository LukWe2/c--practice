// 1.
using System.Numerics;

class Player
{
    public string name = "";

    public static int playerCount = 0;
}

class Program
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
        //player1.playerCount++;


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

        // 3.
        Console.WriteLine(User.UserCount);
        User user01 = new User("Lukas");

        Console.WriteLine(User.UserCount);
        User user02 = new User("Anna");

        Console.WriteLine(User.UserCount);
        User user03 = new User("Peter");

        // Unerlaubt: Privater Setter
        //User.UserCount = 3;


        // 4.
        Console.WriteLine(MathHelper.Add(3, 4));
        Console.WriteLine(MathHelper.Multiply(3, 4));
        Console.WriteLine(MathHelper.CalculatePercentage(3, 4));
        Console.WriteLine(MathHelper.IsEven(5));

        // funktioniert nicht, weil die Klasse MathHelper statisch ist und nicht initialisiert werden kann!
        //MathHelper mathHelper = new MathHelper();



        // 5.
        Character character01 = new Character();
        Console.WriteLine(character01.Name);
        Console.WriteLine(character01.Health);

        character01.TakeDamage(3);
        Console.WriteLine(character01.Health);

        // greifen auf die Instanz-Property Health des Objekts character01 da Heal() eine statische Methode ist über eine Objektreferenz zu, direkt auf die Objektreferenz lässt
        // sich die statische Methode nicht aufrufen
        Character.Heal(character01, 2);
        Console.WriteLine(character01.Health);

        // Zugriff auf Health ohne Objektreferenz geht nicht, da Health eine Instanzproperty ist also zu einem Objekt gehört aber Heal() eine statische Methode ist und zur gesamten Klasse gehört
        // Ungültig: Fehlende Objektreferenz als Argument.
        //Character.Heal(2);


        // 6.
        Console.WriteLine(GameConstants.MaxPlayers);
        Console.WriteLine(GameConstants.MaxLevel);
        Console.WriteLine(GameConstants.MaxPlayers);
        Console.WriteLine(GameConstants.GameName);
        Console.WriteLine(GameConstants.Gravity);
        Console.WriteLine(GameConstants.DoubleMaxPlayers);

        // Ungültig: Eine Konstante nachträglich verändern:
        //GameConstants.MaxPlayers = 10;


        // 7.
        Vehicle vehicle01 = new Vehicle(1, "Vehicle 01", 100);
        Vehicle vehicle02 = new Vehicle(2, "Vehicle 02", 100);
        Vehicle vehicle03 = new Vehicle(3, "Vehicle 03", 100);

        // Ungültig: MaxSpeed ist readonly
        //vehicle01.MaxSpeed = 80;

        // Ungültig: Readonly Field im Object Initializer
        /*
        Vehicle vehicle04 = new Vehicle(4, "Vehicle 04", 100)
        {
            MaxSpeed = 160
        };
        */


        // 8.
        Console.WriteLine(Simulation.InitializationTime);

        Simulation simulation01 = new Simulation();
        Console.WriteLine(simulation01.CreationTime);

        Simulation simulation02 = new Simulation();
        Console.WriteLine(simulation02.CreationTime);

        Simulation simulation03 = new Simulation();
        Console.WriteLine(simulation03.CreationTime);


        // 9.
        Team team = new Team();
        team.Members.Add("Jonas");
        team.Members.Add("Kai");
        team.Members.Add("Lena");

        team.Members.Remove("Kai");

        team.Members.Add("Niklas");

        // nicht erlaubt wegen readonly:
        //team.Members = new List<string>{"Max", "Leopold"};

        team.Administrators.Add("Jonas");
        team.Administrators.Add("Kai");
        team.Administrators.Add("Lena");

        team.Administrators.Remove("Kai");

        team.Administrators.Add("Niklas");

        // Ungültig: Read-only Auto-Property kann keiner neuen Liste zugewiesen werden
        // team.Administrators = new List<string> { "Max", "Leopold" };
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
    public string Name { get; }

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
static class MathHelper 
{
    public static int Add(int a, int b){
        return a + b;
    }

    public static int Multiply(int a, int b){
        return a * b;
    }

    public static double CalculatePercentage(double value, double total){
        return value / total * 100;
    }

    public static bool IsEven(int number){
        return number % 2 == 0;
    }
}


// 5.
class Character 
{
    // init und nicht nur { get; }, weil : "Nur während der Initialisierung setzbar" -> soll während der Initialisierung setzbar sein also mit Object Initializor
    // das geht nur mit get; nicht, da kein Setter vorhanden ist und somit auch nicht beim Initialisieren, würde so nur Deklaration und im Instanzkonstruktor funktionieren
    // und nicht zusätzlich noch über einen Object Initializer wie verlangt
    public string Name { get; init; } = "";

    public int Health { get; private set; } = 100;

    public void TakeDamage(int damage){

        int newHealth = Health - damage;

        if (Health - damage < 0)
        {
            Health = 0;
        }
        else if (Health - damage > 100)
        {
            Health = 100;
        }
        else
        {
            Health = newHealth;
        }

        // oder kürzer:
        // Math.Clamp() ist eine statische Methode, die einen Wert auf einen bestimmten Wertebereich begrenzt
        // Math.Clamp(value, min, max); --> value → Der zu überprüfende Wert. --> min → Der minimal erlaubte Wert. --> max → Der maximal erlaubte Wert.

        // Health = Math.Clamp(Health - damage, 0, 100);
    }

    // weil Methode static ist und somit zu keinem Objekt gehört aber trotzdem die Health eines bestimmten
    // Objekts erhöhen soll muss ein Objekt übergeben werden
    // kann also nicht einfach Character.Heal machen, weil wir nicht Health += amount machen innerhalb der Methode machen können,
    // weil die Property Health zu einer Instanz also Objekt der Klasse ist aber Heal() static ist und auf der Klasse und nicht
    // einem Objekt gecalled wird -> Compiler weiß nicht welche Health Property welches Objekts er erhöhen soll, ohne die übergebene 
    // character Objektinstanz
    public static void Heal(Character character, int amount){
        // Achtung: braucht sowohl in der Bedingung als auch dann beim Zuweisen jetzt eben die Instanz weil Heal() eine statische Methode ist und zur Klasse und zu keinem Objekt gehört

        character.Health = Math.Clamp(character.Health + amount, 0, 100);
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


    // Ungültig: Eine Konstante ohne Initialwert deklarieren
    // A const field requires a value to be provided
    //public const int MaxPlayers;

    // Ungültig: ine Konstante zusätzlich mit static deklarieren
    //public static const int MaxPlayers = 8;

    // Ungültig: Eine Konstante mit DateTime.Now.Year initialisieren -> Wert muss zur Compile Zeit bekannt sein, ist er so nicht
    //public const int CurrentTime = DateTime.Now.Year;
    
    public GameConstants()
    {
        // Ungültig: Eine Konstante über einen Konstruktor initialisieren
        //MaxPlayers = 10;
    }

}


// 7.
class Vehicle
{
    public readonly int Id;
    public readonly string Name;
    // Now ist eine Property, deswegen nicht wie eine Funktion aufgerufen!
    public readonly DateTime CreationTime = DateTime.Now;
    public readonly double MaxSpeed = 120;


    public Vehicle(int id, string name, double maxSpeed) {
        this.Id = id;
        this.Name = name;
        this.MaxSpeed = maxSpeed;
    }

    // Ungültig: Innerhalb einer gewöhnlichen Instanzmethode readonly Field ändern:
    /*
    public void ChangeMaxSpeed(double speed)
    {
        this.MaxSpeed = speed;
    }
    */
}




// 8.
class Simulation
{
    public static readonly DateTime InitializationTime;

    public readonly DateTime CreationTime;

    public readonly static TimeSpan MaxDuration = TimeSpan.FromMinutes(30);

    public Simulation()
        {
            CreationTime = DateTime.Now;

            Console.WriteLine("Normaler Konstruktor wird ausgeführt.");
        }

    static Simulation()
        {
            InitializationTime = DateTime.Now;

            Console.WriteLine("Statischer Konstruktor wird ausgeführt.");
        }
}



// 9.
class Team
{
    public readonly List<string> Members = new List<string>{"Lukas", "Anna", "Peter"};
    // oder noch kürzer: public readonly List<string> Members = new() { "Lukas", "Anna", "Peter" };

    public List<string> Administrators { get; } = new();

    public void AddMember(string name)
        {
            Members.Add(name);
        }

    public void RemoveMember(string name)
    {
        Members.Remove(name);
    }

    public int MemberCount =>
        Members.Count;
}



// 10.
class TrainingSession
{
    // const Field ist implizit also automatisch static, darf nicht zusätzlich static hinschreiben!
    public const int MaxAllowedErrors = 3;

    public static readonly DateTime InitializationTime;

    // Weiß nicht ob es eine Property mit private set; sein soll oder ein private Field!
    public static int SessionCount { get; private set; }

    public static int ActiveSessionCount { get; private set; }

    private readonly int _sessionId;

    public int SessionId
        {
            get => _sessionId;
        }
    
    // "Muss bei der Objektinitialisierung angegeben werden. Darf anschließend nicht mehr verändert werden." 
    // -> init, weil es hier nur in der Objektinitialisierung geht und danach nicht mehr. Mit { get; set; } würde es auch bei der Objektintialisierung gehen aber danach auch noch veränderbar
    public required string Name { get; init; }

    public int ErrorCount { get; private set; } = 0;

    public bool IsActive { get; private set; } = true;

    public bool HasFailed =>
        ErrorCount > MaxAllowedErrors ? true : false;




    static TrainingSession()
        {
            InitializationTime = DateTime.Now;
        }

    public TrainingSession()
        {
            SessionCount++;
            ActiveSessionCount++;

            _sessionId = SessionCount;
        }



    public void RegisterError()
        {
            if (this.IsActive)
            {
                ErrorCount++;
            }
        }

        public void FinishTraining()
        {
            if (!IsActive)
            {
                return;
            }

            IsActive = false;
            ActiveSessionCount--;
        }

    public static void ResetErrors(TrainingSession session)
        {
            if (session.IsActive)
            {
                session.ErrorCount = 0;
            }
        }


    public static bool IsValidErrorCount(int errors)
        {
            if (errors >= 0 && errors <= MaxAllowedErrors)
            {
                return true;
            } else
            {
                return false;
            }
        }
}
