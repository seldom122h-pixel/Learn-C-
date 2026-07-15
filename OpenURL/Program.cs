using System.Diagnostics;

void OpenPython()
{
    Process.Start("cmd", "/c start https://www.python.org");
}
void OpenCPP()
{
    Process.Start("cmd", "/c start https://isocpp.org");
}
void OpenJava()
{
    Process.Start("cmd", "/c start https://www.java.com/ru/");
}

Console.Write("Что открыть? Python(1) / C++(2) / Java(3) : ");
int cmd = Convert.ToInt32(Console.ReadLine());

switch (cmd){

    case 1:
        OpenPython();
        break;
    case 2:
        OpenCPP();
        break;
    case 3:
        OpenJava();
        break;
    default:
        Console.WriteLine("Выберите 1/2/3!");
        break;

}
