// POLITICA ZERO, UN PROGRAMA que nos permite ver informacion sobre la politica, pagando un precio obviamente porque nada es gratis en este mundo.

{
    const double DescuentoMin = 40.00;
    const double DescuentoAplicado = 0.10;


    {
        string[] nombresPases = { "Basico", "Estandar", "Premium" };
        double[] preciosPases = { 10.00, 18.00, 20.00 };

        string[] nombresExtras = { "Graficos", "Traduccion", "Asesoria" };
        double[] preciosExtras = { 5.00, 7.00, 15.00 };

        string[] nombresModalidades = { "Normal", "Urgente (WhatsApp)" };
        double[] recargosModalidades = { 0.00, 4.50 };

        List<int> idsOperacion = new List<int>();
        List<string> clientes = new List<string>();
        List<int> indicesPase = new List<int>();
        List<int> indicesModalidad = new List<int>();
        List<double> totales = new List<double>();
        Dictionary<int, string> justificantes = new Dictionary<int, string>();
        int[,] matrizActividad = new int[nombresPases.Length, nombresModalidades.Length];

        bool puedeVerDhont = false;
        bool puedeVerPartidos = false;
        bool puedeVerElecciones = false;
        bool puedeVerCorrupcion = false;

        int siguienteId = 1;
        bool salir = false;

        while (!salir)
        {
            MostrarMenuPrincipal(puedeVerDhont, puedeVerPartidos, puedeVerElecciones, puedeVerCorrupcion);
            int opcion = LeerEnteroEnRango("Ingrese el numero de la opcion deseada: ", 0, 8);

            switch (opcion)
            {
                case 1:
                    RegistrarOperacion(
                        ref siguienteId, nombresPases, preciosPases,
                        nombresExtras, preciosExtras, nombresModalidades, recargosModalidades,
                        idsOperacion, clientes, indicesPase, indicesModalidad, totales, justificantes,
                        matrizActividad, ref puedeVerDhont, ref puedeVerPartidos,
                        ref puedeVerElecciones, ref puedeVerCorrupcion);
                    break;
                case 2:
                    MostrarResumenSesion(clientes, totales);
                    break;
                case 3:
                    MostrarHistorialYBuscar(idsOperacion, clientes, nombresPases, indicesPase, totales, justificantes);
                    break;
                case 4:
                    MostrarInformeActividad(nombresPases, nombresModalidades, matrizActividad);
                    break;
                case 5:
                    MostrarSeccionDhont(puedeVerDhont);
                    break;
                case 6:
                    MostrarSeccionPartidos(puedeVerPartidos);
                    break;
                case 7:
                    MostrarSeccionElecciones(puedeVerElecciones);
                    break;
                case 8:
                    MostrarSeccionCorrupcion(puedeVerCorrupcion);
                    break;
                case 0:
                    salir = true;
                    double sumaTotal = 0;
                    for (int i = 0; i < totales.Count; i++) sumaTotal += totales[i];
                    Console.WriteLine($"Sesion cerrada. Operaciones: {totales.Count} | Total: {sumaTotal:F2} €");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPulsa una tecla para seguir...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

static void MostrarMenuPrincipal(bool dhont, bool partidos, bool elecciones, bool corrupcion)
{
    Console.WriteLine("===== POLITICAZERO UT3 =====");
    Console.WriteLine("1. Nueva operacion (comprar pase)");
    Console.WriteLine("2. Resumen de la sesion");
    Console.WriteLine("3. Historial y buscar justificante");
    Console.WriteLine("4. Informe de actividad (Pase x Modalidad)");
    Console.WriteLine("5. Ley D'Hondt" + (dhont ? "" : " [BLOQUEADO]"));
    Console.WriteLine("6. Partidos politicos" + (partidos ? "" : " [BLOQUEADO]"));
    Console.WriteLine("7. Elecciones" + (elecciones ? "" : " [BLOQUEADO]"));
    Console.WriteLine("8. Corrupcion" + (corrupcion ? "" : " [BLOQUEADO]"));
    Console.WriteLine("0. Salir");
}

static string LeerTextoObligatorio(string mensaje)
{
    string texto = "";
    while (string.IsNullOrWhiteSpace(texto))
    {
        Console.Write(mensaje);
        texto = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(texto))
            Console.WriteLine("El campo no puede estar vacio.");
    }
    return texto;
}

static int LeerEnteroEnRango(string mensaje, int min, int max)
{
    while (true)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine(), out int valor) && valor >= min && valor <= max)
            return valor;
        Console.WriteLine($"Introduce un numero entero entre {min} y {max}.");
    }
}

