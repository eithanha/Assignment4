using Assignment4.Models;
namespace Assignment4.Component;
public class TvShowComponent : BaseWebComponent
{
    private TvShow show { get; }

    public TvShowComponent(TvShow show) : base(show.Id.ToString()){
        this.show = show;
    }
    public override string GenerateHTML()
    {      
        
        return @$"
             <div class='container mx-auto px-4 py-12'>
                <div class='bg-white rounded-lg shadow-lg w-full md:w-1/2 mx-auto' data-aos='fade-up'>
                    <div class='flex justify-center'>
                        <img class='object-cover object-center rounded-t-lg' 
                        src='{show.PosterPath}'
                        alt='{show.Name}'>
                    </div>
                <div class='p-6'>
                <h2 class='text-xl font-semibold mb-2'>{show.Name}</h2>
                <p class='text-gray-700 text-sm mb-4'>{show.Overview}
                </p>
                <div class='grid grid-cols-2 gap-4'>
                    <div>
                        <p class='text-gray-600 text-xs'>Popularity:</p>
                        <p class='text-sm'>{show.Popularity}</p>
                </div>
                <div>
                    <p class='text-gray-600 text-xs'>Vote Average:</p>
                    <p class='text-sm'>{show.VoteAverage}</p>
                </div>
                <div>
                    <p class='text-gray-600 text-xs'>Vote Count:</p>
                    <p class='text-sm'>{show.VoteCount}</p>
                </div>
             </div>
        </div>
      </div>
    </div>";
    }   
    
}
