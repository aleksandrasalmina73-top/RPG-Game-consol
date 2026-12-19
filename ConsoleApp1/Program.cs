using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//neweweweweewewewewewe

namespace ConsoleApp1
{
    /// <summary>
    /// sss
    /// 
    /// </summary>
    //______________________________________________________________________________________________________________________________
    // ====================================
    // ДАННЫЕ МИРА (ТРЕБОВАНИЕ 7)
    // ====================================

    // 1. Локации (ТРЕБОВАНИЕ 2)
    internal static class LocationsData
    {
        public static readonly List<Location> Locations = new List<Location>
        {
            new Location("Тёмный лес", "Мертвые деревья тянут к небу черные ветви. Воздух пахнет гнилью и сырой землей."),
            new Location("Заброшенные руины", "Осколки мрамора, покрытые ядовитой плесенью. Сквозняк воет, как заблудшая душа."),
            new Location("Гнилая пещера", "С потолка капает фосфоресцирующая слизь. Вдалеке слышен скрежет когтей о камень."),
            new Location("Мёртвое болото", "Бурлящая жижа скрывает трясину. Гнилостные газы вспыхивают синим пламенем."),
            new Location("Древний храм", "Стены покрыты фресками забытых богов. Пыль в воздухе заставляет глаза слезиться."),
            new Location("Кладбище кораблей", "Ржавые остовы вбиты в черный песок. Скрип мачт звучит как предсмертный хрип."),
            new Location("Горный перевал", "Ледяной ветер режет кожу. На снегу видны свежие следы, ведущие в никуда."),
            new Location("Проклятая деревня", "Пустые дома смотрят черными провалами окон. На площади висит истлевший труп.")
        };
    }

    internal class Location
    {
        public string Name { get; }
        public string Description { get; }
        public Location(string name, string description) { Name = name; Description = description; }
    }

    // 2. Расы (ТРЕБОВАНИЕ #3)
    internal static class RacesData
    {
        public static readonly List<Race> Races = new List<Race>
        {
            new Race("Человек", "Вечно голодные до власти и славы. Дети хаоса.",
                new List<string> { "+10% к шансу крита" }, new List<string> { "Нет врожденных бонусов" }, 100, 10, 5),
            new Race("Эльф", "Бледные тени былого величия. Слишком хрупкие для этого мира.",
                new List<string> { "+15% к уклонению" }, new List<string> { "-20% к максимальному здоровью" }, 80, 12, 10),
            new Race("Гном", "Упрямые дети камня. Их воля тверже гранита.",
                new List<string> { "+20 к броне" }, new List<string> { "Медлительны (меньше шанс убежать)" }, 130, 9, 3),
            new Race("Орк", "Создания крови и ярости. Их разум затуманен жаждой битвы.",
                new List<string> { "+15% к урону" }, new List<string> { "Голод наступает на 30% быстрее" }, 120, 14, 2),
            new Race("Полурослик", "Маленькие проныры, которых смерть обходит стороной.",
                new List<string> { "+25% к шансу сбежать", "+10% к удаче при поиске" }, new List<string> { "-10 к базовому урону" }, 90, 8, 15),
            new Race("Тёмный эльф", "Отравленные кинжалы и шепот в тенях.",
                new List<string> { "Ядовитые атаки (доп. урон со временем)" }, new List<string> { "Уязвимы к свету (-10% макс. HP)" }, 85, 11, 8)
        };
    }

    internal class Race
    {
        public string Name { get; }
        public string Description { get; }
        public List<string> Pros { get; }
        public List<string> Cons { get; }
        public int BaseHealth { get; }
        public int BaseAttack { get; }
        public int Luck { get; }
        public Race(string name, string desc, List<string> pros, List<string> cons, int hp, int atk, int luck)
        {
            Name = name; Description = desc; Pros = pros; Cons = cons; BaseHealth = hp; BaseAttack = atk; Luck = luck;
        }
    }

    // 3. Монстры (ТРЕБОВАНИЕ 6)
    internal static class MonstersData
    {
        public static readonly List<Monster> Bestiary = new List<Monster>
        {
            new Monster("Упырь", 40, 8, 2, new List<string> { "Тварь бросается вперед, разрывая плоть гнилыми зубами...", "Слюна монстра шипит на вашей броне." }),
            new Monster("Одержимый скелет", 55, 12, 5, new List<string> { "Кости трещат, срастаясь заново. Он не знает боли.", "Скелет наносит удар ржавым мечом прямо в сочленение доспеха." }),
            new ЛеснойСтрах(70, 10, 4, new List<string> { "Корни-щупальца обвивают ваши ноги, не давая дышать.", "Из темноты на вас смотрят десятки светящихся глаз." }),
            new Monster("Болотная химера", 65, 14, 1, new List<string> { "Жижа под ногами оживает и тянет вас на дно.", "Когти химеры оставляют ядовитые порезы." })
        };
    }

