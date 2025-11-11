using Assignment4.Models;
using System.Text.Json;
using Assignment4.Services;


const string jsonFile = "./TVShow_info.json";

string json = File.ReadAllText(jsonFile);

var options = new JsonSerializerOptions {PropertyNameCaseInsensitive = true};

//Console.WriteLine(json);
List<TvShow> tvShows = new List<TvShow>();

try{

    tvShows = JsonSerializer.Deserialize<List<TvShow>>(json, options);

    Console.WriteLine("Success!!!");
}
catch(Exception ex){
    Console.WriteLine("Error" + ex.Message);
}

string basePath = Directory.GetCurrentDirectory();

string writePath = Path.Combine(basePath, "WebPages");


SiteGenerator site = new SiteGenerator(basePath, writePath, tvShows);

site.GeneratePages();


