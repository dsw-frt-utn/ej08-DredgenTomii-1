using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copia = originalValue;
            copia++;
            Product copiaProduct = product;
            copiaProduct.Description = "Nuevo nombre";

            return $"{originalValue} - {copia} - {copiaProduct.Description}";
        }
        
    }
    public class Product
    {
        public string Description { get; set; }
    }
}
