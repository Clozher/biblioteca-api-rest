public class Revista : Material, IPrestable
{
    public int NumeroEdicion { get; private set; }

    public Revista(string titulo, string codigo, int numeroEdicion) : base(titulo, codigo)
    {
        NumeroEdicion = numeroEdicion;
    }

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Edicion: {NumeroEdicion}");
    }

    public int ObtenerDiasPrestamo()
    {
        return 7;
    }

}