namespace Hospital;

public class ServiceItem
{
    private readonly string _label;
    private readonly long _cost;
    public ServiceItem(string label, long cost)
    {
        if (cost < 0) throw new InvalidDataException("отрицательная цена");
        (_label, _cost) = (label, cost);
    }
    public long Cost => _cost;
    public string ToLine() => $"{_label}: {_cost}";
    public long ApplyDiscount(int percent) => _cost * (100 - Math.Clamp(percent, 0, 100)) / 100;
}

public class Invoice(Patient patient)
{
    private readonly Patient _patient = patient;
    private readonly List<ServiceItem> _items = new();
    private long _covered;
    private bool _paid;
    public Patient Patient => _patient;
    public void AddItem(ServiceItem item)
    {
        if (_paid) throw new InvalidStateException("счёт оплачен");
        _items.Add(item);
    }
    public long ComputeTotal() => _items.Sum(i => i.Cost);
    public void ApplyInsurance(int today)
    {
        var policy = _patient.Insurance ?? throw new InsuranceExpiredException("полиса нет");
        if (_covered == 0) _covered = policy.CoverAmount(ComputeTotal(), today);
    }
    public long ComputeDue() => _paid ? 0 : ComputeTotal() - _covered;
    public void MarkPaid() => _paid = true;
}

public class Payment(Invoice invoice)
{
    private readonly Invoice _invoice = invoice;
    private long _amount;
    private bool _refunded;
    public long Amount => _refunded ? 0 : _amount;
    public void Process()
    {
        long due = _invoice.ComputeDue();
        if (due == 0) throw new InvalidStateException("нечего оплачивать");
        _invoice.Patient.Withdraw(due);
        _amount = due;
        _invoice.MarkPaid();
    }
    public void Refund()
    {
        if (_refunded || _amount == 0) throw new InvalidStateException("возврат невозможен");
        _invoice.Patient.Deposit(_amount);
        _refunded = true;
    }
}

public class CashRegister
{
    private long _cash;
    private int _receipts;
    public void Accept(Payment p) { _cash += p.Amount; _receipts++; }
    public long CloseShift()
    {
        long total = _cash;
        (_cash, _receipts) = (0, 0);
        return total;
    }
    public long AverageReceipt() => _receipts > 0 ? _cash / _receipts : 0;
}

public class Budget(long funds)
{
    private long _funds = funds;
    private long _spent;
    public void Allocate(long amount)
    {
        if (amount < 0 || amount > _funds) throw new InsufficientFundsException("бюджет");
        _funds -= amount;
        _spent += amount;
    }
    public void Replenish(long income) => _funds += income;
    public bool IsRunningLow() => _funds < _spent / 10;
    public void PayPurchase(PurchaseOrder order) => Allocate(order.EstimateCost());
}

public class Payroll
{
    private readonly List<Employee> _staff = new();
    private int _month = 1;
    public void Enroll(Employee e) => _staff.Add(e);
    public long ComputeFund() => _staff.Sum(e => e.CalculateMonthlyPay());
    public void PayOut(Budget budget)
    {
        budget.Allocate(ComputeFund());
        _month = _month % 12 + 1;
    }
}

public class Feedback
{
    private readonly int _rating;
    private readonly string _comment;
    private readonly Doctor _doctor;
    public Feedback(int rating, string comment, Doctor doctor)
    {
        if (rating is < 1 or > 5) throw new InvalidDataException("оценка 1..5");
        (_rating, _comment, _doctor) = (rating, comment, doctor);
    }
    public int Rating => _rating;
    public bool IsComplaint() => _rating <= 2;
    public string Forward() => $"{_doctor.Name}: {_comment}";
}

public class QualityMonitor
{
    private readonly List<Feedback> _feedback = new();
    private int _complaints;
    public void Collect(Feedback f)
    {
        _feedback.Add(f);
        if (f.IsComplaint()) _complaints++;
    }
    public double AverageRating() => _feedback.Count == 0 ? 0 : _feedback.Average(f => f.Rating);
    public bool RequiresInspection() => _complaints >= 3;
}

public class AuditLog
{
    private readonly List<string> _entries = new();
    private readonly int _capacity = 100;
    public void Write(string entry)
    {
        if (_entries.Count == _capacity) _entries.RemoveAt(0);
        _entries.Add(entry);
    }
    public int CountMentions(string word) => _entries.Count(e => e.Contains(word));
}

public class Administrator(int id, Person person, long salary, int accessLevel) : Employee(id, person, salary)
{
    private readonly int _accessLevel = accessLevel;
    private int _unlocked;
    public void RestoreAccess(UserAccount account, AuditLog log)
    {
        if (_accessLevel < 2) throw new AccessDeniedException(Name);
        account.Unlock();
        _unlocked++;
        log.Write("разблокировка: " + Name);
    }
    public void ApproveRaise(Employee e, int percent)
    {
        if (_accessLevel < 3) throw new AccessDeniedException(Name);
        e.RaiseSalary(percent);
    }
}
