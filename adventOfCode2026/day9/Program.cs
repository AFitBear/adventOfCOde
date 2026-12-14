Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");
Component[][] map = new Component[lines.Length][];
List<(int, int)> notDone = new List<(int, int)>(); //list of .

//initilize the array
for (int k = 0; k < map.Length; k++)
{
    map[k] = new Component[lines[0].Length];
}

int m = 0;
foreach (string line in lines)
{
    int n = 0;
    foreach (char myChar in line)
    {
        map[m][n] = new Component(myChar);
        n++;
    }
    m++;
}

//sets Components sides up
for (int i = 0; i < map.Length; i++)
{
    for (int j = 0; j < map[i].Length; j++)
    {
        map[i][j].sides = new SideType[] { whatIsSideType(Direction.up, i, j), whatIsSideType(Direction.down, i, j), whatIsSideType(Direction.right, i, j), whatIsSideType(Direction.left, i, j) };
        if (map[i][j].type == '.')
        {
            notDone.Add((i, j));
        }
    }
}

//DEbug
for (int i = 0; i < map.Length; i++)
{
    for (int j = 0; j < map[i].Length; j++)
    {
        //Console.WriteLine("{0},{1},{2},{3}", map[i][j].sides[0], map[i][j].sides[1], map[i][j].sides[2], map[i][j].sides[3]);
        Console.Write(map[i][j].type);
    }
    Console.WriteLine();
}

//patch not good
List<(int, int)> needRemove = new List<(int, int)>();

bool isItDone = true;
while (isItDone)
{
    isItDone = false;
    foreach ((int, int) cord in notDone)
    {
        //first look if it can be '-'
        if (map[cord.Item1][cord.Item2].sides[0] == SideType.closed && map[cord.Item1][cord.Item2].sides[1] == SideType.closed ||
        map[cord.Item1][cord.Item2].sides[2] == SideType.connector && map[cord.Item1][cord.Item2].sides[3] == SideType.connector)
        {
            map[cord.Item1][cord.Item2].type = '-';
            needRemove.Add(cord);
            isItDone = true;
            updateSide(cord.Item1, cord.Item2, Direction.up, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.down, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.right, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.left, SideType.connector);
            continue;
        }
        //Then look if it is '|'
        if (map[cord.Item1][cord.Item2].sides[2] == SideType.closed && map[cord.Item1][cord.Item2].sides[3] == SideType.closed || map[cord.Item1][cord.Item2].sides[0] == SideType.connector && map[cord.Item1][cord.Item2].sides[1] == SideType.connector
        || map[cord.Item1][cord.Item2].sides[1] == SideType.connector && map[cord.Item1][cord.Item2].sides[0] == SideType.connector)
        {
            map[cord.Item1][cord.Item2].type = '|';
            needRemove.Add(cord);
            isItDone = true;
            updateSide(cord.Item1, cord.Item2, Direction.up, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.down, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.right, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.left, SideType.closed);
            continue;
        }
        //Then look if it is 'L'
        if (map[cord.Item1][cord.Item2].sides[3] == SideType.closed && map[cord.Item1][cord.Item2].sides[1] == SideType.closed
        || map[cord.Item1][cord.Item2].sides[2] == SideType.connector && map[cord.Item1][cord.Item2].sides[0] == SideType.connector)
        {
            map[cord.Item1][cord.Item2].type = 'L';
            needRemove.Add(cord);
            isItDone = true;
            updateSide(cord.Item1, cord.Item2, Direction.up, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.down, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.right, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.left, SideType.closed);
            continue;
        }
        //Then look if it is 'F'
        if (map[cord.Item1][cord.Item2].sides[0] == SideType.closed && map[cord.Item1][cord.Item2].sides[3] == SideType.closed
        || map[cord.Item1][cord.Item2].sides[2] == SideType.connector && map[cord.Item1][cord.Item2].sides[1] == SideType.connector)
        {
            map[cord.Item1][cord.Item2].type = 'F';
            needRemove.Add(cord);
            isItDone = true;
            updateSide(cord.Item1, cord.Item2, Direction.up, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.down, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.right, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.left, SideType.closed);
            continue;
        }
        //Then look if it is '7'
        if (map[cord.Item1][cord.Item2].sides[0] == SideType.closed && map[cord.Item1][cord.Item2].sides[2] == SideType.closed
        || map[cord.Item1][cord.Item2].sides[1] == SideType.connector && map[cord.Item1][cord.Item2].sides[3] == SideType.connector)
        {
            map[cord.Item1][cord.Item2].type = '7';
            needRemove.Add(cord);
            isItDone = true;
            updateSide(cord.Item1, cord.Item2, Direction.up, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.down, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.right, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.left, SideType.connector);
            continue;
        }
        //Then look if it is 'J'
        if (map[cord.Item1][cord.Item2].sides[2] == SideType.closed && map[cord.Item1][cord.Item2].sides[1] == SideType.closed
        || map[cord.Item1][cord.Item2].sides[0] == SideType.connector && map[cord.Item1][cord.Item2].sides[3] == SideType.connector)
        {
            map[cord.Item1][cord.Item2].type = 'J';
            needRemove.Add(cord);
            isItDone = true;
            updateSide(cord.Item1, cord.Item2, Direction.up, SideType.connector);
            updateSide(cord.Item1, cord.Item2, Direction.down, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.right, SideType.closed);
            updateSide(cord.Item1, cord.Item2, Direction.left, SideType.connector);
            continue;
        }
    }
    foreach ((int, int) cord in needRemove)
    {
        notDone.Remove(cord);
    }
    needRemove.Clear();
    Console.Write(isItDone);
}
Console.WriteLine();


