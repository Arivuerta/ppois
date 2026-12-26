using Hospital;
using NUnit.Framework;

namespace Hospital.Tests;

[TestFixture]
public class HospitalTests
{
    private static Address Addr() => new("Москва", "Лесная 1", "101000");
    private static ContactInfo Phone() => new("+79990001122", "user@mail.ru");
    private static Person MakePerson(string name = "Иван Иванов", int year = 1990) => new(name, year, Addr(), Phone());
    private static Patient MakePatient(int card = 1, char blood = 'A', bool rh = true) =>
        new(card, MakePerson($"Пациент {card}"), new BloodType(blood, rh));
    private static Doctor MakeDoctor(int id = 10) =>
        new(id, MakePerson("Доктор Смирнов", 1980), 100_000, new Specialization("терапевт", 5_000));
    private static Surgeon MakeSurgeon(int id = 20, int cat = 3) =>
        new(id, MakePerson("Хирург Петрова", 1978), 200_000, new Specialization("хирург", 10_000), cat);

    [Test]
    public void AddressAndContactInfo_BehaveCorrectly()
    {
        var a1 = new Address("Москва", "Тверская 1", "125009");
        var a2 = new Address("Москва", "Арбат 5", "119002");
        var a3 = new Address("Минск", "Независимости 1", "220000");

        Assert.That(a1.Format(), Is.EqualTo("Тверская 1, 125009 Москва"));
        Assert.That(a1.IsSameCity(a2), Is.True);
        Assert.That(a1.IsSameCity(a3), Is.False);

        var c = new ContactInfo("+79991234567", "test@domain.com");
        Assert.That(c.IsValidEmail(), Is.True);
        Assert.That(c.MaskPhone(), Is.EqualTo("********4567"));

        c.ChangePhone("1234567");
        Assert.That(c.MaskPhone(), Is.EqualTo("***4567"));
        Assert.Throws<Hospital.InvalidDataException>(() => c.ChangePhone("123"));

        var shortPhone = new ContactInfo("12", "bad-email");
        Assert.That(shortPhone.IsValidEmail(), Is.False);
        Assert.That(shortPhone.MaskPhone(), Is.EqualTo("****"));
    }

    [Test]
    public void Person_ValidationAgeAndRelocation()
    {
        Assert.Throws<Hospital.InvalidDataException>(() => new Person("   ", 1990, Addr(), Phone()));

        var p = MakePerson("Анна", 2000);
        Assert.That(p.Name, Is.EqualTo("Анна"));
        Assert.That(p.CalculateAge(2026), Is.EqualTo(26));
        p.Relocate(new Address("Казань", "Баумана 1", "420000"));
    }

    [Test]
    public void UserAccount_AuthLockAndPasswordChange()
    {
        Assert.That(UserAccount.IsStrongPassword("weak"), Is.False);
        Assert.That(UserAccount.IsStrongPassword("Strong123"), Is.True);
        Assert.Throws<Hospital.InvalidDataException>(() => new UserAccount("user", "123"));

        var acc = new UserAccount("doc", "Pass1234");
        Assert.Throws<AuthenticationException>(() => acc.Authenticate("wrong1"));
        Assert.Throws<AuthenticationException>(() => acc.Authenticate("wrong2"));
        Assert.Throws<AuthenticationException>(() => acc.Authenticate("wrong3"));
        Assert.Throws<AuthenticationException>(() => acc.Authenticate("Pass1234"));

        acc.Unlock();
        acc.Authenticate("Pass1234");

        Assert.Throws<Hospital.InvalidDataException>(() => acc.ChangePassword("Pass1234", "weak"));
        acc.ChangePassword("Pass1234", "NewPass99");
        acc.Authenticate("NewPass99");
    }

