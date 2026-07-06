using System;

namespace CaesarCipher
{
    internal class UI
    {
        public void Run()
        {
            Console.Write("Type in the message: ");
            string message = Console.ReadLine();

            Console.Write("Encrypt (e) or Decrypt (d)? ");
            char answer = char.ToUpper(char.Parse(Console.ReadLine()));

            if (answer != 'E' && answer != 'D')
            {
                Console.WriteLine("Invalid option. Please enter 'e' or 'd'.");
                return;
            }

            if (answer == 'E')

            {
                Console.Write("Shift: ");
                int shift = int.Parse(Console.ReadLine());

                Ciph cipher = new Ciph(shift);
                Console.WriteLine($"Encrypted: {cipher.Encrypt(message)}");
            }
            else
            {
                Console.Write("Known shift (k) or Auto-detect (a)? ");
                char mode = char.ToUpper(char.Parse(Console.ReadLine()));

                if (mode == 'K')
                {
                    Console.Write("Shift: ");
                    int shift = int.Parse(Console.ReadLine());

                    Ciph cipher = new Ciph(shift);
                    Console.WriteLine($"Decrypted: {cipher.Decrypt(message)}");
                }
                else if (mode == 'A')
                {
                    var (detectedShift, decrypted) = Ciph.AutoDecrypt(message);
                    Console.WriteLine($"Detected shift: {detectedShift}");
                    Console.WriteLine($"Decrypted: {decrypted}");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please enter 'k' or 'a'.");
                }
            }
        }
    }
}