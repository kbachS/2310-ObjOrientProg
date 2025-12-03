using System;

namespace TwelfthDayOfChristmas
{
    class TwelveDaysOfChristmas
    {
        static void Main()
        {
            int n;                                          //Initialize the pattern of the song
            string s1 = "On the ";
            string s2 = " day of Christmas, my true love sent to me ";
            string s = "";
            string[] days = { "", "first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth", "ninth", "tenth", "eleventh", "twelfth" };
            string[] x = { "", "A partridge in a pear tree. ", "Two turtle doves, ", "Three French hens, ", "Four calling birds, ", "Five golden rings, ", "Six geese a-laying, ", "Seven swans a-swimming, ", "Eight maids a-milking, ", "Nine ladies dancing, ", "Ten lords a-leaping, ", "Eleven pipers piping, ", "Twelve drummers drumming, " };

            for (int i = 1; i <= 12; i++)                   //Repeat for 12 iterations for the days
            {
                s = s1 + days[i] + s2;                      //Set up the constant "On the ___" "day(array) of christmas..."
                for (int Cday = i; Cday >= 1; Cday--)       //Cday counter for the x(gifts) array
                    s += x[Cday];                           //s will associate with the current Cday counter in the array

                Console.WriteLine(s);                       //Display the complete final string

                Console.WriteLine(); 
            }
        }
    }








}


