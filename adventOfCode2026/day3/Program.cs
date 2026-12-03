Console.WriteLine("Hello, World!");
string[] lines = File.ReadAllLines("input1.txt");
int size = lines[0].Length;
Console.WriteLine(size);

char[][] map = new char[size][]; //square is true 
for (int i = 0; i < size; i++)
{
    map[i] = new char[size];
}
int row_count = 0;
int col_count = 0;
foreach (string line in lines)
{
    foreach (char key in line)
    {
        map[row_count][col_count] = key;
        col_count++;
        //Console.Write(key);
    }
    col_count = 0;
    row_count++;
}

int counter = 0;

for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        //Console.Write(map[i][j]);
        if (map[i][j] == '#')
        {
            for (int k = 1; k < size - i; k++)//we start the colum from 1 as if it is 0 then it matches itself
            {
                for (int l = 0; l < Math.Min(size - i, size - j/*-1*/); l++)//4+1 //size-i, size-j, beskytter mod bunden og kanten
                {
                    if (i + k >= size || j + l >= size || i + l >= size || j - k >= size || i + k + l >= size || j + l - k >= size || j - k < 0 || j + l - k < 0)//test
                    {
                        continue;
                    }//test
                    if (map[i + k/*1*/][j + l/*3*/] == '#')
                    {
                        if (map[i + l][j - k] == '#')
                        {
                            if (map[i + k/*1*/+ l][j + l/*3*/- k] == '#')
                            {
                                counter++;
                            }
                        }
                    }
                }
            }
        }
    }
}

//this commented code solves part1
/*for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        Console.Write(map[i][j]);
        if (map[i][j] == '#')
        {
            for (int k = 1; k < Math.Min(size - i, size - j); k++)
            {
                if (map[i][j] == '#' &&
                    map[i][j + k] == '#' &&
                    map[i + k][j + k] == '#' &&
                    map[i + k][j] == '#')
                {
                    counter++;
                }
            }
        }
    }
}*/
Console.WriteLine("\nmambo");
Console.WriteLine(counter);
