namespace BookClassExample.Generators;

public class Generators
{
    public static string GenerateFakeIsbn13()
    {
        Random random = new Random();

        string prefix = random.Next(2) == 0 ? "978" : "979";


        string nineDigits = string.Join("", Enumerable.Range(0, 9)
            .Select(_ => random.Next(0, 10).ToString()));

        string isbnWithoutCheckDigit = prefix + nineDigits;
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = int.Parse(isbnWithoutCheckDigit[i].ToString());
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checkDigit = (10 - (sum % 10)) % 10;

        return isbnWithoutCheckDigit + checkDigit;
    }
}