    internal class Monster
    {
        public string Name { get; }
        public int Health { get; set; }
        public int Attack { get; }
        public int Armor { get; }
        public List<string> AttackPhrases { get; }
        public Monster(string name, int hp, int atk, int armor, List<string> phrases)
        {
            Name = name; Health = hp; Attack = atk; Armor = armor; AttackPhrases = phrases;
        }
    }

    // Специальный монстр для демонстрации наследования (Лесной Страх отравляет)
    internal class ЛеснойСтрах : Monster
    {
        public int PoisonStacks { get; set; }
        public ЛеснойСтрах(int hp, int atk, int armor, List<string> phrases) : base("Лесной Страх", hp, atk, armor, phrases) { PoisonStacks = 0; }
    }

    // 4. Предметы (ТРЕБОВАНИЕ 5)
    internal static class LootData
    {
        public static readonly List<Item> Weapons = new List<Item>
        {
            new Item("Ржавый нож", "Клинок, изъеденный временем. Но он все еще остер.", 0, 3),
            new Item("Гномий топор", "Тяжелый, но надежный. Выкован в недрах гор.", 0, 8),
            new Item("Кинжал из кости", "Жутковатое оружие, шепчущее на мертвом языке.", 0, 5)
        };
        public static readonly List<Item> Consumables = new List<Item>
        {
            new Item("Заплесневелый хлеб", "Пахнет смертью, но голод утоляет.", 15, 0),
            new Item("Зелье из слизи", "Мерцает ядовитым светом. Восстановит плоть... или сожжет её.", 30, 0),
            new Item("Сушеное мясо", "Жесткое, как подошва. Но это мясо.", 25, 0)
        };
        public static readonly List<Item> Trash = new List<Item>
        {
            new Item("Гнилая монета", "Бесполезный кусок металла.", 0, 0),
            new Item("Череп грызуна", "Никому не нужное напоминание о смерти.", 0, 0)
        };
    }

    internal class Item
    {
        public string Name { get; }
        public string Description { get; }
        public int Heal { get; } // Сколько лечит
        public int Damage { get; } // Бонус к урону
        public Item(string name, string desc, int heal, int dmg) { Name = name; Description = desc; Heal = heal; Damage = dmg; }
    }

    // 5. Атмосферные фразы для боя (ТРЕБОВАНИЕ №6)
    internal static class CombatPhrases
    {
        public static readonly List<string> PlayerHits = new List<string>
        {
            "Ваш клинок находит брешь в защите...", "Вы вкладываете всю ярость в удар...", "Ловкое движение, и сталь поет...", "Критический удар! Вы буквально разрываете врага!"
        };
        public static readonly List<string> PlayerMiss = new List<string>
        {
            "Вы бьете в пустоту...", "Враг предугадывает ваш замах...", "Скользкий камень под ногой... Вы теряете равновесие."
        };
    }

    // ====================================
    // КЛАССЫ ПЕРСОНАЖА И ИГРЫ
    // ====================================

