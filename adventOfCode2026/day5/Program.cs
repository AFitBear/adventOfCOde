Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");

string[] buttons = lines[0].Split(" ").Append("[m]").ToArray();

int sum = 0;
//string display = "0";
//unitTest();

foreach (string button in buttons)
{
    Console.WriteLine(button);
}
HashSet<int> mySet = new HashSet<int>();

foreach (string button1 in buttons)
{
    foreach (string button2 in buttons)
    {
        foreach (string button3 in buttons)
        {
            string[] tempArray = [button1, button2, button3];
            string temp = "0";
            if (button1 == "[m]")
            {
                tempArray[1] = "GG";
                tempArray[2] = "GG";
            }
            if (tempArray[1] == "[m]")
            {
                tempArray[2] = "gg";
            }
            foreach (string buttonFinal in tempArray)
            {
                switch (buttonFinal)
                {
                    case "[*9]": temp = Convert.ToString(int.Parse(temp) * 9); break;//
                    case "[oct]": temp = octal(temp); break;//
                    case "[1->9]": temp = replace(temp, '1', '9'); break;
                    case "[bksp]": temp = backspacer(temp); break;
                    case "[/2]": temp = Convert.ToString(int.Parse(temp) / 2/*Math.Floor(int.Parse(temp) / 2.0)*/); break;
                    case "[9]": temp = temp + "9"; break;
                    case "[0->6]": temp = replace(temp, '0', '6'); break;
                    case "[4]": temp = temp + "4"; break;
                    case "[*5]": temp = Convert.ToString(int.Parse(temp) * 5); break;
                    default: break;
                }
            }
            /*if (temp != "0")
            {
                Console.WriteLine("temp:{0}, {1}, {2}, {3}", temp, tempArray[0], tempArray[1], tempArray[2]);
            }*/
            mySet.Add(int.Parse(temp));
            //sum += int.Parse(temp);
        }
    }
    //Console.WriteLine(sum);
}

foreach (int tempcount in mySet)
{
    sum += tempcount;
}

Console.WriteLine(sum);

string backspacer(string number)
{//removes that last char of the string
    if (number.Length == 1)
    {
        return "0";
    }

    number = number.Remove(number.Length - 1);
    return number;
}

string replace(string number, char with, char returnerchar)
{
    //string temp = Convert.ToString(number);
    number = number.Replace(with, returnerchar);
    return number;
}

string octal(string number) => Convert.ToString(int.Parse(number), 8);


//PART 2
HashSet<int> newSet = new HashSet<int>();

recurForeach("0", 0);

int count = 0;
foreach (int tempcount in newSet)
{
    count += tempcount;
}
Console.WriteLine(count);


void recurForeach(string number, int depth)
{
    if (depth == 8)
    {
        newSet.Add(int.Parse(number));
        return;
    }
    foreach (string button in buttons)
    {
        if (button == "[m]")
        {
            newSet.Add(int.Parse(number));
            continue;
        }
        string checkNumber = number;
        if (number == "0" && button != "[9]" && button != "[oct]" && button == "[4]" && button != "[0->6]")
        {
            continue;
        }
        else
        {
            switch (button)
            {
                case "[*9]": checkNumber = Convert.ToString(int.Parse(number) * 9); break;//
                case "[oct]": checkNumber = octal(number); break;//
                case "[1->9]": checkNumber = replace(number, '1', '9'); break;
                case "[bksp]": checkNumber = backspacer(number); break;
                case "[/2]": checkNumber = Convert.ToString(int.Parse(number) / 2/*Math.Floor(int.Parse(number) / 2.0)*/); break;
                case "[9]": checkNumber = appender(number, 9); break;
                case "[0->6]": checkNumber = replace(number, '0', '6'); break;
                case "[4]": checkNumber = appender(number, 4); break;
                case "[*5]": checkNumber = Convert.ToString(int.Parse(number) * 5); break;
                default: break;
            }
        }
        if (checkNumber.Length > 4)
        {
            newSet.Add(int.Parse(number));
            continue;
        }
        if (newSet.Contains(int.Parse(checkNumber)))
        {
            continue;
        }
        recurForeach(checkNumber, depth + 1);
    }
    //newSet.Add(int.Parse(number));
}

string appender(string number, int extra)
{
    if (number == "0")
    {
        return Convert.ToString(extra);
    }
    else
    {
        return number + Convert.ToString(extra);
    }
}
/*void unitTest()
{
    Console.WriteLine("now with 0");

    string testInt = "0";
    //Console.WriteLine(appender(testInt, "1"));
    Console.WriteLine(testInt + "9");
    Console.WriteLine(replace(testInt, '0', '2'));
    Console.WriteLine(replace(testInt, '2', '3'));
    Console.WriteLine(backspacer(testInt));
    Console.WriteLine(octal(testInt));

    Console.WriteLine("now with 2");
    testInt = "2";
    //Console.WriteLine(appender(testInt, "1"));
    Console.WriteLine(testInt + "9");
    Console.WriteLine(replace(testInt, '0', '2'));
    Console.WriteLine(replace(testInt, '2', '3'));
    Console.WriteLine(backspacer(testInt));
    Console.WriteLine(octal(testInt));

    Console.WriteLine("now with 32");
    testInt = "32";
    //Console.WriteLine(appender(testInt, "1"));
    Console.WriteLine(testInt + "9");
    Console.WriteLine(replace(testInt, '0', '2'));
    Console.WriteLine(replace(testInt, '2', '3'));
    Console.WriteLine(backspacer(testInt));
    Console.WriteLine(octal(testInt));
    Console.WriteLine("EXTRA");
    Console.WriteLine(octal("123"));
    Console.WriteLine(octal("173"));

}*/