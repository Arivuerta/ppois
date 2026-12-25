namespace Hospital;

public class Appointment
{
    private readonly Patient _patient;
    private readonly Doctor _doctor;
    private int _slot;
    private bool _cancelled;
    private bool _completed;
    public Appointment(Patient patient, Doctor doctor, int slot)
    {
        doctor.ReserveSlot(slot);
        (_patient, _doctor, _slot) = (patient, doctor, slot);
    }
    private void EnsureActive() { if (_cancelled || _completed) throw new InvalidStateException("запись неактивна"); }
    public void Cancel() { EnsureActive(); _doctor.ReleaseSlot(_slot); _cancelled = true; }
    public void Reschedule(int newSlot)
    {
        EnsureActive();
        _doctor.ReserveSlot(newSlot);
        _doctor.ReleaseSlot(_slot);
        _slot = newSlot;
    }
    public void Complete(Diagnosis d) { EnsureActive(); _patient.Record.AddDiagnosis(d); _completed = true; }
    public bool Overlaps(Patient p, int slot) => !_cancelled && _patient == p && _slot == slot;
}

public class Schedule(int day)
{
    private readonly List<Appointment> _appointments = new();
    private readonly int _day = day;
    public Appointment Book(Patient p, Doctor d, int slot)
    {
        if (_appointments.Any(a => a.Overlaps(p, slot))) throw new AppointmentConflictException(p.Name);
        var appointment = new Appointment(p, d, slot);
        _appointments.Add(appointment);
        return appointment;
    }
    public int CountBooked() => _appointments.Count;
    public bool IsExpired(int today) => today > _day;
}

public class Receptionist(int id, Person person, long salary) : Employee(id, person, salary)
{
    private readonly Dictionary<int, Patient> _registry = new();
    private int _callsAnswered;
    public void RegisterPatient(Patient p)
    {
        if (!_registry.TryAdd(p.CardNumber, p)) throw new InvalidDataException("карта уже заведена");
    }
    public Patient FindPatient(int card) =>
        _registry.TryGetValue(card, out var p) ? p : throw new PatientNotFoundException(card.ToString());
    public void BookVisit(Schedule schedule, int card, Doctor doctor, int slot)
    {
        schedule.Book(FindPatient(card), doctor, slot);
        _callsAnswered++;
    }
}

public class LabSample(Patient patient, string material)
{
    private readonly Patient _patient = patient;
    private readonly string _material = material;
    private bool _spoiled;
    public void MarkSpoiled() => _spoiled = true;
    public void EnsureUsable() { if (_spoiled) throw new InvalidStateException("образец испорчен: " + _material); }
    public bool BelongsTo(Patient p) => _patient == p;
}

public class LabTest(string title, double minNormal, double maxNormal, long price)
{
    private readonly string _title = title;
    private readonly double _minNormal = minNormal;
    private readonly double _maxNormal = maxNormal;
    private readonly long _price = price;
    public string Title => _title;
    public bool IsWithinNorm(double value) => value >= _minNormal && value <= _maxNormal;
    public long PriceWithUrgency(bool urgent) => urgent ? _price * 3 / 2 : _price;
}

public class LabResult(LabTest test, double value)
{
    private readonly LabTest _test = test;
    private readonly double _value = value;
    private Doctor? _signedBy;
    public void Sign(Doctor doctor)
    {
        if (_signedBy is not null) throw new InvalidStateException("уже подписано: " + _signedBy.Name);
        _signedBy = doctor;
    }
    public string Interpret()
    {
        if (_signedBy is null) throw new AccessDeniedException("результат не подписан");
        return _test.Title + (_test.IsWithinNorm(_value) ? ": норма" : ": отклонение");
    }
}

public class LabTechnician(int id, Person person, long salary) : Employee(id, person, salary)
{
    private int _analysesDone;
    private string _certification = "общая";
    public LabResult Analyze(LabSample sample, LabTest test, double measured)
    {
        sample.EnsureUsable();
        _analysesDone++;
        return new LabResult(test, measured);
    }
    public void Certify(string field) => _certification = field;
    public bool IsExperienced() => _analysesDone >= 100;
}

public class Surgery(Surgeon surgeon, Patient patient, OperatingRoom room, int complexity)
{
    private readonly Surgeon _surgeon = surgeon;
    private readonly Patient _patient = patient;
    private readonly OperatingRoom _room = room;
    private readonly int _complexity = complexity;
    private bool _started;
    private bool _consent;
    public void ObtainConsent() => _consent = true;
    public void Start()
    {
        if (_started || !_consent) throw new InvalidStateException("нет согласия или операция уже идёт");
        if (!_surgeon.CanOperate(_complexity)) throw new DoctorUnavailableException("низкая категория");
        _room.Prepare();
        _started = true;
    }
    public void Conclude(int hours)
    {
        if (!_started) throw new InvalidStateException("операция не начата");
        _room.Finish(hours);
        _surgeon.RecordOperation();
        _patient.Record.AddDiagnosis(new Diagnosis("Z98", "после операции", false));
        _started = false;
    }
}

public class BloodUnit(BloodType type, int collectedDay)
{
    private readonly BloodType _type = type;
    private readonly int _collectedDay = collectedDay;
    private bool _used;
    public bool IsFresh(int today) => !_used && today - _collectedDay <= 42;
    public bool Suits(Patient p) => p.Blood.CanReceiveFrom(_type);
    public void Spend() => _used = true;
}

public class BloodBank
{
    private readonly List<BloodUnit> _units = new();
    private int _transfusions;
    public void Donate(BloodUnit unit) => _units.Add(unit);
    public void Transfuse(Patient p, int today)
    {
        var unit = _units.FirstOrDefault(u => u.IsFresh(today) && u.Suits(p))
            ?? throw new BloodIncompatibleException($"{p.Name} {p.Blood.Describe()}");
        unit.Spend();
        _transfusions++;
    }
    public int CountFresh(int today) => _units.Count(u => u.IsFresh(today));
}

public class TreatmentPlan(int durationDays)
{
    private readonly List<Prescription> _prescriptions = new();
    private readonly int _durationDays = durationDays;
    private int _progress;
    public void Include(Prescription rx, Patient p) { rx.VerifyFor(p); _prescriptions.Add(rx); }
    public void AdvanceDay() => _progress = Math.Min(_progress + 1, _durationDays);
    public int PercentComplete() => _durationDays > 0 ? _progress * 100 / _durationDays : 100;
}
