using Tyuiu.RozumVA.Sprint3.Task4.V29.Lib;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #3                                                               *");
Console.WriteLine("* Тема: Использование операторов continue и break в циклах                *");
Console.WriteLine("* Задание #4                                                              *");
Console.WriteLine("* Вариант #29                                                             *");
Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
Console.WriteLine("***************************************************************************");

int startValue = -5;
int stopValue = 5;

DataService ds = new DataService();
double res = ds.Calculate(startValue, stopValue);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine(res);