    internal class Character
    {
        public string Name { get; set; }
        public Race PlayerRace { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Hunger { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Luck { get; set; }
        public int Experience { get; set; }
        public int Level { get; set; }
        public Item EquippedWeapon { get; set; }
        public List<Item> Inventory { get; set; }
        public Location CurrentLocation { get; set; }

        public Character(string name, Race race)
        {
            Name = name;
            PlayerRace = race;
            MaxHealth = race.BaseHealth;
            Health = MaxHealth;
            Attack = race.BaseAttack;
            Defense = 5;
            Luck = race.Luck;
            Hunger = 0;
            Experience = 0;
            Level = 1;
            EquippedWeapon = null;
            Inventory = new List<Item>();
            CurrentLocation = null;
        }

        public void AddExperience(int amount)
        {
            Experience += amount;
            Console.WriteLine($"\n[ОПЫТ] +{amount} XP");
            while (Experience >= 100)
            {
                Experience -= 100;
                LevelUp();
            }
        }

        private void LevelUp()
        {
            Level++;
            MaxHealth += 20;
            Health = MaxHealth;
            Attack += 2;
            Console.WriteLine($"\n=== ВЫ УРОВЕНЬ 😍 {Level}! ===");
            Console.WriteLine("Ваши раны затягиваются, а мышцы наливаются силой.");
            Console.WriteLine("Здоровье и Атака увеличены. Вы полностью сыты.");
            Hunger = 0;
            IsStarving = false;
        }

        public bool IsStarving { get; set; }

        public void ShowStatus()
        {
            Console.Clear();
            string border = new string('=', 50);
            Console.WriteLine(border);
            Console.WriteLine($"| {Name} | {PlayerRace.Name} | Ур. {Level}");
            Console.WriteLine(border);
            Console.WriteLine($"❤️  Здоровье: {Health}/{MaxHealth} | 🗡 Атака: {Attack + (EquippedWeapon?.Damage ?? 0)} | 🛡 Броня: {Defense}");
            Console.WriteLine($"🍖 Голод: {Hunger}/100 | 💀 Опыт: {Experience}/100");
            Console.WriteLine($"📍 Локация: {CurrentLocation?.Name ?? "Пустота"}");
            Console.WriteLine(border);
            if (Inventory.Count > 0)
            {
                Console.WriteLine("🎒 Инвентарь: " + string.Join(", ", Inventory.Select(i => i.Name)));
            }
            else
            {
                Console.WriteLine("🎒 Инвентарь: пусто");
            }
            if (EquippedWeapon != null)
            {
                Console.WriteLine($"⚔️  Вооружение: {EquippedWeapon.Name}");
            }
            Console.WriteLine(border);
        }
    }

    internal class Game
    {
        private readonly Random _rnd = new Random();

        public void Start()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Character player = CreateCharacter();
            bool gameOver = false;

            // Условие победы: победить финального босса (шанс встретить его растет с уровнем)
            while (!gameOver && player.Health > 0)
            {
                player.ShowStatus();
                ExploreLocation(player);

                // Проверка на победу (условный финальный босс)
                if (player.Level >= 10 && _rnd.Next(1, 101) <= 5) // 5% шанс встретить босса на 10+ уровне
                {
                    if (FightBoss(player))
                    {
                        VictoryScreen();
                        gameOver = true;
                        continue;
                    }
                }

                // Механика голода
                player.Hunger += 10 + (player.PlayerRace.Name == "Орк" ? 5 : 0);
                if (player.Hunger >= 100)
                {
                    player.IsStarving = true;
                    player.Health -= 15;
                    Console.WriteLine("\n🩸 Голод терзает вашу плоть! -15 HP");
                    if (player.Health <= 0) break;
                }

                Console.WriteLine("\nНажмите Enter, чтобы время шло дальше...");
                Console.ReadLine();
            }

            if (player.Health <= 0) DefeatScreen();
        }

        private Character CreateCharacter()
        {
            Console.Clear();
            Console.WriteLine("🌑 СУМЕРКИ МЕРТВЫХ ЗЕМЕЛЬ 🌑\n");
            Console.Write("Назовите своего скитальца: ");
            string name = Console.ReadLine() ?? "Безымянный";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Выберите расу (введите номер):\n");
                for (int i = 0; i < RacesData.Races.Count; i++)
                {
                    var r = RacesData.Races[i];
                    Console.WriteLine($"{i + 1}. {r.Name}");
                    Console.WriteLine($"   {r.Description}");
                    Console.WriteLine($"   (+) {string.Join(", ", r.Pros)}");
                    Console.WriteLine($"   (-) {string.Join(", ", r.Cons)}\n");
                }
                Console.Write("Выбор: ");
                if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= RacesData.Races.Count)
                {
                    var race = RacesData.Races[choice - 1];
                    var player = new Character(name, race);

                    // Применение расовых бонусов
                    if (race.Name == "Эльф") player.MaxHealth = (int)(player.MaxHealth * 0.8);
                    if (race.Name == "Гном") player.Defense += 20;
                    if (race.Name == "Орк") player.Attack = (int)(player.Attack * 1.15);
                    player.Health = player.MaxHealth;

                    return player;
                }
            }
        }

        private void ExploreLocation(Character player)
        {
            // Случайный перекид (ТРЕБОВАНИЕ №2)
            player.CurrentLocation = LocationsData.Locations[_rnd.Next(LocationsData.Locations.Count)];
            Console.WriteLine($"\n\n🗺 Вы бредете сквозь туман и выходите к...");
            SlowPrint($"=== {player.CurrentLocation.Name.ToUpper()} ===");
            SlowPrint(player.CurrentLocation.Description);

            // Случайное событие
            int eventRoll = _rnd.Next(1, 101);
            if (eventRoll <= 20) // 20% нахождение предмета
            {
                FindLoot(player);
            }
            else if (eventRoll <= 55) // 35% на монстра
            {
                EncounterMonster(player);
            }
            else // 45% ничего не происходит (атмосфера)
            {
                Console.WriteLine("\nВетер доносит запах озона и далекий звон погребального колокола. Тишина давит.");
            }
        }

