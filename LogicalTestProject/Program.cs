/*
String data1 = " a";
String data2 = "A ";
Console.WriteLine(data2);
Console.WriteLine(data1);
Console.WriteLine(data2.Trim().ToLower());
Console.WriteLine(data1.Trim().ToLower());
Console.WriteLine(data1 == data2);
String testLetter = "Disney el Multiverso de UCM";
Console.WriteLine(testLetter.Contains("UCM"));
Console.WriteLine(testLetter.Contains("MARVEL"));
int edad1 = 12;
String message = edad1 >= 18 ? "Mayor de edad" : "Menor de edad";
Console.WriteLine(message);
edad1 = 18;
message = edad1 >= 18 ? "Mayor de edad" : "Menor de edad";
Console.WriteLine(message);
//Heads and Tails
Random rd = new();
int valueRandom = rd.Next(0, 2);
Console.WriteLine($"Cara Cruz Turno 1 : {(valueRandom == 0 ? "head":"tail")}");
*/
static int IsPermission(String ps){
    String permission = "Admin|Manager";
    return (permission.Contains(ps) ? (ps == "Admin" ? 0 : 1) : -1);
}
static String PermissionLevel(String userPermission, int userLevel){
    /*
    * Admin and level > 55
    * Admin and level <= 55
    * Manager and level >= 20
    * Manager and level < 20
    * Not Admin or Manager
    */
    int ps = IsPermission(userPermission);
    if (ps != -1)
        if(ps == 0)
            return userLevel > 55 ? "Welcome, Super Admin user." : "Welcome, Admin user.";
        else
            return userLevel >= 20 ? "Contact an Admin for access." : "You do not have sufficient privileges.";
    else
        return "You do not have sufficient privileges.";
}
String userPermission = "Admin";
int userLevel = 55;
Console.WriteLine(PermissionLevel(userPermission: userPermission, userLevel: userLevel));
