using Tyuiu.RozumVA.Sprint3.Task7.V5.Lib;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #3                                                               *");
Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                *");
Console.WriteLine("* Задание #7                                                              *");
Console.WriteLine("* Вариант #5                                                              *");
Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
Console.WriteLine("***************************************************************************");

int startValue = -5;
int stopValue = 5;

DataService ds = new DataService();
double[] valueArray = ds.GetMassFunction(startValue, stopValue);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("+----------+----------+");
Console.WriteLine("|    X     |   f(x)   |");
Console.WriteLine("+----------+----------+");
for (int i = 0; i < valueArray.Length; i++)
{
    Console.WriteLine("|{0,5:d}     |  {1,6:f2}  |", startValue + i, valueArray[i]);
}
Console.WriteLine("+----------+----------+");