    [Test]
    public void Employees_PayVacationRaiseAndRoles()
    {
        var doc = MakeDoctor(5);
        Assert.That(doc.Id, Is.EqualTo(5));
        Assert.Throws<AuthenticationException>(() => doc.SignIn("Pass1234"));
        doc.AssignAccount(new UserAccount("doc5", "Pass1234"));
        doc.SignIn("Pass1234");

        doc.RaiseSalary(10);
        Assert.That(doc.CalculateMonthlyPay(), Is.EqualTo(110_000));
        Assert.Throws<Hospital.InvalidDataException>(() => doc.RaiseSalary(0));
        Assert.Throws<Hospital.InvalidDataException>(() => doc.RaiseSalary(60));

        doc.TakeVacation(14);
        Assert.Throws<Hospital.InvalidDataException>(() => doc.TakeVacation(20));
        Assert.Throws<Hospital.InvalidDataException>(() => doc.TakeVacation(0));

        var spec = new Specialization("Кардиолог", 8_000);
        Assert.That(spec.Matches("кардиолог"), Is.True);
        Assert.That(spec.PriceForVisit(false), Is.EqualTo(8_000));
        Assert.That(spec.PriceForVisit(true), Is.EqualTo(4_000));

        var surgeon = MakeSurgeon(6, 2);
        Assert.That(surgeon.CanOperate(2), Is.True);
        Assert.That(surgeon.CanOperate(3), Is.False);
        surgeon.RecordOperation();
        Assert.That(surgeon.CalculateMonthlyPay(), Is.EqualTo(210_000));

        var nurse = new Nurse(7, MakePerson("Медсестра"), 50_000);
        Assert.That(nurse.CalculateMonthlyPay(), Is.EqualTo(50_000));
        nurse.SwitchShift();
        Assert.That(nurse.CalculateMonthlyPay(), Is.EqualTo(60_000));

        for (int i = 0; i < 6; i++) nurse.TakeCareOf(MakePatient(i + 1));
        Assert.Throws<InvalidStateException>(() => nurse.TakeCareOf(MakePatient(99)));
    }

    [Test]
    public void MedicalEntities_VitalsAllergyDiagnosisAndRecord()
    {
        var vitalsNormal = new VitalSigns(36.6, 75, 120);
        Assert.That(vitalsNormal.HasFever(), Is.False);
        Assert.That(vitalsNormal.IsCritical(), Is.False);
        Assert.That(vitalsNormal.TriageScore(), Is.EqualTo(0));

        var vitalsCrit = new VitalSigns(40.2, 150, 70);
        Assert.That(vitalsCrit.HasFever(), Is.True);
        Assert.That(vitalsCrit.IsCritical(), Is.True);
        Assert.That(vitalsCrit.TriageScore(), Is.EqualTo(6));

        var diag = new Diagnosis("J06", "ОРВИ", false);
        var chronic = new Diagnosis("I10", "Гипертония", true);
        Assert.That(diag.Summarize(), Is.EqualTo("J06 ОРВИ"));
        Assert.That(chronic.Summarize(), Is.EqualTo("I10 Гипертония (хронич.)"));
        Assert.That(chronic.RequiresFollowUp(), Is.True);
        Assert.That(chronic.BelongsToGroup('I'), Is.True);

        var allergy = new Allergy("пенициллин", 5);
        Assert.That(allergy.IsLifeThreatening(), Is.True);

        var rec = new MedicalRecord();
        rec.AddDiagnosis(diag);
        rec.AddVitals(vitalsNormal);
        Assert.That(rec.NeedsMonitoring(), Is.False);
        rec.AddVitals(vitalsCrit);
        Assert.That(rec.NeedsMonitoring(), Is.True);

        rec.RegisterAllergy(allergy);
        Assert.Throws<AllergyConflictException>(() => rec.CheckAllergy("пенициллин"));

        rec.Archive();
        Assert.Throws<InvalidStateException>(() => rec.AddDiagnosis(diag));
    }

    [Test]
    public void EmergencyContactBloodTypeAndInsurance()
    {
        var ec1 = new EmergencyContact("мать", "Мария", Phone());
        var ec2 = new EmergencyContact("друг", "Олег", Phone());
        Assert.That(ec1.IsCloseRelative(), Is.True);
        Assert.That(ec2.IsCloseRelative(), Is.False);
        Assert.That(ec1.BuildAlert("Иван"), Does.Contain("поступил Иван"));

        var oNeg = new BloodType('O', false);
        var abPos = new BloodType('X', true);
        Assert.That(abPos.Describe(), Is.EqualTo("AB+"));
        Assert.That(oNeg.Describe(), Is.EqualTo("O-"));
        Assert.That(abPos.CanReceiveFrom(oNeg), Is.True);
        Assert.That(oNeg.CanReceiveFrom(abPos), Is.False);

        Assert.Throws<Hospital.InvalidDataException>(() => new InsurancePolicy("P1", 100, 150, 1000));
        var pol = new InsurancePolicy("P1", 100, 50, 1_000);
        Assert.That(pol.CoverAmount(1_000, 90), Is.EqualTo(500));
        Assert.That(pol.CoverAmount(2_000, 90), Is.EqualTo(500));
        Assert.Throws<InsuranceExpiredException>(() => pol.Validate(101));
        pol.Renew(50);
        pol.Validate(120);
    }

