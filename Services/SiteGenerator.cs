using Assignment4.Component;
using Assignment4.Models;

namespace Assignment4.Services;

public class SiteGenerator {
    private List<TvShow> Shows { get; }
    public string BaseDirPath { get; set; }
    public string WriteDirPath { get; set; }    

    public SiteGenerator(string basePath, string writePath, List<TvShow> shows) {
        /*
        	TODO:
        	Set the instance variables appropriately based on the values passed.
        */        

        this.BaseDirPath = basePath;
        this.WriteDirPath = writePath;
        this.Shows = shows;

    }

    public void GeneratePages() {
        /*
			TODO:
			Create the WriteDirPath directory and move into it.

			Loop through all of the shows in the TvShows list and create
			a web page for each using the methods you've written in this 
			SiteGenerator class. Each web page should be named after the TvShow's
			id. For example, each file will be named <show.Id>.html like 60625.html.
			After writing out all of the shows, the method should move the program
			back out to the BaseDirPath.

			Pseudo Code:
			foreach ( ListOfTvShows ) {
				string page = "";
				page += @"<!DOCTYPE html>
                        <html>";
                
                // Add to the page variable all the other parts of the page

                page += @"</html>"

                // Write out the page using the show's id as the filename like:
                // <show.Id>.html
			}
			
        */

        Directory.CreateDirectory(WriteDirPath);
        Directory.SetCurrentDirectory(WriteDirPath);

       
        foreach(var show in Shows){
            string page = GenerateHeader(show.Name);
            string filename = $"{show.Id}.html";            
            string navi = GenerateNav();
            page += navi;
            
            page += GenerateBody(show);
            
            page += GenerateBottomScriptIncludes();

            page += "</html>";

            File.WriteAllText(filename, page);
            
        }

        Directory.SetCurrentDirectory(BaseDirPath);
    }

    private string GenerateHeader(string title) {
        /*
        	TODO:
			This method generates and returns the markup needed for the
			header HTML. Make sure to include the title passed to this method
			in the appropriate place in the markup.
        */

        return $@"
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset='utf-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1'>
            <link rel='stylesheet' href='https://cdnjs.cloudflare.com/ajax/libs/aos/2.3.4/aos.css' integrity='sha512-1cK78a1o+ht2JcaW6g8OXYwqpev9+6GqOkz9xmBN9iUUhIndKtxwILGWYOSibOKjLsEdjyjZvYDq/cZwNeak0w==' crossorigin='anonymous' referrerpolicy='no-referrer' />
            <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha1/dist/css/bootstrap.min.css' rel='stylesheet' integrity='sha384-GLhlTQ8iRABdZLl6O3oVMWSktQOp6b7In1Zl3/Jr59b6EGGoI1aFkw7cmDA6j6gD' crossorigin='anonymous'/>
            <title>{title}</title>
        </head>";

    	/*
    		TODO: 
    		Make sure to make this the return value that is required.
    		Just returning null for now to avoid compilation errors.k
    	*/
        
    }

    private string GenerateNav(){
        /*
			TODO:
			This method creates a navigation component and returns the 
			HTML generated from it.
        */

    	/*
    		TODO: 
    		Make sure to make this the return value that is required.
    		Just returning null for now to avoid compilation errors.k
    	*/

        NavComponent nav1 = new NavComponent(Shows);
       
        return nav1.GenerateHTML();
            
    }

    private string GenerateBody(TvShow show) {
        /*
			TODO:
			Create an instance of a select component, and an instance
			of a TvShow component.
        */
        string body = "<body>";
        
        
        
        /*
			TODO:
			Generate the HTML for the select component and TvShow component, and
			add this to the body. Finally, add the bottom scripts to the body
			as well.
        */
        
        SelectComponent showMe = new SelectComponent(Shows);
        TvShowComponent showShow = new TvShowComponent(show);
       
        body += showMe.GenerateHTML();

        body += showShow.GenerateHTML();
            
        body += "</body>";

        return body;

        

        
    }

    /*
		This method has already been implemented and does not need to be modified.
    */
    private string GenerateBottomScriptIncludes(){
        return @"
            <script src=""https://cdnjs.cloudflare.com/ajax/libs/aos/2.3.4/aos.js"" integrity=""sha512-A7AYk1fGKX6S2SsHywmPkrnzTZHrgiVT7GcQkLGDe2ev0aWb8zejytzS8wjo7PGEXKqJOrjQ4oORtnimIRZBtw=="" crossorigin=""anonymous"" referrerpolicy=""no-referrer""></script>
            <script src=""https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha1/dist/js/bootstrap.bundle.min.js"" integrity=""sha384-w76AqPfDkMBDXo30jS1Sgez6pr3x5MlQ1ZAGC+nuZB+EYdgRZgiwxhTBTkF7CXvN"" crossorigin=""anonymous""></script>
            <script src=""https://cdn.tailwindcss.com""></script>
            <script type=""text/javascript"">
                AOS.init({
                    duration: 1200,
                });
                
                function getValue() {
                    let dropdown = document.getElementById(""tv-show-select"");
                    let selectedValue = dropdown.value;
                    let url = document.URL;
                    let newUrl = url.split('/').slice(0,-1).join('/') + '/' + selectedValue + '.html';
                    window.location = newUrl;
                }
      
            </script>
        ";
    }

}

