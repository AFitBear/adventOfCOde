int.Parse("-3");
Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");


int.Parse("-3");

Int64 acc = 2026;
foreach (string line in lines)
{
    string[] temps = line.Split(" ");
    if (temps.Length == 9)
    {
        if (temps[7] == "<")
        {
            if (acc > Int64.Parse(temps[8]))
            {
                continue;
            }
        }
        else
        {
            if (acc < Int64.Parse(temps[8]))
            {
                continue;
            }
        }
    }
    if (temps[3] == "+")
    {
        acc = acc + Int64.Parse(temps[4]);
    }
    else
    {
        acc = Int64.Parse(temps[2]) - acc;
    }
    Console.WriteLine("{0},{1},{2},{3},{4}");
}

Console.WriteLine(acc);

UInt64 count = 0;
for (Int64 i = 8000000; i < 8523190; i++)
{
    Int64 ac = i;
    foreach (string line in lines)
    {
        string[] temps = line.Split(" ");
        if (temps.Length == 9)
        {
            if (temps[7] == "<")
            {
                if (ac > Int64.Parse(temps[8]))
                {
                    continue;
                }
            }
            else
            {
                if (ac < Int64.Parse(temps[8]))
                {
                    continue;
                }
            }
        }
        if (temps[3] == "+")
        {
            ac = ac + Int64.Parse(temps[4]);
        }
        else
        {
            ac = Int64.Parse(temps[2]) - ac;
        }
        //Console.WriteLine("{0},{1},{2},{3},{4}");
    }
    if (ac == 2026)
    {
        count++;
        Console.Write(count);
    }
    if (i % 10000 == 0)
    {
        Console.WriteLine(i);
    }
}

//int ParseOrDefault
