Console.WriteLine("Hello, World!");
//string[] lines = File.ReadAllLines("input1.txt");

int password_start = 1324;
string password = "scqtfwkp"; //also know as "seed"
int password_lenght = 16;

for (int i = 1; password.Length < password_start + password_lenght; i++)
{
    //Console.WriteLine(password);
    string tempString = password[(i - 1)..(i + i - 1)];
    for (int j = tempString.Length - 1; j >= 0; j--)
    {
        password += tempString[j];
    }
}
Console.WriteLine();
Console.WriteLine(password[(password_start - 1)..(password_start - 1 + password_lenght)]);

Int64 new_password_start = 100_000_000_000_000 /*+Convert.ToInt64(password_start)*/;

password = "scqtfwkp";
char[] result = new char[password_lenght];
for (int offset = 0; offset < password_lenght; offset++)
{
    result[offset] = GetCharAt(password, new_password_start - 1 + offset);
}

Console.WriteLine(new string(result));

static char GetCharAt(string seed, long pos)
{
    int len0 = seed.Length;
    while (pos >= len0)
    {
        long d = pos - len0;
        // Find step i where start_i = len0 + i*(i-1)/2 <= pos
        long i = (long)((1.0 + Math.Sqrt(1.0 + 8.0 * d)) / 2.0);
        while (len0 + (i * (i - 1)) / 2 > pos) i--;
        while (len0 + ((i + 1) * i) / 2 <= pos) i++;

        long startOfStep = len0 + (i * (i - 1)) / 2;
        long k = pos - startOfStep;

        // Map backward to the source index before reversal
        pos = (2 * i - 2) - k;
    }

    return seed[(int)pos];
}
Console.WriteLine(result);