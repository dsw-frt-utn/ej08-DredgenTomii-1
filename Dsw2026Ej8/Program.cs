namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductHelper helper = new ProductHelper();

            long codigo = 123;
            string descripcion = "Teclado Mecanico RGB";
            decimal precio = 45000.50m;

            string resultado = helper.ObtenerEtiquetaProducto(codigo, descripcion, precio);

            Console.WriteLine(resultado);

            Problema2 ej2 = new Problema2();
            string resumen = ej2.CrearResumenVenta(234, "Teclado", 2, 1500.50m);
            Console.WriteLine("");
            Console.WriteLine(resumen);

            int numero = 100;
            Product producto = new Product { Description = "Producto Original" };

            Problema3 ej3 = new Problema3();
            string resultado2 = ej3.CompararCopias(numero, producto);
            Console.WriteLine("");
            Console.WriteLine(resultado2);

            Problema4 ej4 = new Problema4();
            double notaFinal = ej4.CalcularPromedio(12,5,6);
            Console.WriteLine("");
            Console.WriteLine(notaFinal);

            Problema5 problema5 = new Problema5();

            Sale miVentaMinorista = new RetailSale { Amount = 1000m };

            Sale miVentaMayorista = new WholesaleSale { Amount = 1000m };

            Console.WriteLine("");

            decimal totalMinorista = problema5.ObtenerImporteFinal(miVentaMinorista);
            Console.WriteLine($"Total Venta Minorista: ${totalMinorista}");

            decimal totalMayorista = problema5.ObtenerImporteFinal(miVentaMayorista);
            Console.WriteLine($"Total Venta Mayorista: ${totalMayorista}");


            Problema6 ej6 = new Problema6();
            Console.WriteLine("");

            string prueba1 = "   ab 15 cd   ";
            Console.WriteLine(ej6.NormalizarCodigoProducto(prueba1));
            
            string prueba2 = null;
            Console.WriteLine(ej6.NormalizarCodigoProducto(prueba2));
        }
    }
}
