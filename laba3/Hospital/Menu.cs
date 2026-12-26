namespace Hospital;

public class Menu
{
    private const int Today = 100;
    private readonly Receptionist _reception;
    private readonly Pharmacist _pharmacist;
    private readonly Surgeon _doctor;
    private readonly Department _department = new("Хирургия");
    private readonly Ward _ward = new(1, 3);
    private readonly Schedule _schedule = new(Today);
    private readonly PharmacyStock _stock = new();
    private readonly List<Patient> _patients = new();
    private readonly Dictionary<int, Appointment> _appointments = new();
    private readonly Dictionary<int, Invoice> _invoices = new();
    private readonly Medication[] _medications =
    {
        new("Парацетамол", "парацетамол", 15_000, false),
        new("Амоксициллин", "пенициллин", 40_000, true)
    };
    private int _nextCard = 1;
    private int _nextAppointment = 1;

    public Menu()
    {
        var address = new Address("Москва", "Лесная 1", "101000");
        var contact = new ContactInfo("+79990001122", "clinic@mail.ru");
        Person Make(string name) => new(name, 1985, address, contact);
        _doctor = new Surgeon(10, Make("Анна Смирнова"), 20_000_000, new Specialization("хирург", 300_000), 3);
        _reception = new Receptionist(11, Make("Ольга"), 6_000_000);
        _pharmacist = new Pharmacist(12, Make("Пётр"), 8_000_000);
        _department.AddWard(_ward);
        _department.Hire(_doctor);
        var supplier = new Supplier("ФармСнаб");
        foreach (var m in _medications) supplier.Deliver(_stock, m, 50, Today + 365);
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("""

                ===== БОЛЬНИЦА =====
                 1. Зарегистрировать пациента
                 2. Список пациентов
                 3. Добавить аллергию
                 4. Записать на приём
                 5. Отменить запись
                 6. Госпитализировать
                 7. Выписать из палаты
                 8. Выдать лекарство
                 9. Пополнить баланс
                10. Оплатить счёт
                11. Демонстрация всех сценариев
                 0. Выход
                """);
            try
            {
                switch (ReadInt("Выбор: "))
                {
                    case 1: Register(); break;
                    case 2: ListPatients(); break;
                    case 3: AddAllergy(); break;
                    case 4: Book(); break;
                    case 5: Cancel(); break;
                    case 6: _department.Hospitalize(FindPatient()); Done("Пациент в палате"); break;
                    case 7: _ward.Discharge(FindPatient()); _ward.CleanAll(); Done("Пациент выписан"); break;
                    case 8: Dispense(); break;
                    case 9: FindPatient().Deposit(ReadInt("Сумма в рублях: ", 1, 1_000_000) * 100L); Done("Баланс пополнен"); break;
                    case 10: Pay(); break;
                    case 11: Demo.Run(); break;
                    case 0: return;
                    default: Console.WriteLine("Нет такого пункта"); break;
                }
            }
            catch (HospitalException e) { Console.WriteLine("[ОШИБКА] " + e.Message); }
            catch (EndOfStreamException) { return; }
        }
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private static int ReadInt(string prompt, int min = 0, int max = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value) && value >= min && value <= max) return value;
            Console.WriteLine("Введите целое число из допустимого диапазона");
        }
    }

    private static void Done(string message) => Console.WriteLine("[OK] " + message);

    private Patient FindPatient() => _reception.FindPatient(ReadInt("Номер карты: "));

    private Invoice InvoiceFor(Patient p)
    {
        if (!_invoices.TryGetValue(p.CardNumber, out var invoice))
            _invoices[p.CardNumber] = invoice = new Invoice(p);
        return invoice;
    }

    private void Register()
    {
        string name = ReadText("ФИО: ");
        int year = ReadInt("Год рождения: ", 1900, 2026);
        var contact = new ContactInfo(ReadText("Телефон: "), ReadText("Email: "));
        if (!contact.IsValidEmail()) throw new InvalidDataException("email");
        var address = new Address(ReadText("Город: "), ReadText("Улица, дом: "), ReadText("Индекс: "));
        var patient = new Patient(_nextCard, new Person(name, year, address, contact), new BloodType('O', true));
        _reception.RegisterPatient(patient);
        _patients.Add(patient);
        Done($"Номер карты: {_nextCard++}");
    }

    private void ListPatients()
    {
        if (_patients.Count == 0) Console.WriteLine("Пациентов пока нет");
        foreach (var p in _patients) Console.WriteLine($"{p.CardNumber}. {p.Name}, возраст {p.CalculateAge(2026)}");
    }

    private void AddAllergy()
    {
        var patient = FindPatient();
        patient.Record.RegisterAllergy(new Allergy(ReadText("Вещество (например, пенициллин): ").ToLower(), 3));
        Done("Аллергия записана");
    }

    private void Book()
    {
        var patient = FindPatient();
        var appointment = _schedule.Book(patient, _doctor, ReadInt("Час приёма (9-17): ", 9, 17));
        InvoiceFor(patient).AddItem(new ServiceItem("Приём", _doctor.QuoteVisit(false)));
        _appointments[_nextAppointment] = appointment;
        Done($"Номер записи: {_nextAppointment++}");
    }

    // Стоимость приёма остаётся в счёте: отмена платная
    private void Cancel()
    {
        int id = ReadInt("Номер записи: ");
        if (!_appointments.TryGetValue(id, out var appointment)) throw new InvalidDataException("нет такой записи");
        appointment.Cancel();
        Done("Запись отменена (приём остаётся в счёте)");
    }

    private void Dispense()
    {
        var patient = FindPatient();
        var medication = _medications[ReadInt("1 - Парацетамол, 2 - Амоксициллин: ", 1, 2) - 1];
        var rx = new Prescription(_doctor, medication, new Dosage(500, 2, 5));
        _pharmacist.Dispense(rx, patient, _stock, Today);
        InvoiceFor(patient).AddItem(new ServiceItem(medication.Title, medication.CostFor(1)));
        Done("Лекарство выдано: " + rx.Print());
    }

    private void Pay()
    {
        var patient = FindPatient();
        var invoice = InvoiceFor(patient);
        Console.WriteLine($"К оплате: {invoice.ComputeDue() / 100m} руб.");
        new Payment(invoice).Process();
        _invoices.Remove(patient.CardNumber);
        Done("Счёт оплачен");
    }
}
