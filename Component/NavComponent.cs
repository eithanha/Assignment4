using Assignment4.Interfaces;
using Assignment4.Models;
namespace Assignment4.Component;
public class NavComponent : IWebComponent
{

    private List<TvShow> tvShowList;

    public NavComponent(List<TvShow> tvShows){
        this.tvShowList = tvShows;
    }

    public string GenerateHTML(){

        return @"
        <nav class='fixed top-0 left-0 right-0 z-10 bg-gray-900 text-white p-4'>
            <div class='max-w-7xl mx-auto'>
                <div class='flex justify-between items-center'>
                <a href='#' class='text-2xl font-bold'>My Website</a>
                <div class='hidden md:flex items-center'>
                    <a href='#' class='px-3 py-2 hover:bg-gray-800'>Home</a>
                    <a href='#' class='px-3 py-2 hover:bg-gray-800'>About</a>
                    <a href='#' class='px-3 py-2 hover:bg-gray-800'>Contact</a>
                </div>
                </div>
            </div>
            </nav>";
    }
}