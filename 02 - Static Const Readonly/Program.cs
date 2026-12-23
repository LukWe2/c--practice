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
