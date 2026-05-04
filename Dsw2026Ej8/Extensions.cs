using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public static class Extensions
    {
        public static string ToProductCode(this string code)
        {
            if (code == null)
            {
                return "SIN-CODIGO";
            }

            // - Trim(): Elimina espacios al inicio y final
            // - ToUpper(): Pasa a mayusculas
            // - Replace("x", "y"): Reemplaza un texto por otro
            return code.Trim().ToUpper().Replace(" ", "-");
        }
    }
}
