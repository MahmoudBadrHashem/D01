
Console.WriteLine("Welcome to Mahmoud Carpet Cleaning");

int smallPrice = 25;
int largePrice = 35;
double discountRate = 0.066;

Console.Write("Enter the small carpets: ");
int smallCount = int.Parse(Console.ReadLine());

Console.Write("Enter the large carpets: ");
int largeCount = int.Parse(Console.ReadLine());

Console.WriteLine("Price per small carpet: 25$");
Console.WriteLine("Price per large carpet: 35$");

int smallTotal = smallCount * smallPrice;
int largeTotal = largeCount * largePrice;
int total = smallTotal + largeTotal;

double discount = total * discountRate;
double finalTotal = total - discount;

Console.WriteLine("-----------------------");
Console.WriteLine("Price before discount: " + total + "$");
Console.WriteLine("Discount (6.6%): " + discount + "$");
Console.WriteLine("Price after discount: " + finalTotal + "$");
Console.WriteLine("Estimates are valid for 30 days");
