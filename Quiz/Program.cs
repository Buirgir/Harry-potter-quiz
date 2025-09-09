using System.Runtime.CompilerServices;

Console.WriteLine("Welcome to the Harry potter quiz!");
Thread.Sleep(1000);
Console.WriteLine("Type the number corresponding to the answer you believe is right");
Thread.Sleep(1000);
int points = 0;


Console.WriteLine("Which house was harry potter a member of?");
Thread.Sleep(1000);
Console.WriteLine("1. Hufflepuff");
Thread.Sleep(1000);
Console.WriteLine("2. Ravenclaw");
Thread.Sleep(1000);
Console.WriteLine("3. Slytherin");
Thread.Sleep(1000);
Console.WriteLine("4. Gryffindor");
string ans1 = Console.ReadLine();
Thread.Sleep(1000);

if (ans1 == "4")
{
    points += 1;
    Console.WriteLine("well done!");

}
else
{
    Console.WriteLine("you suck");
}


Thread.Sleep(500);
Console.WriteLine("How many official harry potter books are there?");
Thread.Sleep(1000);
Console.WriteLine("1. 6");
Thread.Sleep(1000);
Console.WriteLine("2. 7");
Thread.Sleep(1000);
Console.WriteLine("3. 67");
Thread.Sleep(1000);
string ans2 = Console.ReadLine();

if (ans2 == "2")
{
    points += 1;
    Console.WriteLine("Proposterous work!");
}
else
{
    Console.WriteLine("Give up");
}
Thread.Sleep(500);


Console.WriteLine("What was the price of the newspaper delivered by an owl to Hagrid's hut in The Philosopher's Stone?");
Thread.Sleep(1000);
Console.WriteLine("Write exact price with a number");

string ans3 = Console.ReadLine();

if (ans3 == "5")
{
    Console.WriteLine("well done!");
    points += 1;
}
else
{
    Console.WriteLine("You are a despicable person");
}



Thread.Sleep(1000);
if (points == 0)
{
    Console.WriteLine("You should give up on life");
}
if (points == 1)
{
    Console.WriteLine("Atleast you got one question right");
}
if (points == 2)
{
    Console.WriteLine("You are pretty good at this,");
}
if (points == 3)
{
    Console.WriteLine("Well done, you got everything right!");
}
Thread.Sleep(1000);
Console.WriteLine("YOURRR");
Thread.Sleep(1000);
Console.WriteLine("SCOOOORE");
Thread.Sleep(1000);
Console.WriteLine("WASSSSS");
Thread.Sleep(1000);
Console.WriteLine(points + " points");



Console.ReadLine();
