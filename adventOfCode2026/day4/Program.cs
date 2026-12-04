Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");
int instructCount = 0;

foreach (string line in lines)
{
    instructCount += HowManyForThisLine(line);
}
Console.WriteLine(instructCount);

string megaLine = "";
foreach (string line in lines)
{
    megaLine += line;
}
Console.WriteLine(HowManyForThisLine(megaLine));

//the good function. because it is written in c#
int HowManyForThisLine(string code)
{
    /*List<char> colorList = new List<char>();
    foreach (char mychar in code)
    {
        if (mychar != '?' && !colorList.Contains(mychar))
        {
            colorList.Add(mychar);
        }
    }
    if (colorList.Count < 2)
    {
        return 1;
    }*/
    //checks if there is a pair of colors, so i only need to instrict the pair
    /*bool hasColor = false;
    bool returnIf_pair = false;
    bool spaceAfterChar = false;
    foreach (char mychar in code)
    {
        if (mychar != '?')
        {
            if (!spaceAfterChar)
            {
                hasColor = true;
                returnIf_pair = true;
            }
            else
            {
                returnIf_pair = false;
                break;
            }
        }
        else
        {
            if (hasColor)
            {
                spaceAfterChar = true;
            }
        }
    }
    if (returnIf_pair)
    {
        return colorList.Count;
    }*/

    for (int modSize = 1; modSize < code.Length; modSize++)//goes through modulus size
    {
        bool gonna_pass = true;
        char[] pattern = new char[modSize]; // Store fixed char
        int pair;
        for (int i = 0; i < code.Length; i++)
        {
            if (code[i] == '?') continue;

            pair = i % modSize;

            if (pattern[pair] == '\0')
            {
                pattern[pair] = code[i];
            }
            else if (pattern[pair] != code[i])
            {
                // Conflicts with an earlier non-'?' char in the same bucket
                gonna_pass = false;
                break;
            }
        }
        if (gonna_pass)
        {
            return modSize;
        }
    }

    /*for (int i = 0; i < code.Length; i++)//goes through every char to see if it fits in with the mod if it can mod back to empty or same char
    {
        if (code[i] == '?')
        {
            continue;
        }
        //Console.WriteLine("Char{0},modChar{1}", code[i], code[i % modSize]);
        if (code[i] != '?' && code[i] != code[i % modSize])
        {
            gonna_pass = false;
        }
    }
    if (gonna_pass)
    {
        return modSize;
    }
}*/
    //Console.WriteLine(code);
    return code.Length;
}