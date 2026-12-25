// POLITICA ZERO, UN PROGRAMA que nos permite ver informacion sobre la politica, pagando un precio obviamente porque nada es gratis en este mundo.

using System;
using System.Collections;
using System.Collections.Generic;

namespace PoliticaZero;

class Program
{
    const decimal DescuentoMin = 40.00m;
    const decimal DescuentoAplicado = 0.10m;

    #region Catalogo y precios

    // arrays paralelos 
    static string[] Pases = { "Basico", "Estandar", "Premium" };
    static decimal[] PreciosPases = { 10m, 18m, 20m };

    // modalidades de atencion, lo normal es gratis y el whatsapp pues no
    static string[] Modalidades = { "Normal", "Urgente (WhatsApp)" };
    static decimal[] SuplementosModalidades = { 0m, 4.50m };

    // diccionario de extras pa buscar por nombre rapido
    static Dictionary<string, decimal> PreciosExtras = new Dictionary<string, decimal>
    {
        { "Graficos", 5m },
        { "Traduccion", 7m },
        { "Asesoria", 15m }
    };

    static decimal SumaExtras(List<string> elegidos)
    {
        decimal total = 0m;
        foreach (string extra in elegidos)
        {
            total += PreciosExtras[extra];
        }
        return total;
    }

    static decimal SacarDescuento(decimal subtotal)
    {
        // si se pasa d 40 pavos le damos un descuento del 10%%%
        if (subtotal >= DescuentoMin)
        {
            return subtotal * DescuentoAplicado;
        }
        return 0m;
    }

    #endregion

    #region Menu y arranque

    static void Main()
    {
        // historial en paralelo, misma posicion = misma compra
        List<int> idsOperacion = new List<int>();
        List<string> clientes = new List<string>();
        List<int> indicesPase = new List<int>();
        List<int> indicesModalidad = new List<int>();
        List<decimal> importes = new List<decimal>();

        // justificantes guardados x numero de operacion
        Dictionary<int, string> tickets = new Dictionary<int, string>();

        // matriz pase x modalidad pa el informe final
        int[,] recuentoActividad = new int[Pases.Length, Modalidades.Length];

        // al empezar todo bloqueao hasta q suelten pasta
        bool puedeVerDhont = false;
        bool puedeVerPartidos = false;
        bool puedeVerElecciones = false;
        bool puedeVerCorrupcion = false;

        int siguienteId = 1;
        int opcion;

        do
        {
            PintarMenu(puedeVerDhont, puedeVerPartidos, puedeVerElecciones, puedeVerCorrupcion);
            opcion = PedirRango("Ingrese el numero de la opcion deseada: ", 0, 8);

            switch (opcion)
            {
                case 1:
                    HacerCompra(
                        ref siguienteId, idsOperacion, clientes, indicesPase, indicesModalidad,
                        importes, tickets, recuentoActividad,
                        ref puedeVerDhont, ref puedeVerPartidos,
                        ref puedeVerElecciones, ref puedeVerCorrupcion);
                    break;
                case 2:
                    VerCaja(clientes, importes);
                    break;
                case 3:
                    VerHistorial(idsOperacion, clientes, indicesPase, importes, tickets);
                    break;
                case 4:
                    VerInforme(recuentoActividad, Pases, Modalidades);
                    break;
                case 5:
                    VerUltimaFicha(clientes, importes);
                    break;
                case 6:
                    VerDhont(puedeVerDhont);
                    break;
                case 7:
                    VerPartidosYElecciones(puedeVerPartidos, puedeVerElecciones);
                    break;
                case 8:
                    VerCorrupcion(puedeVerCorrupcion);
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPulsa una tecla para seguir...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        while (opcion != 0);

        Console.WriteLine($"Sesion cerrada. Operaciones: {importes.Count} | Total: {FormatearEuros(SumarPasta(importes))}");
    }

    static void PintarMenu(bool dhont, bool partidos, bool elecciones, bool corrupcion)
    {
        Console.WriteLine("===== POLITICAZERO UT3 =====");
        Console.WriteLine("1. Nueva operacion (comprar pase)");
        Console.WriteLine("2. Resumen de la sesion");
        Console.WriteLine("3. Historial y buscar justificante");
        Console.WriteLine("4. Informe de actividad (Pase x Modalidad)");
        Console.WriteLine("5. Ficha de la ultima operacion");
        Console.WriteLine("6. Ley D'Hondt" + (dhont ? "" : " [BLOQUEADO]"));
        Console.WriteLine("7. Partidos y elecciones" + (partidos ? "" : " [BLOQUEADO]"));
        Console.WriteLine("8. Corrupcion" + (corrupcion ? "" : " [BLOQUEADO]"));
        Console.WriteLine("0. Salir");
    }

    #endregion

    #region Pases y extras

    static int ElegirDeLista(string titulo, string[] opciones, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);

        for (int i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {opciones[i]} - {FormatearEuros(precios[i])}");
        }

        // restamos 1 pq el usuario ve 1..N y el array va d 0..N-1
        return PedirOpcion("Selecciona una opcion: ", 1, opciones.Length) - 1;
    }

    static List<string> TocarExtras(decimal precioBase)
    {
        List<string> disponibles = new List<string>(PreciosExtras.Keys);
        List<string> elegidos = new List<string>();
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("--- EXTRAS DISPONIBLES ---");
            for (int i = 0; i < disponibles.Count; i++)
            {
                string extra = disponibles[i];
                Console.WriteLine($"{i + 1}. Anadir {extra} - {FormatearEuros(PreciosExtras[extra])}");
            }

            Console.WriteLine("-1. Quitar un extra anadido");
            Console.WriteLine(" 0. Terminar seleccion");
            Console.WriteLine($"Extras anadidos: {elegidos.Count}");
            Console.WriteLine($"Importe provisional: {FormatearEuros(precioBase + SumaExtras(elegidos))}");
            opcion = PedirOpcion("Selecciona una opcion: ", -1, disponibles.Count);

            if (opcion == -1)
            {
                BorrarExtra(elegidos);
            }
            else if (opcion > 0)
            {
                string extra = disponibles[opcion - 1];
                // evito duplicados xq sino nos denuncian por cobrar 2 veces una cosa y nos meten a prision
                if (elegidos.Contains(extra))
                {
                    Console.WriteLine($"Ya has anadido {extra}.");
                }
                else
                {
                    elegidos.Add(extra);
                    Console.WriteLine($"Extra anadido: {extra}.");
                }
            }
        }
        while (opcion != 0);

        return elegidos;
    }

