using HtmlAgilityPack;
using ForumParser.DbLibrary;

namespace ForumParser.App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Парсер форума (локальный HTML) ===\n");

            string filePath = "forum.html";
            string dbPath = "forum_data.db";
            var db = new DbManager(dbPath);

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Ошибка: файл {filePath} не найден!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Чтение файла: {filePath}...");
            string html = File.ReadAllText(filePath);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // Ищем все блоки сообщений
            var posts = doc.DocumentNode.SelectNodes("//div[contains(@class, 'post')]");

            if (posts == null || posts.Count == 0)
            {
                Console.WriteLine("Сообщения не найдены.");
                return;
            }

            Console.WriteLine($"Найдено сообщений: {posts.Count}\n");

            int savedCount = 0;
            int messageId = 1;

            foreach (var post in posts)
            {
                // Автор
                var authorNode = post.SelectSingleNode(".//div[contains(@class, 'author')]");
                string author = authorNode != null ? authorNode.InnerText.Trim() : "Аноним";

                // Текст сообщения
                var messageNode = post.SelectSingleNode(".//div[contains(@class, 'message')]");
                if (messageNode == null) continue;

                string message = messageNode.InnerText.Trim();
                if (string.IsNullOrEmpty(message)) continue;

                // Сохраняем в БД
                var forumMsg = new ForumMessage
                {
                    Id = messageId++,
                    Name = author,
                    Message = message.Length > 8000 ? message.Substring(0, 8000) : message
                };
                db.Add(forumMsg);
                savedCount++;

                Console.WriteLine($"[{savedCount}] {author}: {message}");
            }

            Console.WriteLine($"\n=================================");
            Console.WriteLine($"Сохранено записей: {savedCount}");
            Console.WriteLine($"Файл БД: {Path.GetFullPath(dbPath)}");
            Console.WriteLine($"=================================\n");

            // Выводим содержимое БД
            Console.WriteLine("=== Содержимое базы данных ===\n");
            var allMessages = db.GetAll();

            Console.WriteLine($"Всего записей: {allMessages.Count}\n");
            Console.WriteLine("ID   | Автор                | Сообщение");
            Console.WriteLine("-----+----------------------+--------------------------");

            foreach (var msg in allMessages)
            {
                string shortMsg = msg.Message.Length > 50
                    ? msg.Message.Substring(0, 50) + "..."
                    : msg.Message;
                Console.WriteLine($"{msg.Id,-4} | {msg.Name,-20} | {shortMsg}");
            }

            Console.WriteLine("\nГотово! Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}