    [Test]
    public void AppointmentsScheduleAndReceptionist()
    {
        var rec = new Receptionist(1, MakePerson("Ольга"), 50_000);
        var p = MakePatient(101);
        var doc = MakeDoctor();
        var sched = new Schedule(10);

        Assert.That(sched.IsExpired(11), Is.True);
        Assert.That(sched.IsExpired(10), Is.False);

        rec.RegisterPatient(p);
        Assert.Throws<Hospital.InvalidDataException>(() => rec.RegisterPatient(p));
        Assert.Throws<PatientNotFoundException>(() => rec.FindPatient(999));

        rec.BookVisit(sched, 101, doc, 9);
        Assert.That(sched.CountBooked(), Is.EqualTo(1));
        Assert.Throws<AppointmentConflictException>(() => sched.Book(p, doc, 9));

        var p2 = MakePatient(102);
        var app2 = sched.Book(p2, doc, 10);
        app2.Reschedule(11);
        app2.Complete(new Diagnosis("Z00", "Осмотр", false));
        Assert.Throws<InvalidStateException>(() => app2.Cancel());

        var app3 = sched.Book(p2, doc, 12);
        app3.Cancel();
        Assert.Throws<InvalidStateException>(() => app3.Reschedule(13));

        for (int s = 1; s <= 6; s++) doc.ReserveSlot(s);
        Assert.Throws<DoctorUnavailableException>(() => doc.ReserveSlot(20));
    }

    [Test]
    public void LabWorkflow_TestsSamplesResultsAndTechnician()
    {
        var p = MakePatient();
        var doc = MakeDoctor();
        var tech = new LabTechnician(3, MakePerson("Лаборант"), 60_000);
        tech.Certify("биохимия");

        var sample = new LabSample(p, "кровь");
        Assert.That(sample.BelongsTo(p), Is.True);

        var test = new LabTest("Гемоглобин", 120, 160, 1_000);
        Assert.That(test.PriceWithUrgency(false), Is.EqualTo(1_000));
        Assert.That(test.PriceWithUrgency(true), Is.EqualTo(1_500));

        var resOk = tech.Analyze(sample, test, 140);
        Assert.Throws<AccessDeniedException>(() => resOk.Interpret());
        resOk.Sign(doc);
        Assert.That(resOk.Interpret(), Is.EqualTo("Гемоглобин: норма"));
        Assert.Throws<InvalidStateException>(() => resOk.Sign(doc));

        var resBad = tech.Analyze(sample, test, 90);
        resBad.Sign(doc);
        Assert.That(resBad.Interpret(), Is.EqualTo("Гемоглобин: отклонение"));

        sample.MarkSpoiled();
        Assert.Throws<InvalidStateException>(() => tech.Analyze(sample, test, 130));
        Assert.That(tech.IsExperienced(), Is.False);
    }
    [Test]
    public void SurgeryBloodBankAndTreatmentPlan()
    {
        var p = MakePatient(1, 'A', true);
        var juniorSurgeon = MakeSurgeon(1, 1);
        var seniorSurgeon = MakeSurgeon(2, 3);
        var room = new OperatingRoom(1);
        var mri = new MriScanner("M1", 3);
        Assert.That(mri.ScanMinutes(2), Is.EqualTo(30));
        room.Install(mri);

        var sLow = new Surgery(juniorSurgeon, p, room, 3);
        sLow.ObtainConsent();
        Assert.Throws<DoctorUnavailableException>(() => sLow.Start());

        var surg = new Surgery(seniorSurgeon, p, room, 2);
        Assert.Throws<InvalidStateException>(() => surg.Start());
        Assert.Throws<InvalidStateException>(() => surg.Conclude(2));
        surg.ObtainConsent();
        surg.Start();
        surg.Conclude(3);
        Assert.Throws<InvalidStateException>(() => surg.Start());

        var bank = new BloodBank();
        bank.Donate(new BloodUnit(new BloodType('B', true), 10));
        Assert.That(bank.CountFresh(15), Is.EqualTo(1));
        Assert.Throws<BloodIncompatibleException>(() => bank.Transfuse(p, 15));

        bank.Donate(new BloodUnit(new BloodType('O', false), 10));
        bank.Transfuse(p, 20);
        Assert.That(bank.CountFresh(60), Is.EqualTo(0));

        var plan = new TreatmentPlan(4);
        var rx = new Prescription(seniorSurgeon, new Medication("Ибупрофен", "ибупрофен", 100, false), new Dosage(200, 2, 4));
        plan.Include(rx, p);
        plan.AdvanceDay();
        plan.AdvanceDay();
        Assert.That(plan.PercentComplete(), Is.EqualTo(50));
    }