    static void BorrarExtra(List<string> elegidos)
    {
        if (elegidos.Count == 0)
        {
            Console.WriteLine("Todavia no has anadido extras.");
            return;
        }

        for (int i = 0; i < elegidos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {elegidos[i]}");
        }

        int opcion = PedirOpcion("Extra que quieres quitar (0 para volver): ", 0, elegidos.Count);
        if (opcion > 0)
        {
            string extra = elegidos[opcion - 1];
            elegidos.RemoveAt(opcion - 1);
            Console.WriteLine($"Extra retirado: {extra}.");
        }
    }

    #endregion

    #region Compra, cobro y ticket

    static void HacerCompra(
        ref int siguienteId,
        List<int> idsOperacion,
        List<string> clientes,
        List<int> indicesPase,
        List<int> indicesModalidad,
        List<decimal> importes,
        Dictionary<int, string> tickets,
        int[,] recuentoActividad,
        ref bool dhont,
        ref bool partidos,
        ref bool elecciones,
        ref bool corrupcion)
    {
        Console.WriteLine();
        Console.WriteLine("--- NUEVA OPERACION ---");
        string cliente = PedirTexto("Nombre del cliente: ");
        int pase = ElegirDeLista("Tipo de pase", Pases, PreciosPases);
        decimal precioBase = PreciosPases[pase];
        List<string> extras = TocarExtras(precioBase);
        int modalidad = ElegirDeLista("Modalidad de atencion", Modalidades, SuplementosModalidades);
        decimal suplemento = SuplementosModalidades[modalidad];
        string contactoUrgente = "";

        // solo pido telefono si elige urgencia, si no pa q molestarlo
        if (modalidad == 1)
        {
            contactoUrgente = PedirTexto("Telefono o WhatsApp urgente: ");
        }

        decimal precioExtras = SumaExtras(extras);
        decimal subtotal = precioBase + precioExtras;
        decimal descuento = SacarDescuento(subtotal);
        decimal total = subtotal - descuento + suplemento;
        string desglose = ArmarDesglose(precioBase, precioExtras, descuento, suplemento, total);

        Console.WriteLine();
        Console.WriteLine("--- RESUMEN DEL IMPORTE ---");
        Console.WriteLine(desglose);
        decimal entregado = PasarPorCaja(total);

        int numero = siguienteId++;
        string ticket = $"========== POLITICAZERO - JUSTIFICANTE ==========\nOperacion numero: {numero}\n"
            + ArmarDetalle(cliente, pase, extras, modalidad, contactoUrgente)
            + "\n-----------------------------------------------\n"
            + desglose
            + $"\nEntregado: {FormatearEuros(entregado)}\nCambio: {FormatearEuros(entregado - total)}";

        // guardamos todo d golpe al confirmar pa no descuadrar listas ni matriz
        idsOperacion.Add(numero);
        clientes.Add(cliente);
        indicesPase.Add(pase);
        indicesModalidad.Add(modalidad);
        importes.Add(total);
        tickets[numero] = ticket;
        recuentoActividad[pase, modalidad]++;

        // esto hace q al comprar un pase d estos tenga x cosa el cliente
        dhont = true;
        partidos = true;
        if (pase >= 1) elecciones = true;
        if (pase == 2) corrupcion = true;

        Console.WriteLine();
        Console.WriteLine(ticket);
    }

