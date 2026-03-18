
using System.Text;

var myName = "Mon😊😂";

myName.ToUpper();
Console.WriteLine(myName);

#region -- StringBuilder --
var sb = new StringBuilder();
sb.Append("number");
for (var number = 1; number <= 5; number++)
{
    sb.Append(number.ToString());
}

//Console.WriteLine(sb.ToString());
#endregion

//Boxing
object o = 42;
if (o is 42)
{
    Console.WriteLine("Same!");
}

//Unboxing
var n = (int)o;

int myNumber = 42;
//myNumber = "Foobar";

dynamic myDynamic = 42;
myDynamic = "Foobar";

static void print<T>(T word) => Console.WriteLine(word);

//Struct or Class