        private void FindLoot(Character player)
        {
            Console.WriteLine("\n🔦 Ваш взгляд цепляется за что-то в грязи...");
            int roll = _rnd.Next(1, 101);
            Item loot = null;

            if (roll <= 30) loot = LootData.Weapons[_rnd.Next(LootData.Weapons.Count)];
            else if (roll <= 70) loot = LootData.Consumables[_rnd.Next(LootData.Consumables.Count)];
            else loot = LootData.Trash[_rnd.Next(LootData.Trash.Count)];

            Console.WriteLine($"Вы нашли: {loot.Name} — {loot.Description}");
            player.Inventory.Add(loot);

            if (loot.Heal > 0 || loot.Damage > 0)
            {
                Console.Write("Использовать сейчас? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y") UseItem(player, loot);
            }
        }

        private void UseItem(Character player, Item item)
        {
            if (item.Heal > 0)
            {
                player.Health += item.Heal;
                if (player.Health > player.MaxHealth) player.Health = player.MaxHealth;
                player.Inventory.Remove(item);
                Console.WriteLine($"🧪 Вы используете {item.Name}. Здоровье восстановлено на {item.Heal}.");
                if (player.IsStarving && player.Hunger < 100) player.IsStarving = false;
            }
            if (item.Damage > 0)
            {
                if (player.EquippedWeapon != null) player.Inventory.Add(player.EquippedWeapon);
                player.EquippedWeapon = item;
                player.Inventory.Remove(item);
                Console.WriteLine($"⚔️  Вы вооружились {item.Name}.");
            }
        }

        private void EncounterMonster(Character player)
        {
            var monster = MonstersData.Bestiary[_rnd.Next(MonstersData.Bestiary.Count)].Clone(); // Клонируем, чтобы не портить оригинал
            Console.WriteLine($"\n⚔️  ИЗ ТЕНИ ВЫРЫВАЕТСЯ {monster.Name.ToUpper()}! ⚔️");
            Console.WriteLine($"Здоровье: {monster.Health} | Урон: {monster.Attack} | Броня: {monster.Armor}");
            Console.ReadLine();

            while (player.Health > 0 && monster.Health > 0)
            {
                player.ShowStatus();
                Console.WriteLine($"[ВРАГ] {monster.Name}: {monster.Health} HP\n");
                Console.Write("Действие: [A]така [П]обег [I]нвентарь: ");
                string act = Console.ReadLine()?.ToLower();

                if (act == "a" || act == "атака")
                {
                    // Ход игрока (ТРЕБОВАНИЕ №6)
                    int hitRoll = _rnd.Next(1, 101);
                    string hitPhrase = CombatPhrases.PlayerHits[_rnd.Next(CombatPhrases.PlayerHits.Count)];

                    if (hitRoll <= 10) // Промах
                    {
                        Console.WriteLine($"\n❌ {CombatPhrases.PlayerMiss[_rnd.Next(CombatPhrases.PlayerMiss.Count)]}");
                    }
                    else if (hitRoll <= 60) // Обычный удар
                    {
                        int dmg = Math.Max(0, player.Attack + (player.EquippedWeapon?.Damage ?? 0) - monster.Armor);
                        monster.Health -= dmg;
                        Console.WriteLine($"\n🗡 {hitPhrase} Урон: {dmg}");
                    }
                    else if (hitRoll <= 85) // Сильный удар
                    {
                        int dmg = (int)((player.Attack + (player.EquippedWeapon?.Damage ?? 0)) * 1.5 - monster.Armor);
                        monster.Health -= dmg;
                        Console.WriteLine($"\n💥 {hitPhrase} МОЩНЫЙ УДАР! Урон: {dmg}");
                    }
                    else // Крит
                    {
                        int dmg = (player.Attack + (player.EquippedWeapon?.Damage ?? 0)) * 2 - monster.Armor;
                        monster.Health -= dmg;
                        Console.WriteLine($"\n☠️ КРИТИЧЕСКИЙ УДАР! Вы пронзаете сердце твари. Урон: {dmg}");
                    }

                    if (monster.Health <= 0)
                    {
                        Console.WriteLine($"\n✅ {monster.Name} издох. Вы получаете 25 опыта.");
                        player.AddExperience(25);
                        break;
                    }

                    // Ход монстра
                    Thread.Sleep(1000);
                    string monsterPhrase = monster.AttackPhrases[_rnd.Next(monster.AttackPhrases.Count)];
                    Console.WriteLine($"\n{monsterPhrase}");

                    int monsterHitRoll = _rnd.Next(1, 101);
                    if (monsterHitRoll <= 15) // Монстр промахнулся
                    {
                        Console.WriteLine("Тварь клацает зубами в воздухе.");
                    }
                    else
                    {
                        int dmg = Math.Max(0, monster.Attack - player.Defense);
                        player.Health -= dmg;
                        Console.WriteLine($"Тварь терзает вас! Урон: {dmg}");
                    }
                    Thread.Sleep(1500);
                }
                else if (act == "п" || act == "побег")
                {
                    int escapeRoll = _rnd.Next(1, 101);
                    // Полурослики бегают лучше
                    if (player.PlayerRace.Name == "Полурослик") escapeRoll -= 15;
                    if (escapeRoll <= 50)
                    {
                        Console.WriteLine("Вы растворяетесь в тенях. Тварь осталась ни с чем.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Путь к отступлению отрезан!");
                        int dmg = Math.Max(0, monster.Attack - player.Defense);
                        player.Health -= dmg;
                        Console.WriteLine($"Тварь бьет вас в спину! Урон: {dmg}");
                    }
                }
                else if (act == "i" || act == "инвентарь")
                {
                    ShowInventory(player);
                }
            }
        }

