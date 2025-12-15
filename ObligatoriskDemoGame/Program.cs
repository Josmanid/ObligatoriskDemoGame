using Mandatory2DGameFramework.Composite;
using Mandatory2DGameFramework.Configuration;
using Mandatory2DGameFramework.Decorator;
using Mandatory2DGameFramework.Factory;
using Mandatory2DGameFramework.Logging;
using Mandatory2DGameFramework.model.attack;
using Mandatory2DGameFramework.model.Creatures;
using Mandatory2DGameFramework.model.defence;
using Mandatory2DGameFramework.Observer;
using Mandatory2DGameFramework.worlds;
using System.Diagnostics;

// === Setup logging ===
string path = @"C:\GameLogs\GameLog.txt";
TraceListener fileListener = new TextWriterTraceListener(path);
MyLogger.Instance.AddListener(fileListener);
MyLogger.Instance.LogInfo("=== New Game Session ===");

Console.WriteLine("\n=== GAME START ===\n");

// === Load configuration ===
var config = new GameConfig();
config.StartReadConfigfile("GameConfig.xml");
var world = new World(config);
MyLogger.Instance.LogInfo($"World created: {world}");


// === Create creatures ===
Console.WriteLine("\n=== Create Creatures ===\n");
Creature human = new Human();
Creature elf = new Elf();
world.AddCreature(human, 0, 0);
world.AddCreature(elf, 2, 0);

// === Add creatures to the observer/combatLog ===
Console.WriteLine("\nAdd creatures to the observer/combatLog\n");
CombatLogger combatLogger = new CombatLogger();
human.AddObserver(combatLogger);
elf.AddObserver(combatLogger);
// === Place world objects and Factory test ===
Console.WriteLine("\n=== Place world objects and Factory test===\n");
IAttackItem sword = WorldObjectFactory.CreateAttackItem(3, 0, "Legendary Blade", 35, 2);
IDefenceItem shield = WorldObjectFactory.CreateDefenceItem(4, 0, "Dragon Shield", 15);

world.AddWorldObject((WorldObject)sword);
world.AddWorldObject((WorldObject)shield);


// === Decorator test ===
Console.WriteLine("\n=== Decorator test===\n");

IDefenceItem boosted = new DefenceBoostDecorator(shield);
IDefenceItem cursed = new DefenceCurseDecorator(shield);

cursed.Display();
Console.WriteLine($"Total Defence when cursed: {cursed.ReduceHitPoint} and total defence when boosted: {boosted.ReduceHitPoint}");

// === Composite class test ===
Console.WriteLine("\n=== Composite class test===\n");
DefenceItem shield1 = new DefenceItem(4,4,"used shield", 5);
DefenceItem Buckler = new DefenceItem(5,5, "Pirate buckler", 10);
Buckler.Display();

DefenceComposite pirateDefenceStash = new DefenceComposite("pirate Defence Stash");
pirateDefenceStash.Add(shield1);
pirateDefenceStash.Add(Buckler);

pirateDefenceStash.Display();

// === Simulate game ===
Console.WriteLine("\n=== Simulate game===\n");
Console.WriteLine($"Human at ({human.PositionX},{human.PositionY}) attacks Elf at ({elf.PositionX},{elf.PositionY})...");
human.PerformAttack(elf);
// Move closer and attack again
human.Move(1, 0, world);
human.PerformAttack(elf);

// === Loot nearby items ===
Console.WriteLine("\n=== Loot nearby items===\n");
human.Move(1, 0, world);
human.Loot(world);

human.Move(1, 0, world);
human.Loot(world);

IAttackItem weakSword = WorldObjectFactory.CreateAttackItem(3, 0, "Broken Blade", 15, 2);
world.AddWorldObject((WorldObject)weakSword);
human.Loot(world);

// === Final battle ===
Console.WriteLine("\n=== Final battle===\n");
var goblin = new Goblin();
world.AddCreature(goblin,1,2);

human.PerformAttack(goblin);

human.Move(-1, 0, world);
human.PerformAttack(goblin);

human.Move(-1, 0, world);
human.PerformAttack(goblin);

Console.WriteLine($"\n*** {goblin.Name} defeated! ***");
MyLogger.Instance.LogInfo($"Game ended. {goblin.Name} defeated by {human.Name}.");

Console.WriteLine("\n=== GAME END ===");
Console.WriteLine($"Log saved at: {path}");
Console.ReadKey();
