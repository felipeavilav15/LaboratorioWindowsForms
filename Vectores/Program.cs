static int CalcularLongitud(string cadena)
{
    int contador = 0;
    foreach (char c in cadena)
    {
        contador++;
    }
    return contador;
}

string texto = "Pascual Bravo";
Console.WriteLine("La longitud calculada es: " + CalcularLongitud(texto));
