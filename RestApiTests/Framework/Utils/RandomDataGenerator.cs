using Aquality.Selenium.Core.Logging;
using System.Text;

namespace DatabaseOrmRestApiTests.Framework.Utils
{
    public static class RandomDataGenerator
    {
        public static readonly Random random = new Random();
        private const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string RandomString(int minLength, int maxLength)
        {
            var length = random.Next(minLength, maxLength + 1);
            Logger.Instance.Info($"Generating random string of length {length} (from {minLength} to {maxLength})");
            var result = new StringBuilder(length);
            for (var index = 0; index < length; index++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }
            Logger.Instance.Info($"Generated random string: {result}");
            return result.ToString();
        }
    }
}
