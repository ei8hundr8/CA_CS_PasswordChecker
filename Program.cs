using System;

namespace PasswordChecker
{
  class Program
  {
    public static void Main(string[] args)
    {
      //Defining all password requirements in variables.
      int minLength = 8;
      string upperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
      string lowerCase = "abcdefghijklmnopqrstuvwxyz";
      string digits = "0123456789";
      string specialChars = "~!@#$%^&*?<>`,.'*-+";

      //Informing the user what the program is.
      string title = "PASSWORD CHECKER!";
      string text = "I'm here to check how good your password is. Welcome!";
      Console.WriteLine(title + "\n" + text);

      //Asking for user input & storing the it.
      Console.WriteLine();
      Console.WriteLine("Now tell me, what is your password?");
      string password = Console.ReadLine();

      //Testing the password.
      //Defnining the variables.
      int score = 0;
      int passLen = password.Length;

      //Length test
      if (passLen >= minLength)
      {
        score++;
      }
      //Uppercase test
      if (Tools.Contains(password,upperCase))
      {
        score++;
      }
      if (Tools.Contains(password, lowerCase))
      {
        score++;
      }
      if (Tools.Contains(password, digits))
      {
        score++;
      }
      if (Tools.Contains(password, specialChars))
      {
        score++;
      }
      if (password == "1234" || password == "password")
      {
        score = 0;
      }
      //Printing the score.
      Console.WriteLine($"Your password score is: {score}");
      switch (score)
      {
        case 5:
          Console.WriteLine("Your password is extremely strong!");
          break;
        case 4:
          Console.WriteLine("Your password is extremely strong!");
          break;
        case 3:
          Console.WriteLine("Your password is strong enough, but it could be better.");
          break;
        case 2:
          Console.WriteLine("Your password is about medium.");
          break;
        case 1:
          Console.WriteLine("Your password is weak. Please think of a new password.");
          break;
        default:
          Console.WriteLine("You're taking your password security very lightly here. Please take it more seriously!");
          break;
      }
    }
  }
}
