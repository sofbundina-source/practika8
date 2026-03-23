//задание 1
Console.WriteLine("Введите пароль:");
string password = Console.ReadLine();

int diggit = 0;
int upper = 0;
int symbol = 0;

for (int i = 0; i < password.Length; i++)
{
    // цифра
    if (password[i] >= '0' && password[i] <= '9')
        diggit = 1;

    // буква
    if (password[i] >= 'A' && password[i] <= 'Z')
        upper = 1;

    // спец символ
    if (password[i] == '!' || password[i] == '@' || password[i] == '#')
        symbol = 1;
}
// проверка
if (password.Length >= 8 && diggit == 1 && upper == 1 && symbol == 1)
    Console.WriteLine("Пароль надежный");
else
    Console.WriteLine("Пароль слабый");

// задание 2
Console.WriteLine("Введите нечетное число:");
int n = Convert.ToInt32(Console.ReadLine());

char[,] arr = new char[n, n];

//пробелы
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        arr[i, j] = ' ';
    }
}

int center = n / 2;

//ромб
for (int i = 0; i < n; i++)
{
    int distance;

    if (i <= center)
        distance = center - i;
    else
        distance = i - center;

    int start = distance;
    int end = n - distance - 1;

    for (int j = start; j <= end; j++)
    {
        arr[i, j] = '@';
    }
}
// вывод
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.Write(arr[i, j]);
    }
    Console.WriteLine();
}
// задание 3
Random random = new Random();

string answer = "yes";

while (answer == "yes")
{
    int number = random.Next(1, 101);
    int count = 0;
    int number_imput = 0;

    while (number_imput != number)
    {
        Console.WriteLine("Введите число от 1 до 100:");
        number_imput = Convert.ToInt32(Console.ReadLine());

        if (number_imput < 1 || number_imput > 100)
        {
            Console.WriteLine("Ошибка");
            continue;
        }

        count++;

        if (number_imput < number)
            Console.WriteLine("Больше");
        else if (number_imput > number)
            Console.WriteLine("Меньше");
        else
            Console.WriteLine("Угадал!");
    }

    Console.WriteLine("Количетсво попыток: " + count);

    Console.WriteLine("Играть еще? yes/on");
    answer = Console.ReadLine();
}
