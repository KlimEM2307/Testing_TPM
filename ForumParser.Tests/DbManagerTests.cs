using Xunit;
using ForumParser.DbLibrary;

namespace ForumParser.Tests
{
    public class DbManagerTests : IDisposable
    {
        private readonly string _testDbPath;
        private readonly DbManager _db;

        public DbManagerTests()
        {
            _testDbPath = $"test_{Guid.NewGuid()}.db";
            _db = new DbManager(_testDbPath);
        }

        public void Dispose()
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (File.Exists(_testDbPath))
            {
                try { File.Delete(_testDbPath); }
                catch { }
            }
        }

        // ========== реярш дкъ Add ==========
        [Fact]
        public void Add_ShouldInsertRecord_WhenDataIsValid()
        {
            var msg = new ForumMessage { Id = 101, Name = "User1", Message = "Hello" };
            _db.Add(msg);
            var retrieved = _db.GetById(101);
            Assert.NotNull(retrieved);
            Assert.Equal("User1", retrieved.Name);
        }

        [Fact]
        public void Add_ShouldThrowException_WhenNameExceedsLimit()
        {
            var longName = new string('A', 257);
            var msg = new ForumMessage { Id = 102, Name = longName, Message = "Test" };
            Assert.Throws<ArgumentException>(() => _db.Add(msg));
        }

        // ========== реярш дкъ GetById ==========
        [Fact]
        public void GetById_ShouldReturnNull_WhenIdDoesNotExist()
        {
            var result = _db.GetById(99999);
            Assert.Null(result);
        }

        [Fact]
        public void GetById_ShouldReturnCorrectRecord_WhenIdExists()
        {
            _db.Add(new ForumMessage { Id = 5, Name = "Tester", Message = "Text" });
            var result = _db.GetById(5);
            Assert.NotNull(result);
            Assert.Equal("Tester", result.Name);
        }

        // ========== реярш дкъ GetByName ==========
        [Fact]
        public void GetByName_ShouldReturnAllRecordsWithGivenName()
        {
            _db.Add(new ForumMessage { Id = 10, Name = "Alice", Message = "First" });
            _db.Add(new ForumMessage { Id = 11, Name = "Alice", Message = "Second" });
            _db.Add(new ForumMessage { Id = 12, Name = "Bob", Message = "Different" });

            var results = _db.GetByName("Alice");

            Assert.Equal(2, results.Count);
            Assert.Contains(results, m => m.Message == "First");
            Assert.Contains(results, m => m.Message == "Second");
        }

        [Fact]
        public void GetByName_ShouldReturnEmptyList_WhenNameNotFound()
        {
            var results = _db.GetByName("Nobody");
            Assert.Empty(results);
        }

        // ========== реярш дкъ Update ==========
        [Fact]
        public void Update_ShouldChangeMessage_WhenIdExists()
        {
            _db.Add(new ForumMessage { Id = 20, Name = "User", Message = "Old Message" });
            _db.Update(20, "New Message");
            var retrieved = _db.GetById(20);
            Assert.Equal("New Message", retrieved.Message);
        }

        [Fact]
        public void Update_ShouldThrowException_WhenNewMessageTooLong()
        {
            _db.Add(new ForumMessage { Id = 21, Name = "User", Message = "Test" });
            var longMessage = new string('X', 8097);
            Assert.Throws<ArgumentException>(() => _db.Update(21, longMessage));
        }

        // ========== реярш дкъ Delete ==========
        [Fact]
        public void Delete_ShouldRemoveRecord_WhenIdExists()
        {
            _db.Add(new ForumMessage { Id = 30, Name = "User", Message = "To Delete" });
            _db.Delete(30);
            var retrieved = _db.GetById(30);
            Assert.Null(retrieved);
        }

        [Fact]
        public void Delete_ShouldDoNothing_WhenIdDoesNotExist()
        {
            var exception = Record.Exception(() => _db.Delete(99999));
            Assert.Null(exception);
        }
    }
}