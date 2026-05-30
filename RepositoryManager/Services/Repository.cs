using RepositoryManager.Interfaces;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml;

namespace RepositoryManager.Services
{
    public class Repository : IRepository
    {
        private Dictionary<string, string> Items { get; set; }
        public Repository()
        {
            Items = [];
        }

        public void Initialize()
        {
            // Do Nothing
        }

        public void Register(string itemName, string itemContent, int itemType)
        {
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
            if (Items.ContainsKey(itemName))
            {
                throw new Exception("Cannot add item with existing itemName");
            }

            // Add item
            Items.Add(itemName, itemContent);
        }

        public string Retrieve(string itemName)
        {
            if (!Items.TryGetValue(itemName, out string? value))
            {
                throw new FileNotFoundException("Item doesn't exist");
            }

            return value;
        }

        public int GetType(string itemName)
        {
            if (!Items.TryGetValue(itemName, out string? value))
            {
                throw new FileNotFoundException("Item doesn't exist");
            }

            // Check for JSON string item
            try
            {
                _ = JsonSerializer.Deserialize<object>(value);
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
                _ = XDocument.Parse(value);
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

        public void Deregister(string itemName)
        {
            if (!Items.TryGetValue(itemName, out string? _))
            {
                throw new FileNotFoundException("Item doesn't exist");
            }

            Items.Remove(itemName);
        }
    }
}
