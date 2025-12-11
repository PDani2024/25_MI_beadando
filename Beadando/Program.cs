/*
    Készítette: Piszró Déniel (ELJUVY) 2025.12.10.

    Leírás:
    A program egy kis játék, melyben a játékos a [W,S,A,D] gombok használatával mozog a játékterületen.
    A játékost üldöző "szörny" BFS algoritmust (szélességi bejárást) használ, hogy kiszámolja az ideális útvonalat a játékos irányába.
*/
class Program
{
    //Térképhez használt grafikai elemek
    const char playerIcon = '@';
    const char monsterIcon = 'X';
    const char wallIcon = '#';
    const char pathIcon = ' ';

    /*  ::Játéktérkép::
        A térképnek több iterációja is megtalálható tesztelési céllal
        map1: legelső "rugalmatlan" verzió
        map2: map1 változókkal felírt verziója
        map3: nagyobb területű térkép
        mapX: a játékos el van zárva az üldözőtől
    */
    static char[,] map1 =
     {
         { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
         { '#', playerIcon, '.', '.', '.', '.', '.', '.', '.', '#' },
         { '#', '.', '#', '#', '#', '#', '.', '.', '.', '#' },
         { '#', '.', '.', '.', '.', '#', '.', '.', monsterIcon, '#' },
         { '#', '.', '#', '#', '.', '#', '#', '#', '.', '#' },
         { '#', '.', '#', '#', '.', '#', '#', '#', '.', '#' },
         { '#', '.', '.', '#', '.', '.', '.', '.', '.', '#' },
         { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
     };
    static char[,] map2 =
{
    { wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon },
    { wallIcon, playerIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, monsterIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon },
};
    static char[,] map3 =
    {
    { wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon },
    { wallIcon, playerIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, pathIcon, monsterIcon, wallIcon },
    { wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon },
};
    static char[,] mapX =
{
    { wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon },
    { wallIcon, playerIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, wallIcon, pathIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, wallIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, pathIcon, wallIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, wallIcon, pathIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, wallIcon, wallIcon, wallIcon, pathIcon, pathIcon, wallIcon, pathIcon, wallIcon },
    { wallIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, pathIcon, monsterIcon, wallIcon },
    { wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon, wallIcon },
};

    static char[,] map = map3;

    static bool game = true;
    static Random RNG = new Random();
    static void Main()
    {

        Console.CursorVisible = false;

        while (game)
        {
            var playerPos = FindPosition(playerIcon);
            var monsterPos = FindPosition(monsterIcon);

            if (playerPos == (-1, -1))
            {
                DrawMap();
                Console.WriteLine("\nA szörny elkapott!");
                game = false;
                break;
            }

            MovePlayer();


            var path = FindPath(monsterPos, playerPos);
            if (path.Count == 0)
            {
                DrawMap();
                Console.WriteLine("A szörny el van zárva a játékostól. Játék vége.");
                break;
            }

            
            if (RNG.Next(2) == 0)
            {
                map[monsterPos.y, monsterPos.x] = pathIcon;
                map[path[0].y, path[0].x] = monsterIcon;
            }

            DrawMap();

            Console.Write("Útvonal: ");
            for (int i = 1; i < path.Count; i++)
            {
                Console.Write(path[i] + "  ");
            }

            Thread.Sleep(150);
        }

        Console.ReadKey();
    }


    //DrawMap: Térkép kirajzolása
    static void DrawMap()
    {
        Console.Clear();

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                Console.Write(map[y, x]);
            }
            Console.WriteLine();
        }
    } 


    //MovePlayer: Játékos mozgatása
    static void MovePlayer()
    {
        var pos = FindPosition(playerIcon);

        if (!Console.KeyAvailable)
            return;

        var key = Console.ReadKey(true).Key;

        int dx = 0, dy = 0;

        switch (key)
        {
            case ConsoleKey.W: dy = -1; break;
            case ConsoleKey.S: dy = 1; break;
            case ConsoleKey.A: dx = -1; break;
            case ConsoleKey.D: dx = 1; break;
            default: return;
        }

        int newX = pos.x + dx;
        int newY = pos.y + dy;

        if (map[newY, newX] == wallIcon)
            return;

        map[pos.y, pos.x] = pathIcon;
        map[newY, newX] = playerIcon;
    }


    //FindPosition: Megkeresi a map mátrixban az adott szimbólumot és vissza adja a koordinátáit
    static (int x, int y) FindPosition(char target)
    {
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x] == target)
                {
                    return (x, y);
                }
            }
        }

        return (-1, -1);
    } 



    //FindPath: Megkeresi az ideális útvonalat a jatékoshoz
    static List<(int x, int y)> FindPath((int x, int y) start, (int x, int y) target)
    {

        bool[,] visited = new bool[map.GetLength(0), map.GetLength(1)];
        bool targetFound = false;
        (int x, int y)[,] parent = new (int, int)[map.GetLength(0), map.GetLength(1)];
        Queue<(int x, int y)> queue = new Queue<(int x, int y)>();


        queue.Enqueue(start);
        visited[start.y, start.x] = true;


        int[] directionX = { 0, 0, -1, 1 };
        int[] directionY = { -1, 1, 0, 0 };


        while (queue.Count > 0) 
        {
            var current = queue.Dequeue();

            if (current == target)
            {
                targetFound = true;
                break;
            }

            for (int i = 0; i < 4; i++)
            {
                int nextX = current.x + directionX[i];
                int nextY = current.y + directionY[i];

                if (nextX < 0 || nextY < 0 || nextY >= map.GetLength(0) || nextX >= map.GetLength(1))
                    continue;

                if (map[nextY, nextX] == wallIcon)
                    continue;

                if (visited[nextY, nextX])
                    continue;

                visited[nextY, nextX] = true;
                parent[nextY, nextX] = current;
                queue.Enqueue((nextX, nextY));
            }
        }

        if (!targetFound) return new List<(int x, int y)>();

        // útvonal felépítése
        List<(int x, int y)> path = new List<(int x, int y)>();
        var step = target;

        while (step != start)
        {
            path.Add(step);
            step = parent[step.y, step.x];
        }

        path.Reverse();
        return path;
    } 
}
