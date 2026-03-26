using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class MatrizTransicion
    {
        // Columnas:
        // 0 = Letra o '_', 1 = Dígito, 2 = Espacio en blanco, 3 = Otro símbolo (por ejemplo: operadores, delimitadores, etc.)

        // Estados o RENGLONeS:
        // 0 = inicial, 1 = leyendo ID / palabra reservada, 2 = leyendo número entero

        // Valores ACEPTADOS:
        // 100 = aceptar ID/palabra reservada, 200 = aceptar número entero, >500 = error léxico

        private readonly int[,] _matriz =
        {
      //   L   D   ESP OTRO SIMB PUNTO SLASH
    {   1,  2,   0,  501,  3,   501,   6 }, // estado 0
    {   1,  1, 100,  100, 100,  100,  100 }, // estado 1 (ID)
    { 501,  2, 200,  200, 200,    4,  200 }, // estado 2 (entero → posible real)
    { 301,301, 301,  301, 301,  301,  301 }, // estado 3 (símbolos simples)
    { 501,  5, 501,  501, 501,  501,  501 }, // estado 4 (punto decimal → real)
    { 501,  5, 400,  400, 400,  400,  400 }, // estado 5 (número real aceptado)
    { 501, 501, 501,  501, 501,  501,  7 },  // estado 6 (primer '/')
    { 501, 501, 501,  501, 501,  501, 500 }, // estado 7 (comentario // → ignorar)

        };

        public int ObtenerColumna(char c)
        {
            if (char.IsLetter(c) || c == '_')
                return 0; // columna de letras/underscore

            if (char.IsDigit(c))
                return 1; // dígito

            if (char.IsWhiteSpace(c))
                return 2; // espacios

            if (";=/+-*><:(){},'".Contains(c))
                return 4;

           
            return 3; // otros caracteres  
        }

        public int SiguienteEstado(int estado, int columna)
        {
            // Segun la cantidad de estados
            if (estado < 0 || estado > _matriz.GetUpperBound(0))
            {
                return 501;
            }

            return _matriz[estado, columna];
        }


    }
}
