using System;

public class Program
{
    // =====================================================
    // FUNCIÓN: ValidarComprobanteElectronico
    // Retorna: 1 = VÁLIDO, 0 = INVÁLIDO
    // =====================================================
    public static int ValidarComprobanteElectronico(string numero)
    {
        int validar;
        int posGuion, i;
        string serie, correlativo, letra, caracter;

        // 1. Se comprueba si el número recibido está vacío
        if (numero.Length == 0)
        {
            validar = 0;  // si está vacío, se considera inválido
        }
        else
        {
            // 2. Se busca la posición del guión '-' dentro de la cadena
            posGuion = 0;
            i = 1;
            while (i <= numero.Length && posGuion == 0)
            {
                if (numero.Substring(i - 1, 1) == "-")
                {
                    posGuion = i;  // se guarda la posición del guión
                }
                i = i + 1;
            }

            // 3. Si no se encontró guión, el formato es inválido
            if (posGuion == 0)
            {
                validar = 0;
            }
            else
            {
                // 4. Se extraen la serie (parte antes del guión) y el correlativo (parte después)
                serie = numero.Substring(0, posGuion - 1);
                correlativo = numero.Substring(posGuion, numero.Length - posGuion);

                // 5. Se valida que la serie tenga exactamente 4 caracteres
                if (serie.Length != 4)
                {
                    validar = 0;  // si no tiene 4, es inválido
                }
                else
                {
                    // 6. Se valida el primer carácter de la serie: debe ser 'B' o 'F'
                    letra = serie.Substring(0, 1);
                    if (letra != "B" && letra != "F")
                    {
                        validar = 0;  // si no es 'B' ni 'F', es inválido
                    }
                    else
                    {
                        // Se asume que la serie es válida hasta ahora
                        validar = 1;

                        // 7. Se validan los caracteres 2, 3 y 4 de la serie (deben ser dígitos)
                        i = 2;
                        while (i <= 4 && validar == 1)
                        {
                            caracter = serie.Substring(i - 1, 1);
                            if (caracter.CompareTo("0") < 0 || caracter.CompareTo("9") > 0)
                            {
                                validar = 0;  // si algún caracter no es dígito, se invalida
                            }
                            i = i + 1;
                        }

                        // 8. Si la variable validar es 1 (verdadero), se procede a validar el correlativo
                        if (validar == 1)
                        {
                            // 9. Se valida que la longitud del correlativo sea exactamente 8
                            if (correlativo.Length != 8)
                            {
                                validar = 0;  // si no tiene 8, se invalida
                            }
                            else
                            {
                                // 10. Se validan todos los caracteres del correlativo (deben ser dígitos)
                                i = 1;
                                // Se usa un bucle do-while (solicitado por el usuario)
                                do
                                {
                                    caracter = correlativo.Substring(i - 1, 1);
                                    if (caracter.CompareTo("0") < 0 || caracter.CompareTo("9") > 0)
                                    {
                                        validar = 0;  // si algún caracter no es dígito, se invalida
                                    }
                                    i = i + 1;
                                } while (i <= 8 && validar == 1);
                            }
                        }
                    }
                }
            }
        }

        return validar;
    }

    public static void Main()
    {
        // Definir comprobantes Como Cadena;
        // Dimension comprobantes[6];
        string[] comprobantes = new string[6];
        comprobantes[0] = "B123-00032123";
        comprobantes[1] = "A121-32121";
        comprobantes[2] = "F001-00000001";
        comprobantes[3] = "B001-1234567";
        comprobantes[4] = "b123-00032123";
        comprobantes[5] = "";

        int i, resultado;
        string displayItem;

        Console.WriteLine("=== VALIDADOR DE COMPROBANTES ===");

        // Se recorre el arreglo de comprobantes con un bucle for (índices 0 a 5)
        for (i = 0; i <= 5; i++)
        {
            // Se verifica si el comprobante actual está vacío
            if (comprobantes[i].Length == 0)
            {
                displayItem = "(Sin Datos)";  // se asigna un texto representativo para mostrar
            }
            else
            {
                displayItem = comprobantes[i]; // se toma el valor original
            }

            // Se invoca la función de validación, que retorna 1 (válido) o 0 (inválido)
            resultado = ValidarComprobanteElectronico(comprobantes[i]);

            // Se muestra el resultado de la validación
            if (resultado == 1)
            {
                Console.WriteLine($"Validar({displayItem}) -> VALIDO");
            }
            else
            {
                Console.WriteLine($"Validar({displayItem}) -> INVALIDO");
            }
        }
    }
}