    [Test]
    public void WardsDepartmentsEquipmentAndEmergency()
    {
        var p = MakePatient();
        var doc = MakeDoctor();
        var dept = new Department("Терапия");
        Assert.That(dept.AnnounceHead(), Is.EqualTo("Терапия: нет заведующего"));
        Assert.Throws<Hospital.InvalidDataException>(() => dept.AppointHead(doc));

        dept.Hire(doc);
        dept.AppointHead(doc);
        Assert.That(dept.AnnounceHead(), Does.Contain(doc.Name));
        Assert.That(dept.FindFreeDoctor(9), Is.EqualTo(doc));

        var ward = new Ward(1, 1);
        dept.AddWard(ward);
        dept.Hospitalize(p);
        Assert.Throws<NoFreeBedException>(() => dept.Hospitalize(MakePatient(2)));

        ward.Discharge(p);
        Assert.Throws<PatientNotFoundException>(() => ward.Discharge(p));
        Assert.That(ward.CountFreeBeds(), Is.EqualTo(0));

        var cleaner = new Cleaner(9, MakePerson("Уборщик"), 40_000);
        cleaner.CleanWard(ward);
        Assert.That(ward.CountFreeBeds(), Is.EqualTo(1));

        ward.StartQuarantine();
        Assert.Throws<InvalidStateException>(() => ward.Admit(p));

        var vent = new Ventilator("V1");
        vent.AdjustOxygen(50);
        Assert.Throws<Hospital.InvalidDataException>(() => vent.AdjustOxygen(10));
        vent.Reserve();
        Assert.Throws<EquipmentUnavailableException>(() => vent.Reserve());
        vent.Release(500);
        Assert.That(vent.NeedsService(), Is.True);
        vent.Service();
        Assert.That(vent.NeedsService(), Is.False);

        var room = new OperatingRoom(2);
        room.Finish(1);
        cleaner.Disinfect(room);
        room.Prepare();

        var amb = new Ambulance("A001AA");
        var para = new Paramedic(8, MakePerson("Фельдшер"), 70_000);
        Assert.Throws<InvalidStateException>(() => para.Respond(Addr(), 10));
        para.BoardAmbulance(amb);
        para.Respond(Addr(), 10);
        Assert.Throws<EquipmentUnavailableException>(() => amb.Dispatch(Addr(), 10));
        amb.ReturnToBase();
        amb.Refuel(20);

        var triage = new TriageQueue();
        Assert.Throws<InvalidStateException>(() => triage.CallNext());
        var pMild = MakePatient(1);
        var pUrgent = MakePatient(2);
        triage.Enqueue(pMild, new VitalSigns(37.0, 80, 120));
        triage.Enqueue(pUrgent, new VitalSigns(40.0, 130, 80));
        Assert.That(triage.IsOverloaded(), Is.False);
        Assert.That(triage.CallNext(), Is.EqualTo(pUrgent));
    }

