Random rand = new Random();
int [] numbers = new int [rand.Next(3, 20)];
int iter = 0;

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = rand.Next(0, 100);
}

Console.WriteLine($"There are {numbers.Length} values in this list");

foreach (int number in numbers)
{
    iter++;

    if (iter < 6)
    {
        Console.Write($"{number},\t");
    }else
    {
        Console.Write($"\n{number},\t");
        iter = 1;
    }
}