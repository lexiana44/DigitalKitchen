using DigitalKitchen;
class Program
{
    static void Main(string[] args)
    {
        List<Plato> platos = new List<Plato>();

        platos.Add(new Pizza("Muzzarella", "Fina"));
        platos.Add(new Ensalada("Ceasar", "Mostaza"));
        platos.Add(new Pizza("Napolitana", "Gruesa"));
        platos.Add(new Ensalada("Mixta", "Vinagreta"));

        foreach (Plato plato in platos)
        {
            Console.WriteLine(plato.Preparar());
        }
    }
}