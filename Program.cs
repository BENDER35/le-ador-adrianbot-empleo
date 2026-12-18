using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LeñadorAdrianBot
{
    class Program
    {
        // Sample offices of Employment in Comunidad de Madrid
        static readonly List<Office> Offices = new()
        {
            new Office { Id = 1, Name = "Oficina de Empleo Alcobendas", Address = "C/ Alcobendas, 1", PostalCode = "28100" },
            new Office { Id = 2, Name = "Oficina de Empleo Alcorcón", Address = "C/ Alcorcón, 5", PostalCode = "28922" },
            new Office { Id = 3, Name = "Oficina de Empleo Fuenlabrada", Address = "C/ Fuenlabrada, 10", PostalCode = "48940" },
            new Office { Id = 4, Name = "Oficina de Empleo Madrid capital", Address = "C/ Alcalá, 52", PostalCode = "28014" },
            new Office { Id = 5, Name = "Oficina de Empleo Móstoles", Address = "C/ Móstoles, 3", PostalCode = "28931" }
        };

        // Types of services
        static readonly string[] ServiceAreas = { "Gestión de prestaciones", "Área de empleo" };
        static readonly string[] ServiceSubareas = { "Formación dentro de la oficina", "Trámites de la demanda" };
        static readonly string[] AppointmentTypes = { "Presencial", "Telefónica" };

        static void Main(string[] args)
        {
            Console.Title = "Leñador Adrian-Bot - Gestor de citas oficinas empleo Madrid";

            // Show program name
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==========================================");
            Console.WriteLine("leñador adrian-bot modo gestor de citas telefonicas o presenciales de las oficinas de empleo de la comunidad de madrid");
            Console.WriteLine("==========================================");
            Console.ResetColor();

            // Try to get postal code from command line args, otherwise prompt interactively
            string postalCode = args.Length > 0 ? args[0] : "";

            // If no postal code provided interactively, ask for it
            if (string.IsNullOrWhiteSpace(postalCode))
            {
                Console.Write("Introduce tu código postal: ");
                postalCode = Console.ReadLine() ?? "";
            }

            // Filter offices by postal code
            var matchingOffices = Offices.Where(o => o.PostalCode == postalCode).ToList();
            if (matchingOffices.Count == 0)
            {
                Console.WriteLine("No hay oficinas de empleo con ese código postal. Intenta con otro.");
                return;
            }

            // 3. Elegir parte: gestión de prestaciones o área de empleo
            Console.WriteLine("\nElige la parte:");
            for (int i = 0; i < ServiceAreas.Length; i++)
                Console.WriteLine($"{i + 1}. {ServiceAreas[i]}");
            int choiceArea = GetIntInput("Opción ", ServiceAreas.Length);
            string selectedArea = ServiceAreas[choiceArea - 1];

            // 4. Elegir entre formación dentro de la oficina o tramites de la demanda
            Console.WriteLine("\nElige el subárea:");
            for (int i = 0; i < ServiceSubareas.Length; i++)
                Console.WriteLine($"{i + 1}. {ServiceSubareas[i]}");
            int choiceSub = GetIntInput("Opción ", ServiceSubareas.Length);
            string selectedSub = ServiceSubareas[choiceSub - 1];

            // 5. El siguiente lo que cubre eso (we'll just ask for description)
            Console.WriteLine("\nIndica qué cubre esta elección (ej. desempleo, formación, etc.):");
            string covers = Console.ReadLine() ?? "";

            // 6. DNI
            Console.Write("Introduce tu DNI: ");
            string dni = Console.ReadLine() ?? "";

            // 7. Tipo de cita
            Console.WriteLine("\nTipo de cita:");
            for (int i = 0; i < AppointmentTypes.Length; i++)
                Console.WriteLine($"{i + 1}. {AppointmentTypes[i]}");
            int choiceType = GetIntInput("Opción ", AppointmentTypes.Length);
            string selectedType = AppointmentTypes[choiceType - 1];

            // 8. Seleccionar oficina (entre matchingOffices)
            Console.WriteLine("\nOficinas disponibles para tu código postal:");
            for (int i = 0; i < matchingOffices.Count; i++)
                Console.WriteLine($"{i + 1}. {matchingOffices[i].Name} ({matchingOffices[i].Address})");
            int choiceOffice = GetIntInput("Opción ", matchingOffices.Count);
            Office selectedOffice = matchingOffices[choiceOffice - 1];

            // 9. Teclan datos personales (nombre, etc.)
            Console.Write("Nombre y apellidos: ");
            string fullName = Console.ReadLine() ?? "";
            Console.Write("Teléfono de contacto: ");
            string phone = Console.ReadLine() ?? "";
            Console.Write("Correo electrónico: ");
            string email = Console.ReadLine() ?? "";

            // 10. Simular envío de código al teléfono
            Console.WriteLine("\nSe envía un código de verificación al teléfono " + phone + "...");
            // Simulate a 4-digit code
            Random rnd = new Random();
            string verificationCode = rnd.Next(1000, 9999).ToString();
            Console.WriteLine("Se ha enviado el código " + verificationCode + " a tu teléfono. Por favor, introdúcelo:");

            string enteredCode = Console.ReadLine() ?? "";
            if (enteredCode != verificationCode)
            {
                Console.WriteLine("El código no coincide. Inténtalo de nuevo.");
                return;
            }

            // 11. Cita establecida y código de cita
            string appointmentCode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Cita establecida correctamente.");
            Console.WriteLine("Código de cita: " + appointmentCode);
            Console.WriteLine("==========================================");

            // 12. Guardar código en un txt
            string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "leñador-adrianbot-cita.txt");
            using (StreamWriter sw = new StreamWriter(savePath, append: true))
            {
                sw.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Cita - Código: {appointmentCode} - Oficina: {selectedOffice.Name} - DNI: {dni}");
            }
            Console.WriteLine("El código de la cita ha sido guardado en: " + savePath);

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        static int GetIntInput(string prompt, int max)
        {
            while (true)
            {
                Console.Write(prompt + " (1-" + max + "): ");
                if (int.TryParse(Console.ReadLine(), out int val) && val >= 1 && val <= max)
                    return val;
                Console.WriteLine("Entrada inválida, intenta de nuevo.");
            }
        }
    }

    class Office
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
    }
}