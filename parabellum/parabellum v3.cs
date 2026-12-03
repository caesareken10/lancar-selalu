using System;
using System.IO;

class ProgramParabellum
{
    const int ScreenWidth = 80;
    const int ScreenHeight = 30;
    const int TopHeight = 20;        
    const int DividerHeight = 1;     
    const int BottomHeight = 9;      
    const int SpriteRows = 8;
    const string SaveFile = "userprogress.csv";
    const string EncountersList = "encounters.txt";
    
    const int PlayerStartHp = 20;
    const int MinNameLength = 3;
    const int MaxNameLength = 12;
    const int EncountersToBoss = 6;
    const int ChoicesPerRound = 3;
    const int BossHp = 50;
    const int PostCombatHeal = 8;
    const int GuardBlockPercent = 75;
    const int StartEnergy = 1;
    const int ClassWarrior = 1;
    const int ClassMage = 2;
    const int ItemPotion = 0;
    const int ItemBomb = 1;
    const int ItemPact = 2;
    const int ItemDie = 3;
    const int ItemCount = 4;
    static string playerName = "";
    static int playerClass = ClassWarrior;
    static int playerMaxHp = PlayerStartHp;
    static int playerHp = PlayerStartHp;
    static int damageBonus = 0;
    
    static int[] inventory = new int[ItemCount];

    static int encountersDone = 0;
    static int totalTurns = 0;
    static string enemyName = "";
    static int enemyHp = 0;
    static int enemyMaxHp = 0;
    static int enemyKind = 0;
    static int patternStep = 0;
    static int turn = 1;
    static int energy = StartEnergy;
    static int movesUsed = 0;
    static int nextMultiplier = 1;
    static int flatReduce = 0;
    static int flatReduceTurns = 0;
    static bool guarding = false;
    static int enemyWeaken = 0;
    static int poisonTicks = 0;
    static int poisonDamage = 0;
    static bool pactArmed = false;
    static bool pactDoomed = false;
    static int fightDamage = 0;
    static string[] runLogName = new string[EncountersToBoss + 1];
    static int[] runLogDamage = new int[EncountersToBoss + 1];
    static int runLogCount = 0;
    
    const int MaxPool = 30;
    static string[] encName = new string[MaxPool];
    static string[] encDesc = new string[MaxPool];
    static int[] encHp = new int[MaxPool];
    static int[] encSprite = new int[MaxPool];
    static int[] encMaxHp = new int[MaxPool];
    static int[] encDmg = new int[MaxPool];
    static int[] encType = new int[MaxPool];
    static int[] encDrop = new int[MaxPool];
    static bool[] encUsed = new bool[MaxPool];
    static int poolCount = 0;

