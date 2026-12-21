static String ReadFileV1(String nameFile){
    using StreamReader Sr = new(nameFile);
    return Sr.ReadToEnd();
}

static String ReadFileV2(String nameFile){
    return File.ReadAllText(nameFile);
}
static void ReadFileLineV1(string Nf) {
    String [] lines = File.ReadAllLines(Nf);
    foreach (String line in lines)
        Console.WriteLine(line);
}
static void ReadFileLineV2(String Nf){
    using StreamReader Sr = new(Nf);
    String line;
    while ((line = Sr.ReadLine()) != null)
        Console.WriteLine(line);
}
static void WriteFileV1(String Nf){
    String[] ep = { "ep1", "ep2" };
    using StreamWriter Sw = new(Nf,append: true);
    foreach(String line in ep){
        Sw.WriteLine(line);
    }
}
static void WriteFileV2(String Nf, String data){
    File.WriteAllText(Nf, data);
}
static void AppendFile(String Nf, String data){
    File.AppendAllText(Nf, data);
}
/*
Console.Write(ReadFileV1("data.txt"));
Console.Write(ReadFileV2("data.txt"));
Console.WriteLine("---------------FILE LINES---------------");
ReadFileLineV1("data.txt");
ReadFileLineV2("data.txt");
Console.WriteLine("---------------WRITE INTO FILE---------------");
WriteFileV1("episodios.txt");
Console.Write(ReadFileV1("episodios.txt"));
WriteFileV2("data.txt","Gaya\nSasha");
ReadFileLineV1("data.txt");
WriteFileV2("log.txt","Perdonanos Gaya\nTe agradesco Ben");
ReadFileLineV1("log.txt");
AppendFile("log.txt","\nTe digo la verdad\nNo me prohibas la entrada");
ReadFileLineV1("log.txt");
*/
String initalCommand = $"""
=======================
======COMMANDS=========
=======================
""";
File.AppendAllText("logs.txt", initalCommand);
int count = -1;
String? InputU = "";
while(InputU != "-1"){
    File.AppendAllText("logs.txt", InputU+"\n");
    InputU = Console.ReadLine();
    count++;
}
String finalCommand = $"""
=======================
======COUNTS=========
=========={count}=============
""";
File.AppendAllText("logs.txt", finalCommand);
Console.WriteLine(File.ReadAllText("logs.txt"));
