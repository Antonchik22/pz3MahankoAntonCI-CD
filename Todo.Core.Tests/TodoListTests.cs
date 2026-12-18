using Xunit;
using Todo.Core;
using System.Linq;
namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }
        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }
        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void Save_And_Load_RoundTrips()
        {
            var path = Path.GetTempFileName();
            try
            {
                var list = new TodoList();
                var t1 = list.Add("Task one");
                var t2 = list.Add("Task two");
                t2.MarkDone();

                list.Save(path);

                var loaded = new TodoList();
                loaded.Load(path);

                Assert.Equal(2, loaded.Count);
                Assert.Equal("Task one", loaded.Items[0].Title);
                Assert.False(loaded.Items[0].IsDone);
                Assert.Equal("Task two", loaded.Items[1].Title);
                Assert.True(loaded.Items[1].IsDone);
                Assert.Equal(t2.Id, loaded.Items[1].Id);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Load_Throws_WhenFileMissing()
        {
            var list = new TodoList();
            Assert.Throws<FileNotFoundException>(() => list.Load("no_such_file_12345.json"));
        }
    }
}