//debug
/*for (int i = 0; i < map.Length; i++)
{
    for (int j = 0; j < map[i].Length; j++)
    {
        //Console.WriteLine("{0},{1},{2},{3}", map[i][j].sides[0], map[i][j].sides[1], map[i][j].sides[2], map[i][j].sides[3]);
        Console.Write(map[i][j].type);
    }
    Console.WriteLine();
}*/

Console.WriteLine(notDone.Count);

Int64 count = 0;
for (int i = 0; i < map.Length; i++)
{
    for (int j = 0; j < map[i].Length; j++)
    {
        char temp = map[i][j].type;
        //DEBUG
        switch (temp)
        {
            case '|': Console.Write("║"); break;
            case '#': Console.Write("#"); break;
            case '.': Console.Write("."); break;
            case '-': Console.Write("═"); break;
            case 'F': Console.Write("╔"); break;
            case '7': Console.Write("╗"); break;
            case 'L': Console.Write("╚"); break;
            case 'J': Console.Write("╝"); break;
            default:
                break;
        }

        if (temp == '#' || temp == '.')
        {
            continue;
        }
        Int64 factor = (1 + i + j * 1000);
        switch (temp)
        {
            case '|': count += factor * 2; break;
            case '-': count += factor * 3; break;
            case 'F': count += factor * 5; break;
            case '7': count += factor * 7; break;
            case 'L': count += factor * 11; break;
            case 'J': count += factor * 13; break;
            default:
                break;
        }
    }
    Console.WriteLine("");
}
Console.WriteLine(count);

int updateSide(int x, int y, Direction dir, SideType sType)
{
    switch (dir)
    {
        case Direction.up: x--; break;
        case Direction.down: x++; break;
        case Direction.right: y++; break;
        case Direction.left: y--; break;
    }

    if (x < 0 || x >= lines.Length || y < 0 || y >= lines[0].Length)
    {
        return 1;
    }

    SideType[] temp = map[x][y].sides;

    int where = 0;
    switch (dir)
    {
        case Direction.up:
            where = 1;
            break;
        case Direction.down:
            where = 0;
            break;
        case Direction.right:
            where = 3;
            break;
        case Direction.left:
            where = 2;
            break;
        default:
            break;
    }
    temp[where] = sType;
    map[x][y].sides = temp;
    return 0;
}

//this is for the '.'
SideType whatIsSideType(Direction dir, int x, int y)
{
    switch (dir)
    {
        case Direction.up:
            if (x == 0)
            {
                return SideType.closed;
            }
            if (x > 0)
            {
                char sideChar = map[x - 1][y].type;
                if (sideChar == '#' || sideChar == 'L' || sideChar == 'J' || sideChar == '-')
                {
                    return SideType.closed;
                }
                else if (sideChar == 'F' || sideChar == '|' || sideChar == '7')
                {
                    return SideType.connector;
                }
            }
            return SideType.open;

        case Direction.down:
            if (x == lines.Length - 1)
            {
                return SideType.closed;
            }
            if (x < lines.Length - 1)
            {
                char sideChar = map[x + 1][y].type;
                if (sideChar == '#' || sideChar == 'F' || sideChar == '7' || sideChar == '-')
                {
                    return SideType.closed;
                }
                else if (sideChar == 'L' || sideChar == '|' || sideChar == 'J')
                {
                    return SideType.connector;
                }
            }
            return SideType.open;

        case Direction.right:
            if (y == lines[0].Length - 1)
            {
                return SideType.closed;
            }
            if (y < lines[0].Length - 1)
            {
                char sideChar = map[x][y + 1].type;
                if (sideChar == '#' || sideChar == 'L' || sideChar == 'F' || sideChar == '|')
                {
                    return SideType.closed;
                }
                else if (sideChar == 'J' || sideChar == '-' || sideChar == '7')
                {
                    return SideType.connector;
                }
            }
            return SideType.open;

        case Direction.left:
            if (y == 0)
            {
                return SideType.closed;
            }
            if (y > 0)
            {
                char sideChar = map[x][y - 1].type;
                if (sideChar == '#' || sideChar == 'J' || sideChar == '7' || sideChar == '|')
                {
                    return SideType.closed;
                }
                else if (sideChar == 'F' || sideChar == '-' || sideChar == 'L')
                {
                    return SideType.connector;
                }
            }
            return SideType.open;
        default:
            break;
    }
    return SideType.open;
}
enum Direction
{
    up,
    down,
    right,
    left
}
enum SideType
{
    open,
    closed,
    connector,
}
class Component
{
    public char type;
    public SideType[] sides = new SideType[4];

    public SideType this[Direction dir]
    {
        get => sides[(int)dir];
        set => sides[(int)dir] = value;
    }
    public Component(char type/*, SideType up, SideType down, SideType right, SideType left*/)
    {
        this.type = type;
        /*sides[(int)Direction.up] = up;
        sides[(int)Direction.down] = down;
        sides[(int)Direction.right] = right;
        sides[(int)Direction.left] = left;*/
    }
}
