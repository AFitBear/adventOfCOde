using System.Diagnostics.Metrics;

Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");

List<char[][]> maps = new List<char[][]>();
List<int> howMany = new List<int>();

int rowCount = 0;
for (int i = 0; i < lines.Length; i++)
{
    if (lines[i].Length == 0)
    {
        howMany.Add(rowCount);
        rowCount = 0;
    }
    else
    {
        rowCount++;
    }
}
howMany.Add(rowCount);

int k = 0;
foreach (int counter in howMany)
{
    char[][] temp = new char[counter][];
    //initilaze all the temp array
    for (int i = 0; i < counter; i++)
    {
        Console.WriteLine("{0},{1}", i, k);
        temp[i] = new char[lines[i + k].Length];
    }

    for (int i = 0; i < counter; i++)//lines.Length; i++)
    {
        for (int j = 0; j < lines[i + k].Length; j++)
        {
            Console.WriteLine("{0},{1}", i, k);
            temp[i][j] = lines[i + k][j];
        }
    }
    maps.Add(temp);
    k += counter + 1;
}
//DEBUG PRINTS THE WHOLE INPUT
foreach (char[][] map in maps)
{
    for (int i = 0; i < map.Length; i++)
    {
        for (int j = 0; j < map[i].Length; j++)
        {
            Console.Write(map[i][j]);
        }
        Console.WriteLine("");
    }
    Console.WriteLine("");
}
//
foreach (char[][] map in maps)
{
    for (int j = 0; j < map.Length; j++)
    {
        char myChar = map[1][j];
        if (map[1][j] == '@')
        {
            BFS(1, j, map);
        }
    }
    /*for (int i = 0; i < map.Length; i++)
    {
        for (int j = 0; j < map[i].Length; j++)
        {
            if (map[i][j] == '@')
            {
                BFS(i, j, map);
            }
        }
    }*/
}


Console.WriteLine("Sizes:");
foreach (int item in howMany)
{
    Console.WriteLine(item);
}
Console.WriteLine("how many maps?:{0}", howMany.Count);

int BFS(int y, int x, char[][] map)
{
    int count = 0;
    List<(int, int)> exploredList = new List<(int, int)>();
    List<((int, int), int)> toDoList = new List<((int, int), int)>();
    exploredList.Add((x, y));
    toDoList.Add(((x, y), 0));

    while (toDoList.Count > 0)
    {
        ((int, int), int) current = toDoList.ElementAt(0);
        toDoList.RemoveAt(0);
        //checks if current is the good one
        /*Console.WriteLine("{0},{1}", current.Item1.Item1, current.Item1.Item2);
        if (current.Item1.Item1 == 9 && current.Item1.Item2 == 1)
        {
            Console.WriteLine("{0},{1}", map.Length, map[0].Length);
        }*/
        if (map[current.Item1.Item1][current.Item1.Item2] == 'S')
        {
            Console.WriteLine(current.Item2);
            return current.Item2;
        }

        if (map[current.Item1.Item1 - 1][current.Item1.Item2] != '#' && !exploredList.Contains((current.Item1.Item1 - 1, current.Item1.Item2)))
        {
            toDoList.Add(((current.Item1.Item1 - 1, current.Item1.Item2), current.Item2 + 1));
            exploredList.Add((current.Item1.Item1 - 1, current.Item1.Item2));
        }
        if (map[current.Item1.Item1 + 1][current.Item1.Item2] != '#' && !exploredList.Contains((current.Item1.Item1 + 1, current.Item1.Item2)))
        {
            toDoList.Add(((current.Item1.Item1 + 1, current.Item1.Item2), current.Item2 + 1));
            exploredList.Add((current.Item1.Item1 + 1, current.Item1.Item2));
        }
        if (map[current.Item1.Item1][current.Item1.Item2 - 1] != '#' && !exploredList.Contains((current.Item1.Item1, current.Item1.Item2 - 1)))
        {
            toDoList.Add(((current.Item1.Item1, current.Item1.Item2 - 1), current.Item2 + 1));
            exploredList.Add((current.Item1.Item1, current.Item1.Item2 - 1));
        }
        if (map[current.Item1.Item1][current.Item1.Item2 + 1] != '#' && !exploredList.Contains((current.Item1.Item1, current.Item1.Item2 + 1)))
        {
            toDoList.Add(((current.Item1.Item1, current.Item1.Item2 + 1), current.Item2 + 1));
            exploredList.Add((current.Item1.Item1, current.Item1.Item2 + 1));
        }
    }
    Console.WriteLine("bad");
    return count;
}
