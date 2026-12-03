
public class Libro : Material, IPrestable, IRenovable
{
    public string Autor { get; private set; }

    public Libro(string titulo, string codigo, string autor) : base(titulo, codigo)
    {
        Autor = autor;
    }
    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Autor: {Autor}");
    }
    public int ObtenerDiasPrestamo()
    {
        return 14;
    }
    public int Renovar()
    {
        return 7;
    }
}