    static decimal PasarPorCaja(decimal total)
    {
        decimal entregado;
        do
        {
            entregado = PedirPasta("Importe entregado por el cliente: ");
            if (entregado < total)
            {
                Console.WriteLine("Importe insuficiente. Introduce de nuevo el importe completo.");
            }
        }
        while (entregado < total);

        return entregado;
    }

    static string ArmarDetalle(
        string cliente, int pase, List<string> extras, int modalidad, string contactoUrgente)
    {
        string detalle = $"Cliente: {cliente}\nPase: {Pases[pase]}\nExtras:";

        if (extras.Count == 0)
        {
            detalle += "\n  Ninguno";
        }
        else
        {
            foreach (string extra in extras)
            {
                detalle += $"\n  - {extra}";
            }
        }

        detalle += $"\nModalidad: {Modalidades[modalidad]}";
        if (modalidad == 1)
        {
            detalle += $"\nContacto urgente: {contactoUrgente}";
        }

        return detalle;
    }

    static string ArmarDesglose(
        decimal precioBase, decimal extras, decimal descuento, decimal suplemento, decimal total)
    {
        return $"Precio base: {FormatearEuros(precioBase)}\n"
            + $"Extras: {FormatearEuros(extras)}\n"
            + $"Subtotal: {FormatearEuros(precioBase + extras)}\n"
            + $"Descuento: -{FormatearEuros(descuento)}\n"
            + $"Suplemento: {FormatearEuros(suplemento)}\n"
            + $"TOTAL: {FormatearEuros(total)}";
    }

    #endregion

    #region Caja, historial e informes

    static decimal SumarPasta(List<decimal> importes)
    {
        decimal suma = 0m;
        foreach (decimal importe in importes)
        {
            suma += importe;
        }
        return suma;
    }

    static void VerCaja(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("-- caja --");

        if (importes.Count == 0)
        {
            Console.WriteLine("no has hecho ninguna operacion auntio");
            return;
        }

        decimal recaudacion = SumarPasta(importes);
        int posicionMaximo = 0;

        // con '>' estricto si empatan me quedo con el primero
        for (int i = 1; i < importes.Count; i++)
        {
            if (importes[i] > importes[posicionMaximo])
            {
                posicionMaximo = i;
            }
        }

        Console.WriteLine($"Operaciones confirmadas: {importes.Count}");
        Console.WriteLine($"Recaudacion: {FormatearEuros(recaudacion)}");
        Console.WriteLine($"Importe medio: {FormatearEuros(recaudacion / importes.Count)}");
        Console.WriteLine($"Operacion mas alta: {FormatearEuros(importes[posicionMaximo])}");
        Console.WriteLine($"Cliente mas caro: {clientes[posicionMaximo]}");
    }

    static void VerHistorial(
        List<int> idsOperacion,
        List<string> clientes,
        List<int> indicesPase,
        List<decimal> importes,
        Dictionary<int, string> tickets)
    {
        Console.WriteLine();
        Console.WriteLine("--- HISTORIAL DE OPERACIONES ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("El historial esta vacio.");
            return;
        }

        for (int i = 0; i < idsOperacion.Count; i++)
        {
            Console.WriteLine($"#{idsOperacion[i]}  {clientes[i]}  {Pases[indicesPase[i]]}  {FormatearEuros(importes[i])}");
        }

        int numero;
        do
        {
            numero = LeerEntero("Numero de justificante (0 para volver): ");
            if (tickets.ContainsKey(numero))
            {
                Console.WriteLine();
                Console.WriteLine(tickets[numero]);
            }
            else if (numero != 0)
            {
                Console.WriteLine("No hay ningun justificante con ese numero.");
            }
        }
        while (numero != 0);
    }