#region Selección de pase y extras

    static int ElegirConPrecio(string titulo, string[] opciones, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);

        for (int i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {opciones[i]} - {Euros(precios[i])}");
        }

        return LeerOpcion("Selecciona una opción: ", 1, opciones.Length) - 1;
    }

    static List<string> ElegirExtras(decimal precioBase)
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
                Console.WriteLine($"{i + 1}. Añadir {extra} - {Euros(PreciosExtras[extra])}");
            }

            Console.WriteLine("-1. Quitar un extra añadido");
            Console.WriteLine(" 0. Terminar selección");
            Console.WriteLine($"Extras añadidos: {elegidos.Count}");
            Console.WriteLine($"Importe provisional: {Euros(precioBase + CalcularPrecioExtras(elegidos))}");
            opcion = LeerOpcion("Selecciona una opción: ", -1, disponibles.Count);

            if (opcion == -1)
            {
                QuitarExtra(elegidos);
            }
            else if (opcion > 0)
            {
                string extra = disponibles[opcion - 1];
                if (elegidos.Contains(extra))
                {
                    Console.WriteLine($"Ya has añadido {extra}.");
                }
                else
                {
                    elegidos.Add(extra);
                    Console.WriteLine($"Extra añadido: {extra}.");
                }
            }
        }
        while (opcion != 0);

        return elegidos;
    }

    static void QuitarExtra(List<string> elegidos)
    {
        if (elegidos.Count == 0)
        {
            Console.WriteLine("Todavía no has añadido extras.");
            return;
        }

        for (int i = 0; i < elegidos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {elegidos[i]}");
        }

        int opcion = LeerOpcion("Extra que quieres quitar (0 para volver): ", 0, elegidos.Count);
        if (opcion > 0)
        {
            string extra = elegidos[opcion - 1];
            elegidos.RemoveAt(opcion - 1);
            Console.WriteLine($"Extra retirado: {extra}.");
        }
    }

    #endregion

    #region Registro, cobro y justificante

    static void RegistrarOperacion(
        List<string> clientes,
        List<decimal> importes,
        Dictionary<int, string> tickets,
        int[,] operacionesPorPaseYModalidad,
        ref bool dhont,
        ref bool partidos,
        ref bool elecciones,
        ref bool corrupcion)
    {
        Console.WriteLine();
        Console.WriteLine("--- NUEVA OPERACIÓN ---");
        string cliente = LeerTextoObligatorio("Nombre del cliente: ");
        int pase = ElegirConPrecio("Tipo de pase", Pases, PreciosPases);
        decimal precioBase = PreciosPases[pase];
        List<string> extras = ElegirExtras(precioBase);
        int modalidad = ElegirConPrecio("Modalidad de atención", Modalidades, SuplementosModalidades);
        decimal suplemento = SuplementosModalidades[modalidad];
        string contactoUrgente = "";

        if (modalidad == 1)
        {
            contactoUrgente = LeerTextoObligatorio("Teléfono o WhatsApp urgente: ");
        }

        decimal precioExtras = CalcularPrecioExtras(extras);
        decimal subtotal = precioBase + precioExtras;
        decimal descuento = CalcularDescuento(subtotal);
        decimal total = subtotal - descuento + suplemento;
        string desglose = PrepararDesglose(precioBase, precioExtras, descuento, suplemento, total);

        Console.WriteLine();
        Console.WriteLine("--- RESUMEN DEL IMPORTE ---");
        Console.WriteLine(desglose);
        decimal entregado = Cobrar(total);

        int numero = importes.Count + 1;
        string ticket = $"========== POLITICAZERO - JUSTIFICANTE ==========\nOperación número: {numero}\n"
            + PrepararDetalle(cliente, pase, extras, modalidad, contactoUrgente)
            + "\n-----------------------------------------------\n"
            + desglose
            + $"\nEntregado: {Euros(entregado)}\nCambio: {Euros(entregado - total)}";

        clientes.Add(cliente);
        importes.Add(total);
        tickets.Add(numero, ticket);
        operacionesPorPaseYModalidad[pase, modalidad]++;

        dhont = true;
        partidos = true;
        if (pase >= 1) elecciones = true;
        if (pase == 2) corrupcion = true;

        Console.WriteLine();
        Console.WriteLine(ticket);
    }

    static decimal Cobrar(decimal total)
    {
        decimal entregado;
        do
        {
            entregado = LeerImporte("Importe entregado por el cliente: ");
            if (entregado < total)
            {
                Console.WriteLine("Importe insuficiente. Introduce de nuevo el importe completo.");
            }
        }
        while (entregado < total);

        return entregado;
    }

    static string PrepararDetalle(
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

    static string PrepararDesglose(
        decimal precioBase, decimal extras, decimal descuento, decimal suplemento, decimal total)
    {
        return $"Precio base: {Euros(precioBase)}\n"
            + $"Extras: {Euros(extras)}\n"
            + $"Subtotal: {Euros(precioBase + extras)}\n"
            + $"Descuento: -{Euros(descuento)}\n"
            + $"Suplemento: {Euros(suplemento)}\n"
            + $"TOTAL: {Euros(total)}";
    }

    #endregion
    
    #region  Caja

    static decimal SumarImportes(List<decimal> importes)
    {
        decimal suma = 0m;
        foreach (decimal importe in importes)
        {
            suma += importe;
        }
        return suma;
    } 
    static void MostrarCaja(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("-- caja --");

        if (importes.Count == 0)
        {
            Console.WriteLine("no has hecho ninguna operacion auntio");
            return;
        }

        decimal recaudacion = SumarImportes(importes);
        int posicionMaximo = 0;

        for (int i = 1; i < importes.Count; i++ )
        {
            if importes[i] > importes[posicionMaximo])
            {
                posicionMaximo = i;
            }
        }
        Console.WriteLine($"Operaciones confirmadas: {importes.Count}");
        Console.WriteLine($"Recaudación: {Euros(recaudacion)}");
        Console.WriteLine($"Importe medio: {Euros(recaudacion / importes.Count)}");
        Console.WriteLine($"Operación más alta: {Euros(importes[posicionMaximo])}");
        Console.WriteLine($"Cliente más caro: {clientes[posicionMaximo]}");
    } 
        static void MostrarHistorial(
        List<string> clientes, List<decimal> importes, Dictionary<int, string> tickets)
    {
        Console.WriteLine();
        Console.WriteLine("--- HISTORIAL DE OPERACIONES ---");
    }
}
    #endregion
