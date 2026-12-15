const int width = 4;
const int height = 3;
const int maxHp = 10;
const int damage = 3;
const int smallKeyScore = 10;
const int gateX = width - 1;
const int gateY = 0;

int hp = maxHp;
int px = 0;
int py = 0;
int score = 0;
int turn = 0;

bool hasSmallKey = false;
int gx = width - 1;
int gy = 1;

Console.WriteLine("=== ПОБЕГ ИЗ ЗАМКА ===");

for (int y = 0; y < height; y++)
{
    for (int x = 0; x < width; x++)
    {
        if (x == px && y == py)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("[И]");
        }
        else if (x == gx && y == gy)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("[О]");
        }
        else if (x == gateX && y == gateY)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("[В]");
        }
        else
        {
            Console.Write("[ ]");
        }
        Console.ResetColor();

        if (x == 1)
        {
            Console.Write(" | ");
        }
    }
    Console.WriteLine();
}
Console.WriteLine("И - игрок, О - охранник, В - ворота, | - запертая дверь");
Console.WriteLine($"Ход: {turn}  HP: {hp}/{maxHp}  Счёт: {score}  Позиция: ({px}, {py})");
Console.WriteLine("Инвентарь: пусто");

Console.WriteLine("Команды: w/a/s/d - идти, осмотр, ждать, exit или q - выход");
Console.WriteLine("Также: 1 - осмотр, 2 - вниз, 0 - выход");
Console.Write("> ");
string command = Console.ReadLine();

while (command != null)
{
    command = command.Trim().ToLower();
    if (command == "w" || command == "a" || command == "s" || command == "d" ||
        command == "осмотр" || command == "ждать" || command == "exit" || command == "q" ||
        command == "1" || command == "2" || command == "0")
    {
        break;
    }

    Console.WriteLine($"Неизвестная команда \"{command}\". Попробуй ещё раз.");
    Console.Write("> ");
    command = Console.ReadLine();
}

if (command == null || command == "exit" || command == "q" || command == "0")
{
    Console.WriteLine("Ты вышел из игры. До встречи!");
    return;
}

int newX = px;
int newY = py;

if (command == "w")
{
    newY = py - 1;
}
else if (command == "s" || command == "2")
{
    newY = py + 1;
}
else if (command == "a")
{
    newX = px - 1;
}
else if (command == "d")
{
    newX = px + 1;
}
else if (command == "осмотр" || command == "1")
{
    hasSmallKey = true;
    score = score + smallKeyScore;
    Console.WriteLine("Ты нашёл маленький ключ! (+10 очков)");
}
else
{
    Console.WriteLine("Ты затаился и ждёшь...");
}

if (newX < 0 || newX >= width || newY < 0 || newY >= height)
{
    Console.WriteLine("Там стена, туда нельзя.");
}
else if (newX != px || newY != py)
{
    px = newX;
    py = newY;
    Console.WriteLine($"Ты перешёл в комнату ({px}, {py}).");
}

turn = turn + 1;
gx = gx - 1;

if (gx == px && gy == py)
{
    hp = hp - damage;
    Console.WriteLine($"Охранник тебя заметил! -{damage} HP");
}

Console.WriteLine();
Console.WriteLine("Результат хода:");
Console.WriteLine($"Ход: {turn}  HP: {hp}/{maxHp}  Счёт: {score}  Позиция: ({px}, {py})");
if (hasSmallKey)
{
    Console.WriteLine("Инвентарь: маленький ключ");
}
else
{
    Console.WriteLine("Инвентарь: пусто");
}
