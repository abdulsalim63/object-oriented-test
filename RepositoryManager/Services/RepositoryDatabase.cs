using Microsoft.EntityFrameworkCore;
using RepositoryManager.Interfaces;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml;

namespace RepositoryManager.Services
{
    public class RepositoryDatabase : IRepositoryDatabase
    {
        private RepoContext _context;
        public RepositoryDatabase(string dbConnection)
        {
            var options = new DbContextOptionsBuilder<RepoContext>()
                .UseNpgsql(dbConnection)
                .Options;
            _context = new RepoContext(options);
        }

        public async Task Initialize()
        {
        }
        public async Task Register(string itemName, string itemContent, int itemType)
        {
            // Type Validation
            if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(itemContent))
            {
                throw new NullReferenceException("Item cannot be null or empty");
            }

            // Type Validation
            switch (itemType)
            {
                case 1:
                    try
                    {
                        _ = JsonSerializer.Deserialize<object>(itemContent);
                    }
                    catch (JsonException)
                    {
                        throw new Exception("Invalid json format");
                    }
                    catch (Exception e)
                    {
                        throw new Exception("There's something wrong", e);
                    }
                    break;
                case 2:
                    try
                    {
                        _ = XDocument.Parse(itemContent);
                    }
                    catch (XmlException)
                    {
                        throw new Exception("Invalid xml format");
                    }
                    catch (Exception e)
                    {
                        throw new Exception("There's something wrong" + e);
                    }
                    break;
                default:
                    throw new Exception("Invalid itemType value");
            }

            // Existed itemName Validation
            var existingItem = await _context.Items.FirstOrDefaultAsync(x => x.ItemName.Equals(itemName), CancellationToken.None);
            if (existingItem != null)
            {
                throw new Exception("Cannot add item with existing itemName");
            }

            await _context.Items.AddAsync(new Models.Item
            {
                ItemName = itemName,
                ItemContent = itemContent,
                CreatedAt = DateTime.Now
            }, CancellationToken.None);
            await _context.SaveChangesAsync(CancellationToken.None);
        }
        public async Task<string> Retrieve(string itemName)
        {
            var item = await _context.Items.FirstOrDefaultAsync(x => x.ItemName.Equals(itemName), CancellationToken.None);
            if (item == null)
            {
                throw new Exception("Item doesn't exist");
            }

            return item.ItemContent;
        }
        public async Task<int> GetType(string itemName)
        {
            var itemContent = await Retrieve(itemName);

            // Check for JSON string item
            try
            {
                _ = JsonSerializer.Deserialize<object>(itemContent);
                return 1;
            }
            catch (JsonException)
            {
                Console.WriteLine("Not a JSON string item");
            }
            catch (Exception e)
            {
                throw new Exception("There's something wrong", e);
            }

            // Check for XML string format
            try
            {
                _ = XDocument.Parse(itemContent);
                return 2;
            }
            catch (XmlException)
            {
                Console.WriteLine("Not a XML string item");
            }
            catch (Exception e)
            {
                throw new Exception("There's something wrong", e);
            }

            return 0;
        }
        public async Task Deregister(string itemName)
        {
            var item = await _context.Items.FirstOrDefaultAsync(x => x.ItemName.Equals(itemName), CancellationToken.None);
            if (item == null)
            {
                throw new Exception("Item doesn't exist");
            }

            _context.Items.Remove(item);
            await _context.SaveChangesAsync(CancellationToken.None);
        }
    }
}
