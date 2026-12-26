/*
int value;
int total = 0;
bool inArray = true;
if(true){
    value = 10;
    Console.WriteLine(value);
}
Console.WriteLine(value);
int[] numbers = { 1, 2, 3, 4, 42 };
foreach(int number in numbers){
    total += number;
    if (number == 42)
        inArray = true;
}
if(inArray){
    Console.WriteLine("EL numero 42 esta en el ARRAY");
}

Console.WriteLine($"Total {total}");
int userLevel = 700;
String userName = Console.ReadLine() ?? "Unknown";
String userTitle = userLevel switch
{
    100 or 200 => "Senior Associate",
    300 => userTitle = "Manager",
    400 => userTitle = "Senior Manager",
    _ => userTitle = "Associate"
};
Console.WriteLine($"{userName} : {userTitle}");

// SKU = Stock Keeping Unit.
// SKU value format: <product #>-<2-letter color code>-<size code>
string sku = "01-MN-L";

string[] product = sku.Split('-');

string type = product[0] switch{
    "01" => "Sweat shirt",
    "02" => "T-shirt",
    "03" => "Sweat pants",
    _ => "Other"
};
string color = product[1] switch
{
    "BL" => "Black",
    "MN" => "Maroon",
    _ => "White"
};
string size = product[2] switch{
    "S" => "Small",
    "M" => "Medium",
    "L" => "Large",
    _ => "One Size Fits All"
};
Console.WriteLine($"Product: {size} {color} {type}");
// For Statement
for (int i = 10; i >= 0; i--){
    if(i % 2 == 0)
        Console.WriteLine(i);
    if (i == 5)
        break;
}
//FIZZ BUZZ PROJECT
for(int i = 1; i <= 100; i++){
    String message = "";
    if(i % 3 == 0){
        message = "-Fizz";
    }
    if(i % 5 == 0){
        message = "-Buzz";
    }
    if(i % 5 == 0 && i % 3 == 0){
        message = "-FizzBuzz";
    }
    Console.WriteLine($"{i}{message}");
}
Random rd = new();
int value = 0;
do {
    value = rd.Next(1, 11);
    Console.WriteLine(value);
} while (value != 7);
value = rd.Next(1, 11);
while(value != 3){
    value = rd.Next(1, 11);
    if (value == 3)
        continue;
    Console.WriteLine(value);
}
//HERO VS MONSTER PROJECT
static int Damage(int health, int damage) => health - damage;

int HeroHealth = 10;
int MonsterHealth = 10;
int count = 0;
Random rd = new();
do {
    count++;
    if (count % 2 == 0)
        HeroHealth = Damage(HeroHealth, rd.Next(0, 11));
    else
        MonsterHealth = Damage(MonsterHealth, rd.Next(0, 11));
} while (HeroHealth > 0 && MonsterHealth > 0);
Console.WriteLine($"{(HeroHealth > MonsterHealth ? "Heroes" : "Monsters")} wins!");
// VERIFY INT USER VALUE INTO RANGE
int value = 0;
Console.WriteLine("Enter an integer value between 5 and 10");
do{
    if (int.TryParse(Console.ReadLine(), out value)) {
        if (value > 10 || value < 5){
            Console.WriteLine($"You entered {value}. Please enter a number between 5 and 10.");
        }
    }
    else{
        Console.WriteLine("Sorry, you entered an invalid number, please try again");
    }
} while (!(value <= 10 && value >= 5));
Console.WriteLine($"Your input value ({value}) has been accepted.");
//SECOND PROJECT - KNOW IF IS A CORRECT STRING VALUE
String[] roles = ["Administrador","Manager","User"];
bool StringVerify(String UserValue){
    foreach(String data in roles)
        if (String.Equals(UserValue, data))
            return true;
    return false;
}
String? role = "";
bool isAnswer = true;
Console.WriteLine("Enter your role name (Administrator, Manager, or User)");
do {
    role = Console.ReadLine() ?? "Pepe";
    isAnswer = StringVerify(role);
    if (!isAnswer)
        Console.WriteLine($"The role name that you entered, \"{role}\" is not valid. Enter your role name (Administrator, Manager, or User)");
} while(!isAnswer);
Console.WriteLine($"Your input value ({role}) has been accepted.");
*/
//THIRD PROJECT - STRING CONTENT TO STRING ARRAY
String [] SubString(String StringArray, char symbol){
    int point = 0;
    point = StringArray.IndexOf(symbol);
    if (point == -1){
        point = StringArray.Length;
        return [StringArray.Substring(0,point)];
    }
    return [StringArray.Substring(0,point),.. SubString(StringArray.Substring(point+2),symbol)];
}
String[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
foreach(String datas in myStrings){
    String[] stringsData = SubString(datas,'.');
    foreach(String cadena  in stringsData){
        Console.WriteLine(cadena);
    }
}