    [Test]
    public void FinanceQualityAndAdmin()
    {
        Assert.Throws<Hospital.InvalidDataException>(() => new ServiceItem("Bad", -10));
        var item = new ServiceItem("УЗИ", 1_000);
        Assert.That(item.ToLine(), Is.EqualTo("УЗИ: 1000"));
        Assert.That(item.ApplyDiscount(20), Is.EqualTo(800));

        var p = MakePatient();
        var inv = new Invoice(p);
        inv.AddItem(item);
        Assert.Throws<InsuranceExpiredException>(() => inv.ApplyInsurance(10));

        p.AttachInsurance(new InsurancePolicy("INS", 100, 50, 5_000));
        inv.ApplyInsurance(10);
        Assert.That(inv.ComputeDue(), Is.EqualTo(500));

        var pay = new Payment(inv);
        Assert.Throws<InsufficientFundsException>(() => pay.Process());
        Assert.Throws<Hospital.InvalidDataException>(() => p.Deposit(0));
        p.Deposit(1_000);
        pay.Process();
        Assert.That(pay.Amount, Is.EqualTo(500));
        Assert.Throws<InvalidStateException>(() => inv.AddItem(item));
        Assert.Throws<InvalidStateException>(() => pay.Process());

        var reg = new CashRegister();
        reg.Accept(pay);
        Assert.That(reg.AverageReceipt(), Is.EqualTo(500));
        Assert.That(reg.CloseShift(), Is.EqualTo(500));
        Assert.That(reg.AverageReceipt(), Is.EqualTo(0));

        pay.Refund();
        Assert.That(pay.Amount, Is.EqualTo(0));
        Assert.Throws<InvalidStateException>(() => pay.Refund());

        var budget = new Budget(100_000);
        budget.Replenish(50_000);
        var payroll = new Payroll();
        payroll.Enroll(MakeDoctor());
        payroll.PayOut(budget);
        Assert.That(budget.IsRunningLow(), Is.False);

        var doc = MakeDoctor();
        Assert.Throws<Hospital.InvalidDataException>(() => new Feedback(6, "bad", doc));
        var qm = new QualityMonitor();
        Assert.That(qm.AverageRating(), Is.EqualTo(0));
        for (int i = 0; i < 3; i++) qm.Collect(new Feedback(1, "плохо", doc));
        Assert.That(qm.RequiresInspection(), Is.True);
        Assert.That(new Feedback(2, "тест", doc).Forward(), Does.Contain(doc.Name));

        var log = new AuditLog();
        for (int i = 0; i < 105; i++) log.Write("event " + i);
        Assert.That(log.CountMentions("event"), Is.EqualTo(100));

        var lowAdmin = new Administrator(1, MakePerson("Админ1"), 50_000, 1);
        var topAdmin = new Administrator(2, MakePerson("Админ2"), 90_000, 3);
        var acc = new UserAccount("u", "Pass1234");
        Assert.Throws<AccessDeniedException>(() => lowAdmin.RestoreAccess(acc, log));
        Assert.Throws<AccessDeniedException>(() => lowAdmin.ApproveRaise(doc, 10));

        topAdmin.RestoreAccess(acc, log);
        topAdmin.ApproveRaise(doc, 10);
    }

    [Test]
    public void PharmacyAndFullDemoExecution()
    {
        var med1 = new Medication("Аспирин", "ацетилсалициловая", 200, true);
        var med2 = new Medication("ТромбоАСС", "ацетилсалициловая", 300, false);
        Assert.That(med1.IsAnalogOf(med2), Is.True);
        Assert.Throws<AccessDeniedException>(() => med1.EnsureDispensable(false));
        med1.EnsureDispensable(true);

        Assert.Throws<Hospital.InvalidDataException>(() => new Dosage(0, 1, 1));
        var dose = new Dosage(500, 2, 10);
        Assert.Throws<Hospital.InvalidDataException>(() => dose.PacksNeeded(0));
        Assert.That(dose.PacksNeeded(5000), Is.EqualTo(2));

        var stock = new PharmacyStock();
        var sup = new Supplier("Поставщик");
        var order = new PurchaseOrder(sup, med2, 5);
        new Budget(10_000).PayPurchase(order);
        order.Fulfill(stock, 50);
        Assert.Throws<InvalidStateException>(() => order.Fulfill(stock, 50));
        Assert.That(stock.NeedsReorder(med2, 10), Is.True);

        Assert.Throws<OutOfStockException>(() => stock.Issue(med2, 10, 10));
        Assert.That(stock.PurgeExpired(60), Is.EqualTo(5));

        sup.Penalize();
        sup.Penalize();
        sup.Penalize();
        Assert.Throws<InvalidStateException>(() => sup.Deliver(stock, med2, 5, 100));

        var pharm = new Pharmacist(4, MakePerson("Фармацевт"), 60_000);
        Assert.Throws<AccessDeniedException>(() => pharm.EnsureCanIssueControlled());
        pharm.GrantPermit();
        pharm.EnsureCanIssueControlled();

        Assert.DoesNotThrow(() => Demo.Run());
    }
}