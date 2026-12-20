/*
// For LOOP, that we know the variable counter
int i;
for (i = 0; i < 5; i++)
{
    if(i == 3){
        Console.WriteLine($"JUMP {i}");
        continue;
    }
    Console.WriteLine(i);
}
Console.WriteLine("Hello, C#!");
// For WHILE, that we want to run the loop with about condition
while(i >=5 && i <= 10){
    if (i % 2 == 0)
        Console.WriteLine($"{i} is even");
    else
        Console.WriteLine($"{i} is odd");
    if (i == 8) {
        Console.WriteLine("Break LOOP");
        break;
    }
    i++;
}
// For WHILE, that we want to run the loop with about condition but ever a one interaction is ready
do {
    if (i == 10)
        Console.WriteLine($"It is the LIMIT : {i}");
    else
        Console.WriteLine($"It out the LIMIT : {i}");
    i++;
} while(i<10);
//Read Lines
while (true) {
    String? message = Console.ReadLine();
    if (message == "exit")
        break;
    Console.WriteLine($"your message is {message}");
}
Random rand = new();
int secretNumber = rand.Next(1, 11);
while(true){
    Console.WriteLine($"EL NUMERO SECRETO : {secretNumber}");
    Console.WriteLine("Escribe un numero del 1 - 10:");
    String? messageUser = Console.ReadLine();
    String message = int.TryParse(messageUser, out int numberInput) ? $"Escribiste {numberInput}":"Ingresa un numero porfavor";
    Console.WriteLine(message);
    if (numberInput == secretNumber)
        break;
}
// Learn To Manage List and Array
// Array
string[] data = { "a", "b", "c"};
Console.WriteLine(data);
Console.WriteLine(data[0]);
Console.WriteLine(data.Length);
Console.WriteLine("ITEMS");
foreach (String i in data)
{
    Console.WriteLine($"{i}={data.IndexOf(i)}");
}
// List
List<string> dataList = ["a", "b", "c"];
Console.WriteLine(dataList);
// Same Length is Count
Console.WriteLine(dataList.Count);
// Add new value
Console.WriteLine(string.Join('-', dataList));
dataList.Add("d");
Console.WriteLine(string.Join('-', dataList));
Console.WriteLine(dataList.Count);
// Remove element
dataList.Remove("c");
Console.WriteLine(string.Join('-', dataList));
Console.WriteLine(dataList.Count);
// Access to element
Console.WriteLine(dataList[1]);
// Remove element of this index
dataList.RemoveAt(0);
Console.WriteLine(string.Join('-', dataList));
// Only Integers
List<int> integerList = [1,2,10,8];
Console.WriteLine(string.Join(',', integerList));
integerList.Sort();
Console.WriteLine(string.Join(',', integerList));
//GAME SCORES
List<int> scores = [];
while(true){
    string? messageUser = Console.ReadLine();
    string message = int.TryParse(messageUser, out int userNumber) ? "" : "Ingrese puntuaciones Gracias.";
    if (userNumber == -1)
        break;
    scores.Add(userNumber);
}
Console.WriteLine(string.Join('-', scores));
Console.WriteLine("=================");
Console.WriteLine("===BEST SCORES===");
Console.WriteLine("=================");
scores.Sort();
for(int i = 1, score = scores.Count-1; i <= 5; i++, score--){
    Console.WriteLine(scores[score]);
}
static void Saludar() {
    Console.WriteLine("Hola como estas");
}
static void SaludarName(string name = "Persona 1"){
    Console.WriteLine($"Hola {name}");
}
Saludar();
Console.WriteLine("Danos tu Nombre porfa");
string? name = Console.ReadLine();
SaludarName(name ?? "PERSONA 1");
SaludarName();
*/
using CalculadoraP = Calculator.Calculadora;
namespace Calculator{
    class Calculadora {
        public static int Add(int a, int b) => a+b;
        public static int Resto(int a, int b) => a-b;
        public static dynamic Mult(int a, int b) => a*b;
        public static dynamic Div(int a, int b) => a/b;
    }
}
class Program{
   public static void Main(){
       Console.WriteLine($"numero 1 y 3, suma {CalculadoraP.Add(1,3)}");
   }
}
