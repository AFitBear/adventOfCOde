Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");

Dictionary<int, List<int>> map = new Dictionary<int, List<int>>();
foreach (string line in lines)
{
    string[] templine = line.Split("-")[1].Split(",");
    string current = line.Split("-")[0];

    //Console.Write("{0}:", current);//
    foreach (string number in templine)
    {
        if (!map.ContainsKey(int.Parse(current)))
        {
            //Console.Write("{0}:", number);//
            map.Add(int.Parse(current), new List<int> { int.Parse(number) });
        }
        else
        {
            //Console.Write("{0}:", number);//
            map[int.Parse(current)].Add(int.Parse(number));
        }
    }
    //Console.WriteLine("");//

    foreach (string item in templine)
    {
        if (!map.ContainsKey(int.Parse(item)))
        {
            map.Add(int.Parse(item), new List<int> { int.Parse(current) });
        }
        else
        {
            map[int.Parse(item)].Add(int.Parse(current));
        }
    }
}

//Console.WriteLine("debugger:{0}", map[7][0]);

/*foreach (int item in map.Keys)
{
    Console.Write("{0}:", item);
    foreach (int item2 in map[item])
    {
        Console.Write("{0},", item2);
    }
    Console.WriteLine("");
}*/

//Console.WriteLine("we be algorithm");
List<int> remover = new List<int>();
int midder = 0;
while (true)
{
    //Console.WriteLine(map.Count);
    if (map.Count < 2)
    {
        foreach (int item in map.Keys)
        {
            midder = item;
        }
        break;
    }
    foreach (int connections in map.Keys)
    {
        if (map[connections].Count < 3)
        {
            remover.Add(connections);
            map.Remove(connections);
        }
    }
    foreach (int connections in map.Keys)
    {
        foreach (int removedInt in remover)
        {
            if (map[connections].Contains(removedInt))
            {
                map[connections].Remove(removedInt);
            }
        }
    }


}
Console.WriteLine(midder);
