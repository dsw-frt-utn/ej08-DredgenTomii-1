namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductHelper helper = new ProductHelper();
     
            long codigo = 123;
            string descripcion = "Teclado Mecánico RGB";
            decimal precio = 45000.50m;

            string resultado = helper.ObtenerEtiquetaProducto(codigo, descripcion, precio);

            Console.WriteLine(resultado);
        }
    }
}
