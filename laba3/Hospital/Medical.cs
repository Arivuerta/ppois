namespace Hospital;

public class Allergy(string substance, int severity)
{
    private readonly string _substance = substance;
    private readonly int _severity = severity;
    public bool ConflictsWith(string substance) => _substance == substance;
    public bool IsLifeThreatening() => _severity >= 4;
}

// Группа: 'O', 'A', 'B', 'X' (X = AB)
public class BloodType(char group, bool rhPositive)
{
    private readonly char _group = group;
    private readonly bool _rhPositive = rhPositive;
    public bool CanReceiveFrom(BloodType donor) =>
        (donor._group == 'O' || donor._group == _group || _group == 'X') && (_rhPositive || !donor._rhPositive);
    public string Describe() => (_group == 'X' ? "AB" : _group.ToString()) + (_rhPositive ? "+" : "-");
}

public class VitalSigns(double temperature, int pulse, int systolic)
{
    private readonly double _temperature = temperature;
    private readonly int _pulse = pulse;
    private readonly int _systolic = systolic;
    public bool HasFever() => _temperature >= 37.5;
    public bool IsCritical() => _temperature >= 40 || _pulse is > 140 or < 40 || _systolic < 80;
    public int TriageScore() => (HasFever() ? 1 : 0) + (_pulse > 100 ? 2 : 0) + (_systolic < 90 ? 3 : 0);
}

public class Diagnosis(string code, string description, bool chronic)
{
    private readonly string _code = code;
    private readonly string _description = description;
    private readonly bool _chronic = chronic;
    public string Summarize() => $"{_code} {_description}" + (_chronic ? " (хронич.)" : "");
    public bool RequiresFollowUp() => _chronic;
    public bool BelongsToGroup(char letter) => _code.StartsWith(letter);
}

public class MedicalRecord
{
    private readonly List<Diagnosis> _diagnoses = new();
    private readonly List<VitalSigns> _vitals = new();
    private readonly List<Allergy> _allergies = new();
    private bool _closed;
    private void EnsureOpen() { if (_closed) throw new InvalidStateException("карта закрыта"); }
    public void AddDiagnosis(Diagnosis d) { EnsureOpen(); _diagnoses.Add(d); }
    public void AddVitals(VitalSigns v) { EnsureOpen(); _vitals.Add(v); }
    public void RegisterAllergy(Allergy a) { EnsureOpen(); _allergies.Add(a); }
    public void CheckAllergy(string substance)
    {
        if (_allergies.Any(a => a.ConflictsWith(substance))) throw new AllergyConflictException(substance);
    }
    public bool NeedsMonitoring() => _diagnoses.Any(d => d.RequiresFollowUp()) || (_vitals.Count > 0 && _vitals[^1].IsCritical());
    public void Archive() { EnsureOpen(); _closed = true; }
}

public class EmergencyContact(string relation, string personName, ContactInfo phone)
{
    private readonly string _relation = relation;
    private readonly string _personName = personName;
    private readonly ContactInfo _phone = phone;
    public string BuildAlert(string patient) => $"{_personName} ({_relation}, {_phone.MaskPhone()}): поступил {patient}";
    public bool IsCloseRelative() => _relation is "мать" or "отец" or "супруг";
}

public class InsurancePolicy
{
    private readonly string _number;
    private int _expiryDay;
    private readonly int _coveragePercent;
    private long _remainingLimit;
    public InsurancePolicy(string number, int expiryDay, int coveragePercent, long limit)
    {
        if (coveragePercent is < 0 or > 100) throw new InvalidDataException("процент покрытия");
        (_number, _expiryDay, _coveragePercent, _remainingLimit) = (number, expiryDay, coveragePercent, limit);
    }
    public void Validate(int today) { if (today > _expiryDay) throw new InsuranceExpiredException(_number); }
    public long CoverAmount(long total, int today)
    {
        Validate(today);
        long covered = Math.Min(total * _coveragePercent / 100, _remainingLimit);
        _remainingLimit -= covered;
        return covered;
    }
    public void Renew(int days) => _expiryDay += days;
}

public class Patient(int cardNumber, Person person, BloodType blood) : Person(person)
{
    private readonly int _cardNumber = cardNumber;
    private readonly BloodType _blood = blood;
    private readonly MedicalRecord _record = new();
    private InsurancePolicy? _insurance;
    private long _balance;
    public int CardNumber => _cardNumber;
    public BloodType Blood => _blood;
    public MedicalRecord Record => _record;
    public InsurancePolicy? Insurance => _insurance;
    public void AttachInsurance(InsurancePolicy policy) => _insurance = policy;
    public void Deposit(long amount)
    {
        if (amount <= 0) throw new InvalidDataException("сумма пополнения");
        _balance += amount;
    }
    public void Withdraw(long amount)
    {
        if (amount < 0 || amount > _balance) throw new InsufficientFundsException(Name);
        _balance -= amount;
    }
}
