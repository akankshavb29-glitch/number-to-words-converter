using System.Text;

namespace NumberToWords.Web.Services
{
    public class NumberToWordsService : INumberToWordsService
    {
        private static readonly string[] Units =
        {
            "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE",
            "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN",
            "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN",
            "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"
        };

        private static readonly string[] Tens =
        {
            "", "", "TWENTY", "THIRTY", "FORTY",
            "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"
        };

        private static readonly string[] Scales =
        {
            "", "THOUSAND", "MILLION", "BILLION"
        };

        public string Convert(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Negative values are not supported.");

            long dollars = (long)Math.Floor(amount);
            int cents = (int)Math.Round((amount - dollars) * 100);

            string dollarWords = ConvertWholeNumber(dollars);
            string centWords = cents > 0 ? ConvertWholeNumber(cents) : "";

            StringBuilder result = new();

            if (dollars > 0)
            {
                result.Append(dollarWords);
                result.Append(dollars == 1 ? " DOLLAR" : " DOLLARS");
            }

            if (cents > 0)
            {
                if (result.Length > 0)
                    result.Append(" AND ");

                result.Append(centWords);
                result.Append(cents == 1 ? " CENT" : " CENTS");
            }

            if (result.Length == 0)
                return "ZERO DOLLARS";

            return result.ToString();
        }

        private string ConvertWholeNumber(long number)
        {
            if (number == 0)
                return "ZERO";

            int scaleIndex = 0;
            StringBuilder words = new();

            while (number > 0)
            {
                int chunk = (int)(number % 1000);

                if (chunk > 0)
                {
                    string chunkWords = ConvertChunk(chunk);

                    if (scaleIndex > 0)
                        chunkWords += " " + Scales[scaleIndex];

                    if (words.Length > 0)
                        words.Insert(0, " ");

                    words.Insert(0, chunkWords);
                }

                number /= 1000;
                scaleIndex++;
            }

            return words.ToString().Trim();
        }

        private string ConvertChunk(int number)
        {
            StringBuilder chunk = new();

            if (number >= 100)
            {
                chunk.Append(Units[number / 100]);
                chunk.Append(" HUNDRED");

                number %= 100;

                if (number > 0)
                    chunk.Append(" AND ");
            }

            if (number >= 20)
            {
                chunk.Append(Tens[number / 10]);

                if (number % 10 > 0)
                {
                    chunk.Append("-");
                    chunk.Append(Units[number % 10]);
                }
            }
            else if (number > 0)
            {
                chunk.Append(Units[number]);
            }

            return chunk.ToString();
        }
    }
}