public class Periodico : Material, IPrestable
{
    public string Fecha { get; private set; }

    public Periodico(string titulo, string codigo, string fecha) : base(titulo, codigo)
    {
        Fecha = fecha;
    }
    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Fecha: {Fecha}");
    }
    public int ObtenerDiasPrestamo()
    {
        return 3;
    }
}