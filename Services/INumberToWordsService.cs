namespace NumberToWords.Web.Services
{
    public interface INumberToWordsService
    {
        string Convert(decimal amount);
    }
}