using System.Security.Cryptography;
namespace Hospital;

public class Address(string city, string street, string postalCode)
{
    private readonly string _city = city;
    private readonly string _street = street;
    private readonly string _postalCode = postalCode;
    public string Format() => $"{_street}, {_postalCode} {_city}";
    public bool IsSameCity(Address other) => _city == other._city;
}

public class ContactInfo(string phone, string email)
{
    private string _phone = phone;
    private readonly string _email = email;
    public bool IsValidEmail()
    {
        int at = _email.IndexOf('@');
        return at > 0 && _email.IndexOf('.', at) > at;
    }
    public void ChangePhone(string phone)
    {
        if (phone.Length < 7) throw new InvalidDataException("короткий номер");
        _phone = phone;
    }
    public string MaskPhone() => _phone.Length < 4 ? "****" : new string('*', _phone.Length - 4) + _phone[^4..];
}

public class Person
{
    private readonly string _name;
    private readonly int _birthYear;
    private Address _address;
    private readonly ContactInfo _contact;
    public Person(string name, int birthYear, Address address, ContactInfo contact)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidDataException("пустое имя");
        (_name, _birthYear, _address, _contact) = (name, birthYear, address, contact);
    }
    protected Person(Person p) : this(p._name, p._birthYear, p._address, p._contact) { }
    public string Name => _name;
    public int CalculateAge(int currentYear) => currentYear - _birthYear;
    public void Relocate(Address address) => _address = address;
}

public class UserAccount
{
    private readonly string _login;
    private readonly byte[] _salt = RandomNumberGenerator.GetBytes(16);
    private byte[] _passwordHash;
    private int _failedAttempts;
    private bool _locked;
    public UserAccount(string login, string password)
    {
        if (!IsStrongPassword(password)) throw new InvalidDataException("слабый пароль");
        _login = login;
        _passwordHash = Hash(password);
    }
    private byte[] Hash(string p) => Rfc2898DeriveBytes.Pbkdf2(p, _salt, 100_000, HashAlgorithmName.SHA256, 32);
    public static bool IsStrongPassword(string p) => p.Length >= 8 && p.Any(char.IsDigit) && p.Any(char.IsUpper);
    public void Authenticate(string password)
    {
        if (_locked) throw new AuthenticationException($"{_login} заблокирован");
        if (!CryptographicOperations.FixedTimeEquals(Hash(password), _passwordHash))
        {
            if (++_failedAttempts >= 3) _locked = true;
            throw new AuthenticationException("неверный пароль");
        }
        _failedAttempts = 0;
    }
    public void ChangePassword(string oldPassword, string newPassword)
    {
        Authenticate(oldPassword);
        if (!IsStrongPassword(newPassword)) throw new InvalidDataException("слабый пароль");
        _passwordHash = Hash(newPassword);
    }
    public void Unlock() { _locked = false; _failedAttempts = 0; }
}

public class Employee(int id, Person person, long salary) : Person(person)
{
    private readonly int _id = id;
    protected long _salary = salary;
    private UserAccount? _account;
    private int _vacationDays = 28;
    public int Id => _id;
    public void AssignAccount(UserAccount account) => _account = account;
    public void SignIn(string password)
    {
        if (_account is null) throw new AuthenticationException("нет учётной записи");
        _account.Authenticate(password);
    }
    public void RaiseSalary(int percent)
    {
        if (percent is <= 0 or > 50) throw new InvalidDataException("процент повышения");
        _salary += _salary * percent / 100;
    }
    public void TakeVacation(int days)
    {
        if (days <= 0 || days > _vacationDays) throw new InvalidDataException("дни отпуска");
        _vacationDays -= days;
    }
    public virtual long CalculateMonthlyPay() => _salary;
}

public class Specialization(string title, long consultationFee)
{
    private readonly string _title = title;
    private readonly long _consultationFee = consultationFee;
    public long PriceForVisit(bool repeat) => repeat ? _consultationFee / 2 : _consultationFee;
    public bool Matches(string request) => _title.Equals(request, StringComparison.OrdinalIgnoreCase);
}

public class Doctor(int id, Person person, long salary, Specialization specialization) : Employee(id, person, salary)
{
    private readonly Specialization _specialization = specialization;
    private readonly HashSet<int> _busySlots = new();
    private readonly int _maxDailyPatients = 8;
    public bool IsAvailable(int slot) => !_busySlots.Contains(slot) && _busySlots.Count < _maxDailyPatients;
    public void ReserveSlot(int slot)
    {
        if (!IsAvailable(slot)) throw new DoctorUnavailableException(Name);
        _busySlots.Add(slot);
    }
    public void ReleaseSlot(int slot) => _busySlots.Remove(slot);
    public long QuoteVisit(bool repeat) => _specialization.PriceForVisit(repeat);
}

public class Surgeon(int id, Person person, long salary, Specialization specialization, int category)
    : Doctor(id, person, salary, specialization)
{
    private int _operationsDone;
    private readonly int _category = category;
    public bool CanOperate(int complexity) => complexity <= _category;
    public void RecordOperation() => _operationsDone++;
    public override long CalculateMonthlyPay() => _salary + _operationsDone * 10_000L;
}

public class Nurse(int id, Person person, long salary) : Employee(id, person, salary)
{
    private readonly List<Person> _patientsUnderCare = new();
    private bool _nightShift;
    public void TakeCareOf(Person patient)
    {
        if (_patientsUnderCare.Count >= 6) throw new InvalidStateException("у медсестры 6 пациентов");
        _patientsUnderCare.Add(patient);
    }
    public void SwitchShift() => _nightShift = !_nightShift;
    public override long CalculateMonthlyPay() => _nightShift ? _salary * 12 / 10 : _salary;
}
