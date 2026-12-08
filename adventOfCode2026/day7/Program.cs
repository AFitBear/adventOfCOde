using System.ComponentModel.Design.Serialization;

Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");

Dictionary<string, (int, int)> table = new Dictionary<string, (int, int)>();

Dictionary<string, List<string[]>> instructs = new Dictionary<string, List<string[]>>();

for (int i = 0; i < lines.Length; i++)
{
    string[] Aline = lines[i].Split(" ");
    if (Aline.Length == 4)
    {
        //Console.WriteLine(Aline[0]);
        table.Add(Aline[0], (int.Parse(Aline[3].Split(",")[0]), int.Parse(Aline[3].Split(",")[1])));
        Console.WriteLine("{1}:{0},", Aline[0], table[Aline[0]]);
    }
    else
    {
        if (!instructs.ContainsKey(Aline[0]))
        {
            instructs.Add(Aline[0], new List<string[]>());
        }

        instructs[Aline[0]].Add(Aline);

        //adding the different things of between instructions
        if (Aline.Length == 6)
        {
            if (!instructs.ContainsKey(Aline[3]))
            {
                instructs.Add(Aline[3], new List<string[]>());
            }
            instructs[Aline[3]].Add(new string[3] { Aline[3], Aline[5], Aline[0] });//make line

            if (!instructs.ContainsKey(Aline[5]))
            {
                instructs.Add(Aline[5], new List<string[]>());
            }
            instructs[Aline[5]].Add(new string[3] { Aline[5], Aline[3], Aline[0] });//make line

        }
        if (Aline.Length == 5)
        {
            if (!instructs.ContainsKey(Aline[4]))
            {
                instructs.Add(Aline[4], new List<string[]>());
            }
            instructs[Aline[4]].Add(new string[4] { Aline[4], Aline[0], Aline[2].Split(",")[0], Aline[2].Split(",")[1] });//make 
        }
    }
}

int Count = 0;
while (Count < 100)
{
    //Console.WriteLine(instructs.Count);

    foreach (KeyValuePair<string, List<string[]>> entry in instructs)
    {
        foreach (string[] item in entry.Value)
        {
            //Console.WriteLine(entry.Value.Count);
            switch (item.Length)
            {
                case 5:
                    if (table.ContainsKey(item[4]))
                    {
                        (int x, int y) = table[item[4]];
                        /*(int xAdd, int yAdd)*/
                        string[] yes = item[2].Split(",");
                        int xAdd = int.Parse(yes[0]);
                        int yAdd = int.Parse(yes[1]);
                        if (table.ContainsKey(item[0]))
                        {
                            continue;
                        }
                        table.Add(item[0], (x + xAdd, y + yAdd));
                        //instructs[item[0]].Clear();
                        Console.WriteLine("{1}:{0}", item[0], table[item[0]]);
                        instructs.Remove(item[0]);
                    }
                    continue;
                case 6:
                    if (table.ContainsKey(item[3]) && table.ContainsKey(item[5]))
                    {
                        (int x1, int y1) = table[item[3]];
                        (int x2, int y2) = table[item[5]];
                        int xMiddlevalue = (x1 + x2) / 2;
                        int yMiddlevalue = (y1 + y2) / 2;
                        if (table.ContainsKey(item[0]))
                        {
                            continue;
                        }
                        table.Add(item[0], (xMiddlevalue, yMiddlevalue));
                        Console.WriteLine("{1}:{0}", item[0], table[item[0]]);
                        instructs.Remove(item[0]);
                    }
                    continue;
                case 3:
                    if (table.ContainsKey(item[1]) && table.ContainsKey(item[2]))
                    {

                        (int x1, int y1) = table[item[1]];//this is a
                        (int x2, int y2) = table[item[2]];//this is b
                        int x = (x2 - x1) * 2 + x2;
                        int y = (y2 - y1) * 2 + y2;
                        if (table.ContainsKey(item[0]))
                        {
                            continue;
                        }
                        table.Add(item[0], (x, y));
                        Console.WriteLine("{1}:{0}", item[0], table[item[0]]);
                        instructs.Remove(item[0]);
                    }
                    continue;
                case 4:
                    if (table.ContainsKey(item[1]))
                    {
                        (int x1, int y1) = table[item[1]];//this is a
                        int x2 = int.Parse(item[2]);
                        int y2 = int.Parse(item[3]);
                        int x = x1 - x2;
                        int y = y1 - y2;
                        if (table.ContainsKey(item[0]))
                        {
                            continue;
                        }
                        table.Add(item[0], (x, y));
                        Console.WriteLine("{1}:{0}", item[0], table[item[0]]);
                        instructs.Remove(item[0]);
                    }
                    continue;
                default:
                    break;
            }
        }

    }
    Count++;
}

//now we only make between thing where we dont have the value of the between thing

foreach (KeyValuePair<string, List<string[]>> entry in instructs)
{
    Console.WriteLine(entry.Key);
}
Console.WriteLine(instructs.Count);
if (table.ContainsKey("SHOVEL"))
{
    Console.WriteLine("Shovel:{0}", table["SHOVEL"]);
}



if (table.ContainsKey("X"))
{
    Console.WriteLine("X:{0}", table["X"]);
}


/*foreach (KeyValuePair<string, (int, int)> entry in table)
{
    //Console.WriteLine(instructs.Count);
    if (instructs.ContainsKey(entry.Key))
    {
        instructs[entry.Key].Clear();
    }
    if (entry.Value.Length == 4)
    {
        Console.WriteLine("YAY");
    }
}*/