    static void VerInforme(int[,] operaciones, string[] pases, string[] modalidades)
    {
        const string separador = " | ";

        Console.WriteLine();
        Console.WriteLine("--- OPERACIONES POR PASE Y MODALIDAD ---");
        Console.Write("Pase");
        foreach (string modalidad in modalidades)
        {
            Console.Write(separador + modalidad);
        }
        Console.WriteLine(separador + "Total");

        int[] totalesModalidad = new int[operaciones.GetLength(1)];
        int totalGeneral = 0;

        // doble bucle pa sumar filas, columnas y el total d la sesion
        for (int fila = 0; fila < operaciones.GetLength(0); fila++)
        {
            Console.Write(pases[fila]);
            int totalFila = 0;

            for (int col = 0; col < operaciones.GetLength(1); col++)
            {
                int cantidad = operaciones[fila, col];
                Console.Write(separador + cantidad);
                totalFila += cantidad;
                totalesModalidad[col] += cantidad;
            }

            Console.WriteLine(separador + totalFila);
            totalGeneral += totalFila;
        }

        Console.Write("Total");
        foreach (int totalMod in totalesModalidad)
        {
            Console.Write(separador + totalMod);
        }
        Console.WriteLine(separador + totalGeneral);
    }

    static void VerUltimaFicha(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("--- FICHA DE LA ULTIMA OPERACION ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("Todavia no se ha confirmado ninguna operacion.");
            return;
        }

        int ultimo = importes.Count - 1;
        // ficha rapida en ArrayList xq lo pedia el guion
        ArrayList ficha = new ArrayList { ultimo + 1, clientes[ultimo], importes[ultimo] };

        Console.WriteLine($"Operacion numero: {ficha[0]}");
        Console.WriteLine($"Cliente: {ficha[1]}");
        Console.WriteLine($"Total: {FormatearEuros(Convert.ToDecimal(ficha[2]))}");
    }

    #endregion

    #region Secciones UT2

    static void VerDhont(bool desbloqueado)
    {
        if (!desbloqueado) { Console.WriteLine("[BLOQUEADO] Compra un pase (opcion 1)."); return; }
        int total = PedirRango("Votos totales: ", 1, int.MaxValue);
        int partido = PedirRango("Votos del partido: ", 0, total);
        decimal pct = partido * 100m / total;
        Console.WriteLine($"Porcentaje: {pct:F2}% -> {(pct >= 3m ? "Entra" : "No entra")}");
        Console.WriteLine($"Cocientes /1, /2, /3: {partido:F2}, {partido / 2m:F2}, {partido / 3m:F2}");
    }

    static void VerPartidosYElecciones(bool partidos, bool elecciones)
    {
        if (!partidos) { Console.WriteLine("[BLOQUEADO] Compra un pase (opcion 1)."); return; }
        Console.WriteLine("Partidos: PP, PSOE, VOX, Sumar.");
        if (elecciones)
        {
            Console.WriteLine("Generales 2023: PP 137, PSOE 121, VOX 33, SUMAR 31.");
        }
    }

    static void VerCorrupcion(bool corrupcion)
    {
        // esto solo va si pillo el premium
        if (!corrupcion) { Console.WriteLine("[BLOQUEADO] Solo pase Premium."); return; }
        Console.WriteLine("Casos principales: ERE, Malaya, Acuamed, Gurtel/Punica.");
    }

    #endregion

    #region Lecturas

    static string LeerLinea(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine() ?? "";
    }

    static string PedirTexto(string mensaje)
    {
        string texto;
        do
        {
            texto = LeerLinea(mensaje).Trim();
            if (texto == "") Console.WriteLine("Este dato es obligatorio.");
        }
        while (texto == "");
        return texto;
    }

    static int LeerEntero(string mensaje) => int.Parse(LeerLinea(mensaje).Trim());

    static int PedirRango(string mensaje, int min, int max)
    {
        while (true)
        {
            // TryParse evita q reviente el programa si meten letras x error
            if (int.TryParse(LeerLinea(mensaje).Trim(), out int valor) && valor >= min && valor <= max)
                return valor;
            Console.WriteLine($"Introduce un numero entero entre {min} y {max}.");
        }
    }

    static int PedirOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;
        do
        {
            opcion = LeerEntero(mensaje);
            if (opcion < minimo || opcion > maximo)
                Console.WriteLine($"Selecciona una opcion entre {minimo} y {maximo}.");
        }
        while (opcion < minimo || opcion > maximo);
        return opcion;
    }

    static decimal PedirPasta(string mensaje)
    {
        decimal importe;
        do
        {
            importe = decimal.Parse(LeerLinea(mensaje).Trim());
            if (importe < 0m || importe > 10000m)
                Console.WriteLine("Introduce un importe numerico valido.");
        }
        while (importe < 0m || importe > 10000m);
        return importe;
    }

    static string FormatearEuros(decimal importe) => importe.ToString("F2") + " €";

    #endregion
}
