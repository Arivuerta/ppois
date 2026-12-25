namespace Hospital;

public class Bed(int number)
{
    private readonly int _number = number;
    private Patient? _occupant;
    private bool _clean = true;
    public bool IsFree() => _occupant is null && _clean;
    public bool Hosts(Patient p) => _occupant == p;
    public void Occupy(Patient p)
    {
        if (!IsFree()) throw new NoFreeBedException("койка " + _number);
        _occupant = p;
    }
    public void Vacate()
    {
        if (_occupant is null) throw new InvalidStateException("койка пуста");
        _occupant = null;
        _clean = false;
    }
    public void Sanitize() => _clean = true;
}

public class Ward(int number, int bedCount)
{
    private readonly int _number = number;
    private readonly List<Bed> _beds = Enumerable.Range(1, bedCount).Select(i => new Bed(i)).ToList();
    private bool _quarantine;
    public int CountFreeBeds() => _beds.Count(b => b.IsFree());
    public void Admit(Patient p)
    {
        if (_quarantine) throw new InvalidStateException("карантин в палате " + _number);
        var bed = _beds.FirstOrDefault(b => b.IsFree()) ?? throw new NoFreeBedException("палата " + _number);
        bed.Occupy(p);
    }
    public void Discharge(Patient p)
    {
        var bed = _beds.FirstOrDefault(b => b.Hosts(p)) ?? throw new PatientNotFoundException(p.Name);
        bed.Vacate();
    }
    public void StartQuarantine() => _quarantine = true;
    public void CleanAll() => _beds.ForEach(b => b.Sanitize());
}

public class Department(string title)
{
    private readonly string _title = title;
    private readonly List<Ward> _wards = new();
    private readonly List<Doctor> _doctors = new();
    private Doctor? _head;
    public void AddWard(Ward ward) => _wards.Add(ward);
    public void Hire(Doctor doctor) => _doctors.Add(doctor);
    public void AppointHead(Doctor doctor)
    {
        if (!_doctors.Contains(doctor)) throw new InvalidDataException("врач не из отделения");
        _head = doctor;
    }
    public Doctor FindFreeDoctor(int slot) =>
        _doctors.FirstOrDefault(d => d.IsAvailable(slot)) ?? throw new DoctorUnavailableException(_title);
    public void Hospitalize(Patient p)
    {
        var ward = _wards.FirstOrDefault(w => w.CountFreeBeds() > 0) ?? throw new NoFreeBedException(_title);
        ward.Admit(p);
    }
    public string AnnounceHead() => $"{_title}: {_head?.Name ?? "нет заведующего"}";
}

public class Equipment(string serial)
{
    private readonly string _serial = serial;
    private int _usageHours;
    private bool _inUse;
    public void Reserve()
    {
        if (_inUse || NeedsService()) throw new EquipmentUnavailableException(_serial);
        _inUse = true;
    }
    public void Release(int hours) { _inUse = false; _usageHours += hours; }
    public bool NeedsService() => _usageHours >= 500;
    public void Service() => _usageHours = 0;
}

public class MriScanner(string serial, int tesla) : Equipment(serial)
{
    private readonly int _tesla = tesla;
    public int ScanMinutes(int bodyParts) => bodyParts * (_tesla >= 3 ? 15 : 30);
}

public class Ventilator(string serial) : Equipment(serial)
{
    private int _oxygenPercent = 21;
    public void AdjustOxygen(int percent)
    {
        if (percent is < 21 or > 100) throw new InvalidDataException("доля кислорода");
        _oxygenPercent = percent;
    }
}

public class OperatingRoom(int number)
{
    private readonly int _number = number;
    private bool _sterile = true;
    private Equipment? _equipment;
    public void Install(Equipment equipment) => _equipment = equipment;
    public void Prepare()
    {
        if (!_sterile) throw new InvalidStateException($"операционная {_number} не стерильна");
        _equipment?.Reserve();
    }
    public void Finish(int hours) { _equipment?.Release(hours); _sterile = false; }
    public void Sterilize() => _sterile = true;
}

public class Ambulance(string plate)
{
    private readonly string _plate = plate;
    private double _fuel = 60;
    private bool _onCall;
    public void Dispatch(Address target, double km)
    {
        double need = km * 2 * 0.15;
        if (_onCall || need > _fuel) throw new EquipmentUnavailableException($"{_plate} -> {target.Format()}");
        _onCall = true;
        _fuel -= need;
    }
    public void ReturnToBase() => _onCall = false;
    public void Refuel(double litres) => _fuel = Math.Min(80, _fuel + litres);
}

public class Paramedic(int id, Person person, long salary) : Employee(id, person, salary)
{
    private Ambulance? _vehicle;
    private int _callsHandled;
    public void BoardAmbulance(Ambulance a) => _vehicle = a;
    public void Respond(Address address, double km)
    {
        if (_vehicle is null) throw new InvalidStateException("нет машины");
        _vehicle.Dispatch(address, km);
        _callsHandled++;
    }
}

public class TriageQueue
{
    private readonly PriorityQueue<Patient, int> _queue = new();
    private int _served;
    public void Enqueue(Patient p, VitalSigns v) => _queue.Enqueue(p, -v.TriageScore());
    public Patient CallNext()
    {
        if (_queue.Count == 0) throw new InvalidStateException("очередь пуста");
        _served++;
        return _queue.Dequeue();
    }
    public bool IsOverloaded() => _queue.Count > 20;
}

public class Cleaner(int id, Person person, long salary) : Employee(id, person, salary)
{
    private int _wardsCleaned;
    public void CleanWard(Ward ward) { ward.CleanAll(); _wardsCleaned++; }
    public void Disinfect(OperatingRoom room) => room.Sterilize();
}