    // ============================================
    // SPRITES & ASCII ART 
    // ============================================
    static string[][] sprites =
    {
        new string[] {
            @"    ,   ,",
            @"   /|\_/|\",
            @"  / (o o) \",
            @" |   \_/   |",
            @"  \  /|\  /",
            @"   \/ | \/",
            @"     / \",
            @"    d   b" },
        new string[] {
            @"      .-.",
            @"     (o.o)    |",
            @"      |=|     |",
            @"    __|=|__   |",
            @"   /  |=|  \  |",
            @"  /_/ |=| \_\ +",
            @"      / \",
            @"     /   \" },
        new string[] {
            @"    /\   /\",
            @"   /  \_/  \",
            @"  /  (o o)  \",
            @" /__ /|||\ __\",
            @"   // ||| \\",
            @"  //  |||  \\",
            @" //   / \   \\",
            @"/    /   \    \" },
        new string[] {
            @"     ___",
            @"    /___\",
            @"   | o o |",
            @"   |  _  |",
            @"  /|_____|\",
            @" / |  $  | \",
            @"/  |_____|  \",
            @"   /|   |\" },
        new string[] {
            @"    /\_/\",
            @"   / o o \____",
            @"  (  =^=      \",
            @"   \ ______    )",
            @"   / /    \ \_/",
            @"  / /      \ \",
            @" / /        \ \",
            @"(_/          \_)" },
        new string[] {
            @"     _______",
            @"    /       \",
            @"   |  O   O  |",
            @"   |    ^    |",
            @"  /|  \___/  |\",
            @" /_|_________|_\",
            @"   |  |   |  |",
            @"  _|__|   |__|_" },
        new string[] {
            @"      .---.",
            @"     / o o \",
            @"    |   O   |",
            @"    |  ___  |",
            @"   /|       |\",
            @"  / |       | \",
            @" ~  ~~     ~~  ~",
            @"  ~    ~~~    ~" },
        new string[] {
            @"    _________",
            @"   |  _   _  |",
            @"   | (_) (_) |",
            @"   |_________|",
            @"  _|  |   |  |_",
            @" |_|  |___|  |_|",
            @"   |  |   |  |",
            @"   |__|   |__|" },
        new string[] {
            @"   |\_     _/|",
            @"   |  \_ _/  |",
            @"   \  (X X)  /",
            @"    | \___/ |",
            @"  __|/|||||\|__",
            @" /  |/ ||| \|  \",
            @"/___/  |||  \___\",
            @"      /___\" },
        new string[] {
            @"      .---.",
            @"     /     \",
            @"    |  ^ ^  |",
            @"     \  v  /",
            @"    /|`---'|\",
            @"   / |     | \",
            @"  /__|_____|__\",
            @" /   |     |   \"},
        new string[] {
            @"      .---.",
            @"     /     \",
            @"    |  - -  |",
            @"     \ ___ /",
            @"   __/|   |\__",
            @"  /   | $ |   \",
            @" /____|___|____\",
            @"/_____|___|_____\"},
        new string[] {
            @"        *",
            @"       /|\",
            @"      / | \",
            @"    _/__|__\_",
            @"   |  .-*-.  |",
            @"   |__|___|__|",
            @"   /_________\",
            @"  /___________\",}
    };

    static string[] skullArt =
    {
        @"     _______",
        @"    /       \",
        @"   |  O   O  |",
        @"   |    ^    |",
        @"    \  |||  /",
        @"     |_____|"
    };

    static string[] warriorFrame =
    {
        @"     \  |  /",
        @"   -- (   ) --",
        @"     /  |  \",
        @"  ______|______",
        @"        o  /",
        @"       /|\/",
        @"       / \",
        @"  _____/_\______"
    };

    static string[] mageFrame =
    {
        @"   *    .   *     .",
        @" .    *   .    *",
        @"      /\   *",
        @"     /  \",
        @"    ( oo )  /",
        @"    /|  |\ /",
        @"   / |__|/*",
        @"      /\"
    };


    static string[] warriorName = { "", "Slash", "Overpowering Blow", "Roar", "Raise Shield", "Executioner's Stance" };
    static int[] warriorCost = { 0, 0, 2, 1, 1, 4 };
    static int SlashDamage = 4;
    static int OverpowerDamage = 10;
    static int ExecutionerDamage = 20;
    static int RoarMultiplier = 2;
    static int ShieldReduce = 2;
    static int ShieldTurns = 3;
    static string[] spellName = { "Fireball", "Poison Spray", "Warding Call", "Frostbite", "Arcane Tempest" };
    static string[] spellIncantation = {
        "Ignis Sphaera",
        "Maledictio Tabi",
        "Praesidium Sanguinis",
        "Gelidus Rigor",
        "Lux Et Umbra In Chaos"
    };
    static int FireballDamage = 5;
    static int FrostbiteDamage = 4;
    static int FrostbiteWeaken = 3;
    static int WardReduce = 3;
    static int WardTurns = 2;
    static int PoisonStartDamage = 3;
    static int PoisonTicks = 3;
    static int TempestDamage = 26;
    static int TempestUnlockMoves = 4;
    static int TempestBacklash = 5;
    static int PotionHeal = 8;
    static int BombDamage = 6;
    static int PactMultiplier = 5;
    static int DieSides = 6;
    static int DieBackfire = 4;
    const int EnemyKinds = 9;
    const int PatternLength = 4;

    static string[,] enemyPattern = new string[EnemyKinds, PatternLength] {
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" },
        { "Slash", "Slash", "Slash", "Slash" }
    };
    static string[][] encounterDialogue = new string[][] {
        new string[] { "Smith: Traveler! That blade of yours is duller than a butter knife. Let me fix that.", "He works the whetstone for a while. The edge sings. You feel sharper already." },
        new string[] { "Healer: Rest, child. The road is cruel to those who walk it alone.", "Warm light settles over you. Your wounds ease and your spirit steadies." },
        new string[] { "Knight: Forty winters I fought. Let me teach you what the bards forget.", "He drills you until your arms ache. You leave tougher and wiser." },
        new string[] { "Merchant: Friend! Take a sample, on the house, no strings attached!", "You taste something sweet. Too late, you notice his smile has no warmth." },
        new string[] { "Beggar: Spare a coin for a cursed man?", "You shake him off, but his fingers leave a cold mark on your weapon arm." },
        new string[] { "A bone die rests in the shrine, carved with strange symbols.", "Something whispers that the gods love a gambler. You pocket the die." },
        new string[] { "Goblin: Shiny! Shiny! Give shiny to Grik!", "The goblin lunges from the bushes!" },
        new string[] { "An empty helmet turns toward you. The bones inside rattle to life.", "Bone Soldier: ...defend... the... kingdom..." },
        new string[] { "Something drops from above and skitters across your boots.", "Eight eyes catch the light. The spider hisses." },
        new string[] { "Bandit: Your coin or your life. Mostly the coin.", "He draws a notched blade and grins." },
        new string[] { "A low growl rolls through the trees.", "The dire wolf bares its teeth and circles you." },
        new string[] { "The troll roars and shakes dust from the cave ceiling.", "Troll: Little human make good snack!" },
        new string[] { "The cold deepens. A pale shape drifts out of the mist.", "Wraith: Join us... join us..." },
        new string[] { "The golem's eyes flare with amber light. It rises with a grinding groan.", "Stone Golem: INTRUDER. DESTROY." }
    };

    static string[] bossIntro = {
        "The gates of the Black Keep groan open. Torches flare along a hall of bones.",
        "Warlord Malachar: So the little hero finally arrives. I have waited long.",
        "Malachar: Parabellum, they say. Prepare for war. Then prepare to die!"
    };

    static string[] warriorEndingLines = {
        "Malachar crashes to the ground. The keep falls silent.",
        "You plant your blade in the stone and raise your fist to the dawn.",
        "The war is over.",
        "But the songs of the warrior who prepared for it will last forever."
    };

    static string[] mageEndingLines = {
        "The last of the arcane storm fades. Malachar is only ash on the wind.",
        "Your voice still echoes in the chamber, every word perfectly spoken.",
        "The war is over. Scholars will study your incantations for a hundred years."
    };

    static string[] tutorialRun = {
        "Survive 6 encounters, then face the final boss.",
        "Each round you are shown 3 paths. Pick one.",
        "Read the descriptions: judge the outcome of your choice yourself!",
        "Paths can be fights, kind strangers, traps or strange items.",
        "An encounter never repeats within one run.",
        "You start with 20 HP. Death is PERMANENT: you restart from zero."
    };

    static string[] tutorialWarrior = {
        "You gain 1 energy at the end of every turn (you start with 1).",
        "Stronger moves cost more energy. Slash is free.",
        "[1] Slash - Basic strike, 4 dmg",
        "[2] Overpowering Blow - Strong strike, 10 dmg",
        "[3] Roar - Next attack damage x2",
        "[4] Raise Shield - Block 2 dmg for 3 turns",
        "[5] Executioner's Stance - ULTIMATE, 20 dmg"
    };

    static string[] tutorialMage = {
        "No energy, but you must TYPE each incantation exactly.",
        "Capitalization counts. A typo wastes your whole turn!",
        "Press Enter on an empty line to cancel without losing the turn.",
        "Arcane Tempest unlocks after 4 successful spells.",
        "Mistype the Tempest and it hits YOU for 5 damage."
    };

    static string[] tutorialItems = {
        "[1] Attack / Cast Spell   [2] Items   [3] Guard",
        "",
        "Guard blocks 75% of the enemy's next attack.",
        "Items are FREE: you can drink a potion and still attack.",
        "You start with 1 Health Potion. Inventory space is unlimited."
    };

    static string Spaces(int count) => new string(' ', count);
    static void ClearScreen() => Console.Clear();
    static void Out(string text) => Console.Write(text);
    static void OutLine(string text) => Console.WriteLine(text);

    static void PadTo(int rows) { while (lineCount < rows) { Nl(); } }
    static int lineCount = 0;

    static void Nl() { Console.WriteLine(); lineCount++; }

    static string Center(string text) => Spaces((ScreenWidth - text.Length) / 2) + text;

    static string PadCenter(string text, int width)
    {
        if (text.Length >= width) return text;
        int left = (width - text.Length) / 2;
        return Spaces(left) + text + Spaces(width - text.Length - left);
    }

    static void SetupConsole()
    {
        try
        {
           
        }
        catch { /* Some terminals do not support resizing */ }
    }

    static void ShowIntroScreen()
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine(@"            ####   ###  ####   ###  ####  ##### #     #     #   # #   #");
        Console.WriteLine(@"            #   # #   # #   # #   # #   # #     #     #     #   # ## ##");
        Console.WriteLine(@"            ####  ##### ####  ##### ####  ####  #     #     #   # # # #");
        Console.WriteLine(@"            #     #   # #  #  #   # #   # #     #     #     #   # #   #");
        Console.WriteLine(@"            #     #   # #   # #   # ####  ##### ##### #####  ###  #   #");
        Console.WriteLine();
        Console.WriteLine(@"                                       |>");
        Console.WriteLine(@"                                       A");
        Console.WriteLine(@"                                      | |");
        Console.WriteLine(@"                                     |   |");
        Console.WriteLine(@"                    <|              |     |              |>");
        Console.WriteLine(@"                    /\             |       |             /\");
        Console.WriteLine(@"             |>    /  \     |>    |         |    <|     /  \");
        Console.WriteLine(@"             |_____|__|_____|____|___________|____|_____|__|__");
        Console.WriteLine(@"             | ___ |  |  ||  |  ||  |  ||  |  ||  |  | ___ |");
        Console.WriteLine(@"             ||   ||__|__||__|__||__|__||__|__||__|__||   ||");
        Console.WriteLine(@"             ||___||  |  ||  |  ||  |  ||  |  ||  |  ||___||");
        Console.WriteLine(@"        _____|_____|__|__||__|__||__|__||__|__||__|__|_____|");
        Console.WriteLine(@"        ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        Console.WriteLine();
        Console.WriteLine(@"                  +------------------------------------+");
        Console.WriteLine(@"                  |                                    |");
        Console.WriteLine(@"                  |       Press Enter to Continue      |");
        Console.WriteLine(@"                  |                                    |");
        Console.WriteLine(@"                  +------------------------------------+");
        Console.ReadLine();
    }

    static void Main()
    {
        SetupConsole();
        ShowIntroScreen();

        PrepareSampleFiles();
        poolCount = EncounterPool();

        bool running = true;
        while (running)
        {
            ClearScreen();
            OutLine(Center("  [1] New Game"));
            OutLine(Center("  [2] Load Game"));
            OutLine(Center("  [3] Quit"));
            Console.WriteLine();

            try
            {
                int choice = GetPlayerInput("  > ", 1, 3);

                switch (choice)
                {
                    case 1: PlayRun(); break;
                    case 2: LoadSaveFiles(); break;
                    case 3: running = false; Console.WriteLine("  Farewell, traveler."); break;
                }
            }
            catch (Exception ex)
            {
                OutLine($"Error: {ex.Message}");
                Console.ReadLine();
            }
        }
    }
    static void PlayRun()
    {
        LoadPlayer();
        bool won = RunGameLoop();

        if (won)
        {
            if (playerClass == ClassWarrior) WarriorEndingSequence();
            else MageEndingSequence();
        }
        else
        {
            OutLine("YOUR JOURNEY ENDS HERE.");
            Console.WriteLine("DEATHS ARE PERMANENT. RESTART FROM ZERO.");
            DisplayDialogue(new[] { "Press any key to restart..." }, "", skullArt, 0, 0);
            Console.ReadLine();
            PlayRun(); // Restart on death
        }

        FinishRun(won);
    }

    static void LoadPlayer()
    {
        ClearScreen();
        OutLine(Center("=== CREATE YOUR HERO ==="));
        Nl();

        string name = "";
        bool valid = false;
        while (!valid)
        {
            Console.Write($"  Username ({MinNameLength}-{MaxNameLength} characters): ");
            name = Console.ReadLine() ?? "";
            name = name.Trim();

            if (name.Length < MinNameLength || name.Length > MaxNameLength)
                OutLine($"  Name must be {MinNameLength} to {MaxNameLength} characters long.");
            else if (name.Contains(","))
                OutLine("  Please do not use commas in your name.");
            else
                valid = true;
        }

        Console.WriteLine();
        OutLine("  Choose your class:");
        OutLine("    [1] WARRIOR - pick moves from a menu, energy grows every turn.");
        OutLine("    [2] MAGE    - type incantations EXACTLY. If you mistype you do nothing.");

        int chosenClass = GetPlayerInput("  > ", ClassWarrior, ClassMage);

        Console.WriteLine();
        int wantTutorial = GetPlayerInput("  Play the tutorial? [1] Yes  [2] Skip: ", 1, 2);

        ResetRun(name, chosenClass);
        if (wantTutorial == 1) RunTutorial();
    }

    static void ResetRun(string name, int chosenClass)
    {
        playerName = name;
        playerClass = chosenClass;
        playerMaxHp = PlayerStartHp;
        playerHp = PlayerStartHp;
        damageBonus = 0;
        for (int i = 0; i < ItemCount; i++) inventory[i] = 0;
        inventory[ItemPotion] = 1;

        for (int i = 0; i < poolCount; i++) encUsed[i] = false;
        encountersDone = 0;
        totalTurns = 0;
        runLogCount = 0;
        energy = StartEnergy;
    }

    static void RunTutorial()
    {
        DrawBox("HOW A RUN WORKS", tutorialRun);
        if (playerClass == ClassWarrior) DrawBox("WARRIOR - ENERGY AND STEEL", tutorialWarrior);
        else DrawBox("MAGE - SPEAK THE WORDS", tutorialMage);
        DrawBox("ACTIONS, ITEMS AND GUARD", tutorialItems);
    }

    static void DrawBox(string title, string[] lines)
    {
        int widest = title.Length;
        for (int i = 0; i < lines.Length; i++)
            if (lines[i].Length > widest) widest = lines[i].Length;

        int width = widest + 2;
        string margin = Spaces((ScreenWidth - width - 2) / 2);
        int boxHeight = lines.Length + 4;
        int topPad = (ScreenHeight - boxHeight - 2) / 2;

        ClearScreen();
        for (int i = 0; i < topPad; i++) Console.WriteLine();
        
        OutLine(margin + "+" + new string('-', width) + "+");
        OutLine(margin + "|" + PadCenter(title, width).PadRight(width - 2) + "|");
        OutLine(margin + "+" + new string('-', width) + "+");
        for (int i = 0; i < lines.Length; i++)
            OutLine(margin + "| " + lines[i].PadRight(width - 2) + " |");
        OutLine(margin + "+" + new string('-', width) + "+");
        
        Console.WriteLine();
        WaitEnter(margin + "[Press ENTER to continue]");
    }

    static void WaitEnter(string message)
    {
        Out(message);
        Console.ReadLine();
    }

    static bool RunGameLoop()
    {
        ClearScreen();
        
        while (encountersDone < EncountersToBoss && playerHp > 0)
        {
            ClearScreen();
            
            OutLine(Center($"--- ENCOUNTER {encountersDone + 1} ---"));
            OutLine(BuildStatus(true));
            Console.WriteLine();

            // Show encounter choices (3 random from pool)
            int[] choiceIndices = SelectThreeEncounters();
            
            if (choiceIndices.All(i => i == -1))
            {
                OutLine("No more encounters available!");
                return false;
            }

            DisplayEncounterChoices(choiceIndices);

            // Get player's choice
            int selectionIndex = 0;
            try
            {
                string prompt = "  > Pilih encounter [1-3]: ";
                string raw = Console.ReadLine();

                if (int.TryParse(raw, out selectionIndex) && selectionIndex >= 1 && selectionIndex <= 3)
                    selectionIndex--; // Convert to 0-indexed
                else
                {
                    OutLine("Invalid input. Choose [1-3].");
                    Console.ReadLine();
                    continue; // Retry this turn
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                continue;
            }

            // Execute selected encounter
            ExecuteEncounter(choiceIndices[selectionIndex]);
        }

        // Spawn boss!
        SpawnBoss();

        // Final combat loop
        while (playerHp > 0)
        {
            ClearScreen();
            
            OutLine(Center("--- FINAL BOSS ENCOUNTER ---"));
            OutLine(BuildStatus(true));
            Console.WriteLine();
            DisplayDialogue(bossIntro, "WARLORD MALACHAR", null, 0, 0);

            bool combatWon = true;

            while (playerHp > 0 && enemyHp > 0)
            {
                ClearScreen();

                // Top screen: Enemy health + sprite (rows 0-16 for 20 rows total)
                DrawEnemyStatus();

                // Bottom screen: Player actions (row 17-29, but we only have 30 rows)
                // Split at row 20 (divider), so rows 21-29 = 9 rows
                DrawPlayerActions();

                OutLine(BuildStatus(true));

                if (combatWon)
                {
                    ExecutePlayerTurn();
                }

                if (enemyHp <= 0)
                {
                    CombatWon();
                    break;
                }

                enemyTurn();
            }

            if (playerHp > 0)
            {
                playerHp = Math.Min(playerMaxHp, playerHp + PostCombatHeal);
            }

            encountersDone++;
        }

        return playerHp > 0 && encountersDone == EncountersToBoss;
    }
    static int[] SelectThreeEncounters()
    {
        Random rng = new Random();
        int[] indices = new int[3];

        for (int i = 0; i < 3 && poolCount > 0; i++)
        {
            int availableCount = 0;

            // Count available (unused) encounters
            for (int j = 0; j < poolCount; j++)
            {
                if (!encUsed[j]) availableCount++;
            }

            if (availableCount <= 0) return new int[3] { -1, -1, -1 };

            // Randomly select from unused
            int randomIndex = rng.Next(0, availableCount);
            int selectedIndex = -1;

            for (int j = 0; j < poolCount; j++)
            {
                if (!encUsed[j])
                {
                    selectedIndex = j;
                    break;
                }
            }

            encUsed[selectedIndex] = true; // Mark as used
            indices[i] = selectedIndex;
        }

        return indices;
    }

    static void DisplayEncounterChoices(int[] indices)
    {
        for (int i = 0; i < 3; i++)
        {
            int index = indices[i];

            if (index == -1) continue;

            string name = encName[index] ?? "Unknown Encounter";
            string desc = encDesc[index] ?? "No description available.";

            OutLine($"[{i + 1}] {name}");
            OutLine($"      {desc}");
            Console.WriteLine();
        }
    }

    static void ExecuteEncounter(int index)
    {
        string name = encName[index];
        int enemyHpVal = encHp[index];
        int enemyMaxHpVal = encMaxHp[index];
        int enemyDmg = encDmg[index];

        // Spawn enemy with HP and sprite
        enemyName = name;
        enemyHp = enemyHpVal;
        enemyMaxHp = enemyMaxHpVal;
        enemyKind = index;
        enemyWeaken = 0;
        poisonTicks = 0;
        pactArmed = false;
        pactDoomed = false;

        // Show encounter dialogue
        Console.WriteLine();
        OutLine("=== COMBAT STARTED ===");
        
        if (encounterDialogue.Length > index && index < encounterDialogue.Length)
        {
            string[] dialogue = encounterDialogue[index];
            DisplayDialogue(dialogue, name, null, 0, 0);
        }

        bool combatWon = true;

        while (playerHp > 0 && enemyHp > 0)
        {
            ClearScreen();

            DrawEnemyStatus();

            DrawPlayerActions();

            OutLine(BuildStatus(true));

            if (combatWon)
            {
                ExecutePlayerTurn();
            }

            if (enemyHp <= 0)
            {
                CombatWon();
                break;
            }

            enemyTurn();
        }

        if (playerHp > 0)
        {
            // Heal after winning combat
            playerHp = Math.Min(playerMaxHp, playerHp + PostCombatHeal);
        }
    }

    static void DisplayDialogue(string[] lines, string title, string[] art, int a, int b)
    {
        ClearScreen();

        OutLine(Center(title));
        Console.WriteLine();

        if (art != null && art.Length > 0)
        {
            PrintSprite(art);
            Console.WriteLine();
        }

        foreach (string line in lines)
        {
            OutLine(line);
        }
    }
    static void ExecutePlayerTurn()
    {
        int choice;

        try
        {
            Console.WriteLine();
            if (playerClass == ClassWarrior)
                OutLine("=== WARRIOR ACTION REQUIRED ===");
            else
                OutLine("=== MAGE ACTION REQUIRED ===");

            if (playerClass == ClassWarrior)
            {
                OutLine("[1] ATTACK / SPELL   [2] ITEMS   [3] GUARD");
            }
            else
            {
                OutLine("[1] SPELLS           [2] ITEMS   [3] GUARD");
            }

            Console.Write("  > ");
            string raw = Console.ReadLine();

            if (int.TryParse(raw, out choice) && choice >= 1 && choice <= 3)
            {
                switch (choice)
                {
                    case 1: ExecuteAttack(); break;
                    case 2: UseItem(); break;
                    case 3: guarding = true; OutLine("GUARD ACTIVATED - Will block 75% damage this turn"); Console.WriteLine(); break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ExecuteAttack()
    {
        if (playerClass == ClassWarrior)
        {
            OutLine("=== WARRIOR ATTACK OPTIONS ===");
            for (int i = 1; i <= warriorName.Length - 1; i++)
            {
                string info = $"[{i}] {warriorName[i]}    Cost: {warriorCost[i]} EN";
                OutLine(info);
            }

            Console.Write("  > Pilih attack [1-5]: ");
            string raw = Console.ReadLine();

            if (int.TryParse(raw, out int choice))
            {
                if (choice >= 1 && choice <= warriorName.Length - 1)
                {
                    ApplyWarriorAbility(choice);
                }
            }
        }
        else // Mage
        {
            OutLine("=== MAGE SPELL OPTIONS ===");
            for (int i = 0; i < spellName.Length; i++)
            {
                string info = $"[{i}] {spellName[i]}    Cast: {spellIncantation[i]}";
                OutLine(info);
            }

            Console.Write("  > Masukkan incantation: ");
            string incantation = Console.ReadLine();

            if (incantation != null)
            {
                ApplyMageSpell(incantation.Trim());
            }
        }
    }

    static void ApplyWarriorAbility(int abilityIndex)
    {
        int cost = warriorCost[abilityIndex];

        // Check energy
        if (energy < cost)
        {
            OutLine($"Energi tidak cukup! Butuh {cost} EN, kamu punya {energy}.");
            Console.WriteLine("Kamu menggunakan Slash sebagai default.");
            ApplyWarriorAbility(1); // Default to slash
            return;
        }

        energy -= cost;

        switch (abilityIndex)
        {
            case 1: // Slash - basic attack
                fightDamage = SlashDamage;
                break;
            case 2: // Overpowering Blow - stronger
                fightDamage = OverpowerDamage;
                break;
            case 3: // Roar - next damage x2
                nextMultiplier = 2;
                OutLine($"ROAR! Next attack will deal x{nextMultiplier} damage!");
                break;
            case 4: // Raise Shield - reduce incoming damage
                flatReduce = ShieldReduce;
                flatReduceTurns = ShieldTurns;
                OutLine($"SHIELD! Reduced damage by {flatReduce} for {ShieldTurns} turns.");
                break;
            case 5: // Executioner's Stance - ultimate
                fightDamage = ExecutionerDamage;
                break;
        }

        enemyTurn(); // Enemy responds immediately
    }

    static void ApplyMageSpell(string incantation)
    {
        if (string.IsNullOrEmpty(incantation)) return;

        string[] validSpells = spellIncantation;

        // Case-sensitive validation
        if (!string.Equals(incantation, validSpells[0], StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incantation, validSpells[1], StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incantation, validSpells[2], StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incantation, validSpells[3], StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(incantation, validSpells[4], StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Spell tidak dikenali! Gunakan incantation yang benar.");
            return;
        }

        movesUsed++;

        switch (incantation.Trim())
        {
            case "Ignis Sphaera": // Fireball - damage
                fightDamage = FireballDamage;
                break;
            case "Maledictio Tabi": // Poison Spray - DoT
                poisonTicks = 3;
                poisonDamage = 3;
                OutLine("Poison applied!");
                break;
            case "Praesidium Sanguinis": // Warding Call - reduce incoming damage
                flatReduce = WardReduce;
                flatReduceTurns = WardTurns;
                OutLine($"WARD! Reduced damage by {flatReduce}.");
                break;
            case "Gelidus Rigor": // Frostbite - moderate damage, enemy weakened
                fightDamage = FrostbiteDamage;
                enemyWeaken = FrostbiteWeaken;
                OutLine($"FROSTBITE! Enemy next damage reduced by {enemyWeaken}.");
                break;
            case "Lux Et Umbra In Chaos": // Arcane Tempest - ultimate
                if (movesUsed <= TempestUnlockMoves)
                {
                    OutLine("Arcane Tempest belum terbuka! Butuh 4 spell dulu.");
                    return;
                }
                fightDamage = TempestDamage;
                break;
        }

        enemyTurn(); // Enemy responds immediately
    }

    static void enemyTurn()
    {
        if (enemyHp <= 0) return;

        // Calculate enemy damage with all modifiers
        int finalEnemyDamage = encDmg[enemyKind];

        // Apply enemy weaken effect (reduces damage taken by player? No, reduces enemy damage)
        if (enemyWeaken > 0)
        {
            finalEnemyDamage = Math.Max(0, finalEnemyDamage - enemyWeaken);
        }

        // Check guard
        if (guarding)
        {
            int blocked = (int)((finalEnemyDamage * GuardBlockPercent) / 100.0);
            finalEnemyDamage -= blocked;
            OutLine($"GUARD! Blocked {blocked} damage.");
            guarding = false;
        }

        if (flatReduceTurns > 0 && flatReduce > 0)
        {
            int reduced = Math.Min(finalEnemyDamage, flatReduce);
            finalEnemyDamage -= reduced;
            OutLine($"REDUCE! Took {reduced} less damage.");
            flatReduceTurns--;

            if (flatReduceTurns <= 0)
            {
                flatReduce = 0;
                OutLine("SHIELD/WARD EXPIRED.");
            }
        }
        if (finalEnemyDamage > 0)
        {
            int actualDamage = Math.Min(finalEnemyDamage, playerMaxHp - playerHp + 1);
            playerHp -= actualDamage;

            OutLine($"DAMAGE: Lost {actualDamage} HP!");
        }

        // Check death
        if (playerHp <= 0)
        {
            playerHp = 0;
            SaveGame(); // Save death state before restart
            return;
        }
    }
    static void UseItem()
    {
        Console.WriteLine();
        OutLine("=== ITEMS ===");
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] > 0)
            {
                string name = "";
                switch (i)
                {
                    case 0: name = "Health Potion"; break;
                    case 1: name = "Bomb Flask"; break;
                    case 2: name = "Berserker Pact"; break;
                    case 3: name = "Fate Die"; break;
                }
                OutLine($"[{i}] {name} - Count: {inventory[i]}");
            }
        }

        Console.WriteLine();
        Console.Write("  > Gunakan item [0-3] atau Enter untuk skip: ");
        string raw = Console.ReadLine();

        if (raw == "" || raw == null) return;

        int itemIndex;
        if (!int.TryParse(raw, out itemIndex) || itemIndex < 0 || itemIndex >= inventory.Length)
            return;

        // Check if item exists
        if (inventory[itemIndex] <= 0)
        {
            Console.WriteLine("Item tidak ada!");
            return;
        }

        string itemName = "";
        switch (itemIndex)
        {
            case 0: // Potion - heal 8 HP
                inventory[itemIndex]--;
                playerHp = Math.Min(playerMaxHp, playerHp + PotionHeal);
                OutLine($"Used Health Potion! Healed {PotionHeal} HP.");
                break;
            case 1: // Bomb - deal 6 damage
                enemyHp -= BombDamage;
                inventory[itemIndex]--;
                OutLine($"Used Bomb! Dealt {BombDamage} damage to enemy.");
                break;
            case 2: // Pact - next attack x5, die next turn
                pactArmed = true;
                OutLine("Berserker Pact activated! Next attack will be x5!");
                pactDoomed = true; // Death timer set for next enemy turn
                break;
            case 3: // Die - roll for buff or debuff
                inventory[itemIndex]--;
                RollFateDie();
                break;
        }
    }

    static void RollFateDie()
    {
        Random rng = new Random();
        int dieRoll = rng.Next(1, 7); // 1-6

        switch (dieRoll)
        {
            case 1:
                OutLine("Reroll! Rolled a 1 - Nothing happened.");
                break;
            case 2:
                playerHp += 4;
                OutLine("Blessing! Gained +4 HP.");
                break;
            case 3:
                playerHp -= 8;
                OutLine("Curse! Lost 8 HP!");
                break;
            case 4:
                damageBonus += 2;
                OutLine("Fortune! Damage increased by +2.");
                break;
            case 5:
                damageBonus -= 3;
                OutLine("Misfortune! Damage decreased by -3.");
                break;
            case 6:
                OutLine("Neutral roll. Nothing happened.");
                break;
        }
    }
    static void CombatWon()
    {
        OutLine("=== COMBAT WON! ===");

        // Check if encounter gave rewards/debuffs
        int encDrop = GetEncounterReward(encountersDone - 1);

        switch (encDrop)
        {
            case 0: // Normal item drop
                inventory[0]++; // Potion
                OutLine("Received a Health Potion!");
                break;
            case 1: // Bomb
                inventory[1]++;
                OutLine("Received a Bomb Flask!");
                break;
            case 2: // Pact
                inventory[2]++;
                OutLine("Received Berserker Pact!");
                break;
            case 3: // Fate Die
                inventory[3]++;
                OutLine("Received Fate Die!");
                break;
        }

        ClearScreen();
    }

    static int GetEncounterReward(int encounterIndex)
    {
        // Simple reward system - could be based on encounter type
        Random rng = new Random();
        return rng.Next(0, 4); // Returns 0-3 for different item types
    }

    static void SpawnBoss()
    {
        OutLine("=== FINAL BOSS ENCOUNTER ===");

        enemyName = "Warlord Malachar";
        enemyHp = BossHp;
        enemyMaxHp = BossHp;
        encDmg[enemyKind] = 10; // Higher damage for boss
    }

    static void WarriorEndingSequence()
    {
        ClearScreen();
        OutLine("=== WARRIOR ENDING ===");
        Console.WriteLine();
        
        foreach (string line in warriorEndingLines)
            DisplayDialogue(new[] { line }, "", skullArt, 0, 0);

        Console.WriteLine();
        Console.ReadLine();
    }

    static void MageEndingSequence()
    {
        ClearScreen();
        OutLine("=== MAGE ENDING ===");
        Console.WriteLine();

        foreach (string line in mageEndingLines)
            DisplayDialogue(new[] { line }, "", skullArt, 0, 0);

        Console.WriteLine();
        Console.ReadLine();
    }

    static void DrawEnemyStatus()
    {
        // Top screen (rows 0-16 for enemy health + sprite)
        
        // Clear enemy status area
        for (int i = 0; i < TopHeight - SpriteRows - 1; i++) Console.WriteLine();

        // Draw enemy sprite if exists
        if (encSprite[enemyKind] >= 0 && encSprite[enemyKind] < sprites.Length)
        {
            PrintSprite(sprites[encSprite[enemyKind]]);
        }
        else
        {
            OutLine("   [NO SPRITE AVAILABLE FOR ENEMY]");
        }

        // Draw enemy health bar
        string hpBar = $"HP: {DrawHpString(enemyHp, enemyMaxHp)}";
        OutLine($"  {hpCentered(hpBar)}");
    }

    static string hpCentered(string text) => Spaces((ScreenWidth - text.Length) / 2) + text;

    static void DrawPlayerActions()
    {
        // Bottom screen (row 21-29 = 9 rows for player actions)
        
        // Status bar
        OutLine(BuildStatus(true));

        // Player action prompt
        if (playerClass == ClassWarrior)
        {
            OutLine("=== WARRIOR ACTION REQUIRED ===");
            OutLine("[1] ATTACK / SPELL   [2] ITEMS   [3] GUARD");
        }
        else
        {
            OutLine("=== MAGE ACTION REQUIRED ===");
            OutLine("[1] SPELLS           [2] ITEMS   [3] GUARD");
        }

        // Inventory status
        OutLine($"Potions: {inventory[0]} | Bomb: {inventory[1]} | Pact: {inventory[2]} | Die: {inventory[3]}");
    }

    static void PrintSprite(string[] sprite)
    {
        int widest = 0;
        for (int i = 0; i < sprite.Length; i++)
            if (sprite[i].Length > widest) widest = sprite[i].Length;

        string margin = Spaces((ScreenWidth - widest) / 2);

        for (int r = 0; r < sprite.Length && r < TopHeight; r++)
            OutLine(margin + sprite[r]);
    }

    static string BuildStatus(bool inCombat)
    {
        string s = "";
        if (inCombat)
        {
            if (playerClass == ClassWarrior) { s = s + $"Energy: {energy}  "; }
            else { s = s + $"Spells cast: {movesUsed}  "; }
            
            if (nextMultiplier > 1) { s = s + $"NEXT HIT x{nextMultiplier}  "; }
            if (flatReduceTurns > 0 && flatReduce > 0) { s = s + $"Ward -{flatReduce} ({flatReduceTurns}t)  "; }
            if (poisonTicks > 0) { s = s + $"Enemy poisoned ({poisonTicks}t)  "; }
            if (enemyWeaken > 0) { s = s + "Enemy weakened  "; }
            if (pactDoomed) { s = s + "PACT DUE!  "; }
        }
        
        if (damageBonus != 0) { s = s + $"Damage {Signed(damageBonus)}  "; }
        
        return s;
    }

    static string Signed(int value)
    {
        if (value > 0) return "+" + value;
        return value.ToString();
    }

    static void DrawHpBar(int hp, int maxHp, int width)
    {
        if (hp < 0) hp = 0;
        int filled = 0;
        
        if (maxHp > 0) filled = (int)((double)hp / maxHp * width);
        
        if (hp > 0 && filled == 0) filled = 1;
        
        if (filled > width) filled = width;

        Out("[");
        Out(new string('#', filled));
        Out(new string('-', width - filled));
        Out("]");
    }

    static string DrawHpString(int currentHp, int maxHp)
    {
        if (maxHp <= 0) return "";

        int filled = (int)((double)currentHp / maxHp * 16); // Max bar width 16 chars
        return new string('#', filled) + new string('-', 16 - filled);
    }

    static void FinishRun(bool won)
    {
        // Already handled in PlayRun()
    }
    static void SaveGame()
    {
        try
        {
            string saveData = playerName + ";" + 
                            playerClass.ToString() + ";" + 
                            playerHp.ToString() + ";" + 
                            encountersDone.ToString() + ";" + 
                            totalTurns.ToString() + ";" +
                            damageBonus.ToString();

            for (int i = 0; i < ItemCount; i++)
                saveData += ";" + inventory[i].ToString();

            string header = playerName + ";" + playerClass.ToString() + ";" + 
                           playerHp.ToString() + ";" + encountersDone.ToString() + ";" +
                           totalTurns.ToString() + ";" + damageBonus.ToString();

            File.WriteAllText(SaveFile, saveData);
            OutLine("Game saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving game: {ex.Message}");
        }
    }

    static void LoadSaveFiles()
    {
        if (!File.Exists(SaveFile))
        {
            OutLine("No save file found!");
            Console.WriteLine();
            return;
        }

        string saveData = File.ReadAllText(SaveFile);
        string[] parts = saveData.Split(';');

        try
        {
            if (parts.Length >= 3)
            {
                playerName = parts[0];
                playerClass = int.Parse(parts[1]);
                playerHp = int.Parse(parts[2]);
                encountersDone = int.Parse(parts[3] ?? "0");
                totalTurns = int.Parse(parts[4] ?? "0");
                damageBonus = int.Parse(parts[5] ?? "0");

                for (int i = 6; i < parts.Length; i++)
                    inventory[i - 6] = int.Parse(parts[i]);

                OutLine($"Game loaded: {playerName} (HP: {playerHp})");
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading save file: {ex.Message}");
        }
    }
    static int GetPlayerInput(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string raw = Console.ReadLine();

            if (!int.TryParse(raw, out int value))
            {
                Console.WriteLine($"Invalid input. Enter a number from {min} to {max}.");
                continue;
            }

            if (value >= min && value <= max)
                return value;

            Console.WriteLine($"  Invalid input. Enter a number from {min} to {max}.");
        }
    }

    // ============================================
    // PREPARE SAMPLE FILES & ENCOUNTER POOL
    // ============================================
    static void PrepareSampleFiles()
    {
        if (!File.Exists(EncountersList))
        {
            string[] sampleEncounters = new string[17];
            
            sampleEncounters[0] = "0;Wandering Smith;A traveling smith offers to improve your weapon.;0;9;0;1;-1";
            sampleEncounters[1] = "1;Forest Healer;A healer offers to restore your strength.;0;9;0;1;-1";
            sampleEncounters[2] = "2;Old Knight;An old knight offers to train you.;0;9;0;1;-1";
            sampleEncounters[3] = "3;Goblin;A goblin jumps out from the bushes.;10;0;10;3;0";
            sampleEncounters[4] = "4;Bone Soldier;An undead soldier blocks your path.;12;1;12;4;1";
            sampleEncounters[5] = "5;Giant Spider;A giant spider approaches.;14;2;14;4;2";
            sampleEncounters[6] = "6;Bandit;A bandit demands your belongings.;16;3;16;5;3";
            sampleEncounters[7] = "7;Dire Wolf;A dire wolf growls at you.;18;4;18;6;0";
            sampleEncounters[8] = "8;Stone Golem;A stone golem rises from the ground.;20;5;20;7;1";
            sampleEncounters[9] = "9;Forest Merchant;A merchant offers a mysterious deal.;0;9;0;1;-1";
            sampleEncounters[10] = "10;Traveling Monk;A monk offers to restore your health.;0;9;0;1;-1";
            sampleEncounters[11] = "11;Cursed Altar;A strange altar offers forbidden power.;0;9;0;1;-1";
            sampleEncounters[12] = "12;Skeleton Archer;An archer aims at you.;12;6;12;5;2";
            sampleEncounters[13] = "13;Cave Troll;A troll blocks the cave entrance.;22;7;22;7;3";
            sampleEncounters[14] = "14;Wraith;A ghost emerges from the mist.;16;8;16;6;0";
            sampleEncounters[15] = "15;Dark Knight;A knight challenges you.;20;5;20;8;1";
            sampleEncounters[16] = "16;Wild Beast;A beast charges toward you.;18;4;18;7;2";

            File.WriteAllLines(EncountersList, sampleEncounters);
        }
    }

    static int EncounterPool()
    {
        int count = 0;

        if (!File.Exists(EncountersList)) return 0;

        string[] lines = File.ReadAllLines(EncountersList);

        for (int i = 0; i < lines.Length; i++)
        {
            string[] data = lines[i].Split(';');

            if (data.Length != 8) continue;

            int type = 0, hp = 0, sprite = 0, maxHp = 0, damage = 0, drop = 0;

            bool valid = int.TryParse(data[0], out type) &&
                         int.TryParse(data[3], out hp) &&
                         int.TryParse(data[4], out sprite) &&
                         int.TryParse(data[5], out maxHp) &&
                         int.TryParse(data[6], out damage) &&
                         int.TryParse(data[7], out drop);

            if (!valid) continue;

            if (count >= MaxPool) break;

            if (sprite < 0 || sprite >= sprites.Length) continue;
            if (hp < 0 || maxHp < 0 || damage < 0) continue;

            encType[count] = type;
            encName[count] = data[1].Trim();
            encDesc[count] = data[2].Trim();
            encHp[count] = hp;
            encSprite[count] = sprite;
            encMaxHp[count] = maxHp;
            encDmg[count] = damage;
            encDrop[count] = drop;
            encUsed[count] = false;

            count++;
        }
        
        return count;
    }
}
