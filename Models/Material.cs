using System.Text.Json.Serialization;
[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(Libro), "Libro")]
[JsonDerivedType(typeof(Revista), "Revista")]
[JsonDerivedType(typeof(LibroColeccion), "LibroColeccion")]
[JsonDerivedType(typeof(Enciclopedia), "Enciclopedia")]
[JsonDerivedType(typeof(Periodico), "Periodico")]
public abstract class Material
{
    public int Id { get; internal set; }
    public string Titulo { get; internal set;}
    public string Codigo { get; }

    public Material(string titulo, string codigo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ArgumentException("El titulo no puede estar vacio");
        }
        Titulo = titulo;
        Codigo = codigo;
    }

    public virtual void MostrarInfo()
    {
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Código: {Codigo}");
        Console.WriteLine($"Id: {Id}");
    }
}