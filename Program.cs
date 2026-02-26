using NLog;


string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

string file = "mario.csv";

// make sure movie file exists
if (!File.Exists(file))
{
    logger.Error("File does not exist: {File}", file);
}
else
{
    // create list of characters
    List<Character> characters = [];

    // read data file
    try
    {
        using StreamReader sr = new(file);
        sr.ReadLine(); // skip header

        while (!sr.EndOfStream)
        {
            string? line = sr.ReadLine();
            if (line is not null)
            {
                Character character = new();
                string[] characterDetails = line.Split(',');

                character.Id = UInt64.Parse(characterDetails[0]);
                character.Name = characterDetails[1] ?? string.Empty;
                character.Description = characterDetails[2] ?? string.Empty;
                character.Species = characterDetails[3] ?? string.Empty;
                character.FirstAppearance = characterDetails[4] ?? string.Empty;
                character.YearCreated = characterDetails[5] ?? string.Empty;

                characters.Add(character);
            }
        }
    }
    catch (Exception ex)
    {
        logger.Error(ex.Message);
    }

    string? choice;

    do
    {
        Console.WriteLine("1) Add Character");
        Console.WriteLine("2) Display All Characters");
        Console.WriteLine("Enter to quit");

        choice = Console.ReadLine();
        logger.Info("User choice: {Choice}", choice);

        if (choice == "1")
        {
            Console.WriteLine("Enter new character name: ");
            string? Name = Console.ReadLine();

            if (!string.IsNullOrEmpty(Name))
            {
                // check for duplicate name
                List<string> LowerCaseNames = characters.ConvertAll(c => c.Name.ToLower());

                if (LowerCaseNames.Contains(Name.ToLower()))
                {
                    logger.Info($"Duplicate name {Name}");
                }
                else
                {
                    // create new character
                    Character character = new();
                    character.Name = Name;

                    // generate id
                    character.Id = characters.Max(c => c.Id) + 1;

                    Console.WriteLine("Enter description:");
                    character.Description = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Enter Species:");
                    character.Species = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Enter First Appearance:");
                    character.FirstAppearance = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Enter Year Created:");
                    character.YearCreated = Console.ReadLine() ?? string.Empty;

                    // append to file
                    using StreamWriter sw = new(file, true);
                    sw.WriteLine($"{character.Id},{character.Name},{character.Description},{character.Species},{character.FirstAppearance},{character.YearCreated}");

                    characters.Add(character);

                    logger.Info($"Character id {character.Id} added");
                }
            }
            else
            {
                logger.Error("You must enter a name");
            }
        }
        else if (choice == "2")
        {
            foreach (Character character in characters)
            {
                Console.WriteLine(character.Display());
            }
        }

    } while (choice == "1" || choice == "2");
}

logger.Info("Program ended");