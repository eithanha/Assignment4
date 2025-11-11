using Assignment4.Interfaces;
namespace Assignment4.Component;


public abstract class BaseWebComponent : IWebComponent{
    public BaseWebComponent(string id){
        this.Id = id;
    }

    public string Id { get; set; }

    public abstract string GenerateHTML();
}