        private void ShowInventory(Character player)
        {
            Console.Clear();
            if (player.Inventory.Count == 0) { Console.WriteLine("Инвентарь пуст."); Console.ReadLine(); return; }
            Console.WriteLine("ИНВЕНТАРЬ (введите номер предмета для использования, 0 - назад):");
            for (int i = 0; i < player.Inventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {player.Inventory[i].Name} ({player.Inventory[i].Description})");
            }
            Console.Write("Выбор: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= player.Inventory.Count)
            {
                UseItem(player, player.Inventory[idx - 1]);
                Console.ReadLine();
            }
        }

        private bool FightBoss(Character player)
        {
            Console.Clear();
            Console.WriteLine("🌑 ВРАТА БЕЗУМИЯ ОТКРЫВАЮТСЯ 🌑");
            SlowPrint("Перед вами ОНО. То, что пожирает миры. Древний, забытый бог.");
            var boss = new Monster("Пожиратель Миров", 250, 25, 10,
                new List<string> { "Реальность трещит по швам от его присутствия.", "Он выдыхает пустоту." });

            while (player.Health > 0 && boss.Health > 0)
            {
                player.ShowStatus();
                Console.WriteLine($"\n[БОСС] {boss.Name}: {boss.Health} HP\n");
                Console.Write("Действие: [A]така [I]нвентарь: ");
                string act = Console.ReadLine()?.ToLower();

                if (act == "a")
                {
                    int dmg = Math.Max(0, player.Attack + (player.EquippedWeapon?.Damage ?? 0) - boss.Armor);
                    boss.Health -= dmg;
                    Console.WriteLine($"Вы бьете в уязвимое место! Урон: {dmg}");
                    if (boss.Health <= 0) break;

                    int dmgBoss = Math.Max(0, boss.Attack - player.Defense);
                    player.Health -= dmgBoss;
                    Console.WriteLine($"Пожиратель стирает вас из бытия. Урон: {dmgBoss}");
                }
                else if (act == "i") ShowInventory(player);
                Thread.Sleep(1000);
            }
            return boss.Health <= 0;
        }

        private void VictoryScreen()
        {
            Console.Clear();
            Console.WriteLine("☀️ СВЕТ. ВЫЖИВАЮЩИЕ УВИДЕЛИ СОЛНЦЕ. ☀️");
            Console.WriteLine("Тьма отступила. Вы прожили достаточно долго, чтобы рассказать об этом.");
            Console.WriteLine("Но шрамы на душе никогда не заживут.");
        }

        private void DefeatScreen()
        {
            Console.Clear();
            Console.WriteLine("💀 ВАШ ПУТЬ ЗДЕСЬ ОБРЫВАЕТСЯ 💀");
            Console.WriteLine("Темнота становится теплой. Запах земли — последним, что вы чувствуете.");
        }

        private void SlowPrint(string text, int delay = 30)
        {
            foreach (char c in text) { Console.Write(c); Thread.Sleep(delay); }
            Console.WriteLine();
        }
    }

    // Вспомогательный метод для клонирования монстров (чтобы здоровье не обнулялось навсегда)
    internal static class Extensions
    {
        public static Monster Clone(this Monster original)
        {
            return new Monster(original.Name, original.Health, original.Attack, original.Armor, new List<string>(original.AttackPhrases));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var game = new Game();
            game.Start();
        }
    }
}