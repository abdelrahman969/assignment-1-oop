namespace assignment_1_opp
{
    internal class Program
    {

        //-------------------------------------------------------------------------Question 1----------------------------------------------------

        //public enum WeekDays
        //{
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday,
        //    Saturday,
        //    Sunday
        //}

        //public static void Main()
        //{
        //    foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
        //    {
        //        Console.WriteLine(day);
        //    }
        //}


        //-------------------------------------------------------------------------Question 2----------------------------------------------------

        //public enum Season
        //{
        //    Spring,
        //    Summer,
        //    Autumn,
        //    Winter
        //}

        //public static void Main()
        //{
        //    Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter): ");
        //    string userInput = Console.ReadLine();

        //    if (Enum.TryParse(userInput, true, out Season selectedSeason))
        //    {
        //        switch (selectedSeason)
        //        {
        //            case Season.Spring:
        //                Console.WriteLine("Spring: March to May");
        //                break;
        //            case Season.Summer:
        //                Console.WriteLine("Summer: June to August");
        //                break;
        //            case Season.Autumn:
        //                Console.WriteLine("Autumn: September to November");
        //                break;
        //            case Season.Winter:
        //                Console.WriteLine("Winter: December to February");
        //                break;
        //            default:
        //                Console.WriteLine("Invalid season.");
        //                break;
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Invalid input. Please enter a valid season (Spring, Summer, Autumn, Winter).");
        //    }
        //}

        //-------------------------------------------------------------------------Question 3----------------------------------------------------

        //[Flags]
        //enum Permissions
        //{
        //    None = 0,
        //    Read = 1,
        //    Write = 2,
        //    Delete = 4,
        //    Execute = 8
        //}
        //static void Main()
        //{
        //    Permissions userPermissions = Permissions.Read | Permissions.Write;
        //    Console.WriteLine($"Initial Permissions: {userPermissions}");

        //    userPermissions |= Permissions.Execute;
        //    Console.WriteLine($"After Adding Execute: {userPermissions}");

        //    userPermissions &= ~Permissions.Write;
        //    Console.WriteLine($"After Removing Write: {userPermissions}");

        //    bool hasRead = (userPermissions & Permissions.Read) == Permissions.Read;
        //    Console.WriteLine($"Has Read Permission? {hasRead}");

        //    bool hasWrite = (userPermissions & Permissions.Write) == Permissions.Write;
        //    Console.WriteLine($"Has Write Permission? {hasWrite}");
        //}


        //-------------------------------------------------------------------------Question  4 ----------------------------------------------------

        //public enum Colors
        //{
        //    Red,
        //    Green,
        //    Blue
        //}

        //public static void Main()
        //{
        //    Console.WriteLine("Enter a color (Red, Green, Blue): ");
        //    string userInput = Console.ReadLine();

        //    if (Enum.TryParse(userInput, true, out Colors selectedColor))
        //    {
        //        Console.WriteLine($"{selectedColor} is a primary color.");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"{userInput} is not a primary color. Please enter Red, Green, or Blue.");
        //    }
        //}








    }

}
