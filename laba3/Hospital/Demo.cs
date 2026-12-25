namespace Hospital;

public static class Demo
{
    public static void Run()
    {
        const int today = 100;
        var home = new Address("Москва", "Лесная 1", "101000");
        var phone = new ContactInfo("+79990001122", "user@mail.ru");

        var patient = new Patient(1, new Person("Иван Петров", 1990, home, phone), new BloodType('A', true));
        var surgeon = new Surgeon(10, new Person("Анна Смирнова", 1980, home, phone), 20_000_000, new Specialization("хирург", 300_000), 3);
        var reception = new Receptionist(11, new Person("Ольга", 1995, home, phone), 6_000_000);
        var pharmacist = new Pharmacist(12, new Person("Пётр", 1988, home, phone), 8_000_000);

        var schedule = new Schedule(today);
        reception.RegisterPatient(patient);
        Attempt("запись к врачу", () => reception.BookVisit(schedule, 1, surgeon, 9));
        Attempt("повторная запись на то же время", () => reception.BookVisit(schedule, 1, surgeon, 9));

        var surgery = new Department("Хирургия");
        surgery.AddWard(new Ward(5, 2));
        surgery.Hire(surgeon);
        surgery.AppointHead(surgeon);
        Attempt("госпитализация", () => surgery.Hospitalize(patient));

        patient.Record.RegisterAllergy(new Allergy("пенициллин", 5));
        var amoxicillin = new Medication("Амоксициллин", "пенициллин", 40_000, true);
        var paracetamol = new Medication("Парацетамол", "парацетамол", 15_000, false);
        var stock = new PharmacyStock();
        new Supplier("ФармСнаб").Deliver(stock, paracetamol, 50, today + 365);
        var bad = new Prescription(surgeon, amoxicillin, new Dosage(500, 3, 7));
        Attempt("выдача при аллергии", () => pharmacist.Dispense(bad, patient, stock, today));
        var good = new Prescription(surgeon, paracetamol, new Dosage(500, 2, 5));
        Attempt("выдача по рецепту", () => pharmacist.Dispense(good, patient, stock, today));

        var room = new OperatingRoom(1);
        room.Install(new MriScanner("MRI-01", 3));
        var operation = new Surgery(surgeon, patient, room, 2);
        Attempt("операция без согласия", operation.Start);
        operation.ObtainConsent();
        Attempt("операция", () => { operation.Start(); operation.Conclude(3); });

        var bank = new BloodBank();
        bank.Donate(new BloodUnit(new BloodType('B', true), today));
        Attempt("переливание несовместимой крови", () => bank.Transfuse(patient, today));

        patient.AttachInsurance(new InsurancePolicy("P-77", today + 30, 80, 10_000_000));
        var invoice = new Invoice(patient);
        invoice.AddItem(new ServiceItem("Приём", surgeon.QuoteVisit(false)));
        invoice.AddItem(new ServiceItem("Операция", 5_000_000));
        invoice.ApplyInsurance(today);
        var payment = new Payment(invoice);
        Attempt("оплата без денег", payment.Process);
        patient.Deposit(2_000_000);
        Attempt("оплата", payment.Process);

        var account = new UserAccount("anna", "Secret123");
        surgeon.AssignAccount(account);
        for (int i = 0; i < 4; i++) Attempt("вход с неверным паролем", () => surgeon.SignIn("wrong"));

        var payroll = new Payroll();
        payroll.Enroll(surgeon);
        payroll.Enroll(reception);
        Attempt("зарплата", () => payroll.PayOut(new Budget(100_000_000)));
    }

    // Выполняет действие и печатает перехваченную ошибку
    private static void Attempt(string what, Action action)
    {
        try { action(); Console.WriteLine($"[OK] {what}"); }
        catch (HospitalException e) { Console.WriteLine($"[ОШИБКА] {what} -> {e.Message}"); }
    }
}
