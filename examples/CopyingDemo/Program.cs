using AdventureGame;

namespace CopyingDemo;

public class Program
{
   public static void Main()
   {
      Item coin = new Item("Old Coin", "A tarnished coin.");
      Backpack original = new Backpack(coin);
      Backpack alias = original;
      Backpack shallowCopy = new Backpack(original.Coin);
      Backpack deepCopy = new Backpack(new Item(original.Coin.Name, original.Coin.Description));

      Console.WriteLine(ReferenceEquals(original, alias)); // True
      Console.WriteLine(ReferenceEquals(original, shallowCopy)); // False
      Console.WriteLine(ReferenceEquals(original.Coin, shallowCopy.Coin)); // True
      Console.WriteLine(original.Coin.Name == deepCopy.Coin.Name); // True
      Console.WriteLine(ReferenceEquals(original.Coin, deepCopy.Coin)); // False
   }
}
