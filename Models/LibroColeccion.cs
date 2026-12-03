public class LibroColeccion : Material
{
    public string Autor { get; private set; }


    public LibroColeccion(string titulo, string codigo, string autor) : base(titulo, codigo)
    {
        Autor = autor;
    }

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Autor: {Autor}");
    }
}