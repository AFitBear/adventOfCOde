using System.Collections;

Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");
Dictionary<int, int> table = new Dictionary<int, int>();

int temp;
foreach (string line in lines)
{
    temp = Int32.Parse(line);
    if (table.ContainsKey(temp))
    {
        table[temp] = table[temp] + 1;
    }
    else
    {
        table[temp] = 1;
    }
    //Console.WriteLine(temp);

}
List<(int, int)> ValueKeyList = table.Select(kvp => (kvp.Value, kvp.Key)).ToList();
ValueKeyList.Sort();
ValueKeyList.Reverse();
//Console.WriteLine("{0},{1},{2}", ValueKeyList[0].Item2, ValueKeyList[1].Item2, ValueKeyList[2].Item2);
Int64 answerPart1 = ValueKeyList[0].Item2 * ValueKeyList[1].Item2 * ValueKeyList[2].Item2;
Console.WriteLine(answerPart1);

ValueKeyList.Reverse();
Int64 answerPart2 = ValueKeyList[0].Item2 * ValueKeyList[1].Item2 * ValueKeyList[2].Item2;
Console.WriteLine(answerPart2);