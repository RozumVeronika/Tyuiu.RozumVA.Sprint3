using Tyuiu.RozumVA.Sprint3.Task0.V18.Lib;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #3                                                               *");
Console.WriteLine("* Тема: Оператор цикла for                                                *");
Console.WriteLine("* Задание #0                                                              *");
Console.WriteLine("* Вариант #18                                                             *");
Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
Console.WriteLine("***************************************************************************");

int value = 1;
int startValue = 1;
int stopValue = 6;

DataService ds = new DataService();
double res = ds.GetMultiplySeries(value, startValue, stopValue);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine(res);