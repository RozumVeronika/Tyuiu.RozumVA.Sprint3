using Tyuiu.RozumVA.Sprint3.Task6.V21.Lib;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #3                                                               *");
Console.WriteLine("* Тема: Обработка целочисленной информации                                *");
Console.WriteLine("* Задание #6                                                              *");
Console.WriteLine("* Вариант #21                                                             *");
Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
Console.WriteLine("***************************************************************************");

int startValue = 19;
int stopValue = 30;

DataService ds = new DataService();
int res = ds.GetSumTheDivisors(startValue, stopValue);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine(res);