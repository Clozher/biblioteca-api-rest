public class Enciclopedia : Material
{
    public int Volumen { get; private set; }

    public Enciclopedia(string titulo, string codigo, int volumen) : base(titulo, codigo)
    {
        Volumen = volumen;
    }

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Volumen: {Volumen}");
    }
}
