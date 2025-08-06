namespace InterfacesDemoCSharp_62;

public interface IAnimal
{
    //cannot have fields in an interface

    public int Age { get; set; }
    public string Diet { get; set; }
    
    //interface methods will ALWAYS be stubbed out methods
    //interface methods are completely abstract even though we never use the keyword

    public void Move();
}