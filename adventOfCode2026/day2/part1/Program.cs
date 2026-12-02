Console.WriteLine("Hello, World!");
string lines = File.ReadAllText("input1.txt");
Dictionary<string, int> table = new Dictionary<string, int>();
table.Add("ro", 1);
table.Add("ry", 2);
table.Add("rg", 3);
table.Add("rb", 4);
table.Add("rv", 5);
table.Add("rr", 6);

table.Add("oy", 1);
table.Add("og", 2);
table.Add("ob", 3);
table.Add("ov", 4);
table.Add("or", 5);
table.Add("oo", 6);

table.Add("yg", 1);
table.Add("yb", 2);
table.Add("yv", 3);
table.Add("yr", 4);
table.Add("yo", 5);
table.Add("yy", 6);

table.Add("gb", 1);
table.Add("gv", 2);
table.Add("gr", 3);
table.Add("go", 4);
table.Add("gy", 5);
table.Add("gg", 6);

table.Add("bv", 1);
table.Add("br", 2);
table.Add("bo", 3);
table.Add("by", 4);
table.Add("bg", 5);
table.Add("bb", 6);

table.Add("vr", 1);
table.Add("vo", 2);
table.Add("vy", 3);
table.Add("vg", 4);
table.Add("vb", 5);
table.Add("vv", 6);

string current = "r";
string temp_combination;
Int64 count = 0;

int[] myArray = [0, 0, 0, 0, 0, 0];

foreach (char code in lines.ToString())
{
    switch (code)
    {
        case 'r':
            myArray[0] = myArray[0] + 1;
            break;
        case 'o':
            myArray[1] = myArray[1] + 1;
            break;
        case 'y':
            myArray[2] = myArray[2] + 1;
            break;
        case 'g':
            myArray[3] = myArray[3] + 1;
            break;
        case 'b':
            myArray[4] = myArray[4] + 1;
            break;
        case 'v':
            myArray[5] = myArray[5] + 1;
            break;
        default:
            break;
    }
    temp_combination = current + code;
    count += table[temp_combination];
    current = code.ToString();
}
string newerLine = new string('r', myArray[5]) + new string('v', myArray[4]) + new string('b', myArray[3]) + new string('g', myArray[2]) + new string('y', myArray[1]) + new string('o', myArray[0]);

Console.WriteLine(count);

count = 0;

foreach (char code in newerLine)
{
    temp_combination = current + code;
    count += table[temp_combination];
    current = code.ToString();
}
Console.WriteLine(count);