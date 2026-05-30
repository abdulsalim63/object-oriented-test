using RepositoryManager.Services;

Console.WriteLine("Run Basic Repo");
var repo = new Repository();
Console.WriteLine("Input JSON string");
var jsonString = Console.ReadLine(); // "{\"Name\":\"Alice\",\"Age\":30}"
repo.Register("1", jsonString ?? "", 1);
Console.WriteLine(repo.GetType("1"));
Console.WriteLine(repo.Retrieve("1"));

Console.WriteLine("Input XML string");
var xmlString = Console.ReadLine(); // "<Person><Id>1</Id><Name>John</Name><Age>30</Age></Person>";
repo.Register("2", xmlString ?? "", 2);
Console.WriteLine(repo.GetType("2"));
Console.WriteLine(repo.Retrieve("2"));

var repoDb = new RepositoryDatabase("Server=localhost;Port=5432;Database=Item;User Id=postgres;Password=12345;");
Console.WriteLine("Input JSON string");
var jsonStringForDB = Console.ReadLine(); // c
await repoDb.Register("1", jsonStringForDB ?? "", 1);
Console.WriteLine(repoDb.GetType("1"));
Console.WriteLine(repoDb.Retrieve("1"));

Console.WriteLine("Input XML string");
var xmlStringForDB = Console.ReadLine(); // "<Person><Id>1</Id><Name>John</Name><Age>30</Age></Person>";
await repoDb.Register("2", xmlStringForDB ?? "", 2);
Console.WriteLine(repoDb.GetType("2"));
Console.WriteLine(repoDb.Retrieve("2"));
