using Assignment4.Models;
namespace Assignment4.Component;
public class SelectComponent : BaseWebComponent
{
    private static readonly string SelectId = "tv-show-select";

    public List <TvShow> TvShows { get; set; }


    public SelectComponent(List<TvShow> tvShows) : base(SelectId){
       
        this.TvShows = tvShows;
    }

    public override string GenerateHTML()
    {
        
        string html = "";

        string options = "";
        
        foreach(TvShow shows in TvShows){
           options += $"<option value='{shows.Id}'>{shows.Name}</option>";
        }
        
        html += @$"
                    <div class='flex justify-center bg-white mt-24'>
                        <select id='tv-show-select' class='bg-gray-50 w-1/4 border border-gray-300 text-gray-900 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 block p-2.5 dark:bg-gray-700 dark:border-gray-600 dark:placeholder-gray-400 dark:text-white dark:focus:ring-blue-500 dark:focus:border-blue-500'>
                            {options}
                        </select>
                        <span class='ml-4'>
                        <button type='button' class='btn btn-primary' style='background-color: #007bff !important;' onclick='getValue()'>Select</button>
                        </span>
                    </div>
                    ";
        return html;
        
    }
}
    