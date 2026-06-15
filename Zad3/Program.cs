namespace Zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> phrases = new List<string> { "Продуктът е отличен.", "Това е страхотен продукт.", "Постоянно ползвам този продукт.", "Това е най-добрият продукт от тази категория." };
            List<string> events = new List<string> { "Чувствам се добре.", "Успях да се променя.", "Той направи чудо.", "Спечелих! Случи се чудо!", "Не мога да повярвам, но успях да превъзмогна себе си.", "Опитайте и вие. Аз съм много доволна." };
            List<string> firstNames = new List<string> { "Калина", "Гергана", "Стела", "Елена", "Катя" };
            List<string> lastNames = new List<string> { "Иванова", "Петрова", "Кирова" };
            List<string> cities = new List<string> { "София", "Пловдив", "Варна", "Русе", "Бургас", "Карлово", "Сопот" };

            Random random = new Random();

            int randPhrase = random.Next(0, phrases.Count);
            int randEvent = random.Next(0, events.Count);
            int randFirst = random.Next(0, firstNames.Count);
            int randLast = random.Next(0, lastNames.Count);
            int randCity = random.Next(0, cities.Count);

            Console.WriteLine(phrases[randPhrase] + " " + events[randEvent] + " – " + firstNames[randFirst] + " " + lastNames[randLast] + ", " + cities[randCity]);
        }
    }
}
