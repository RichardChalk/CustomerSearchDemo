using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using CustomerSearchDemo;

class Program
{
    static async Task Main()
    {
        // AI Search information
        var endpoint = new Uri("https://azure-search-demo-24.search.windows.net");
        var apiKey = "YOUR-AZURE-AI-SEARCH-APIKEY-HERE";
        var indexName = "consolelistsearch";

        var indexClient = new SearchIndexClient(endpoint, new AzureKeyCredential(apiKey));
        
        // Skapa ny Search Index
        var index = new SearchIndex(indexName)
        {
            Fields =
            {
                new SimpleField("id", SearchFieldDataType.String){ IsKey = true, IsFilterable = true, IsSortable = true },
                new SearchableField("name"){ IsFilterable = true, IsSortable = true },
                new SearchableField("email"){ IsFilterable = true },
                new SearchableField("city"){ IsFilterable = true, IsSortable = true, IsFacetable = true },
                new SearchableField("notes")
            }
        };
        await indexClient.CreateOrUpdateIndexAsync(index);

        // Ladda in data i Search Index
        var searchClient = new SearchClient(endpoint, indexName, new AzureKeyCredential(apiKey));
        var customers = new Data().Customers;
        var docs = customers.Select(c => new SearchDocument
        {
            ["id"] = c.Id,
            ["name"] = c.Name,
            ["email"] = c.Email,
            ["city"] = c.City,
            ["notes"] = c.Notes
        });
        await searchClient.UploadDocumentsAsync(docs);

        // Sök i Search Index
        Console.WriteLine("Sökterm (fri text): ");
        Console.Write("Fuzzy search använd tilde (tex. Anna~): ");
        // Ifall null, sätt till tom sträng
        var q = Console.ReadLine() ?? "";

        // Använd fullständig text-sökning (möjliggör "fuzzy" search)
        var options = new SearchOptions { QueryType = SearchQueryType.Full };
        var results = await searchClient.SearchAsync<SearchDocument>(q, options);

        await foreach (var r in results.Value.GetResultsAsync())
            Console.WriteLine($"" +
                $"{r.Document["id"]} | " +
                $"{r.Document["name"]} | " +
                $"{r.Document["city"]} | " +
                $"{r.Document["notes"]}");
    }
}
