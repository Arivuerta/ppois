namespace Hospital;

public class Medication(string title, string activeSubstance, long price, bool prescriptionOnly)
{
    private readonly string _title = title;
    private readonly string _activeSubstance = activeSubstance;
    private readonly long _price = price;
    private readonly bool _prescriptionOnly = prescriptionOnly;
    public string Title => _title;
    public string Substance => _activeSubstance;
    public long CostFor(int packs) => _price * packs;
    public bool IsAnalogOf(Medication o) => _activeSubstance == o._activeSubstance && _title != o._title;
    public void EnsureDispensable(bool hasPrescription)
    {
        if (_prescriptionOnly && !hasPrescription) throw new AccessDeniedException("нужен рецепт: " + _title);
    }
}

public class MedicationBatch(Medication medication, int quantity, int expiryDay)
{
    private readonly Medication _medication = medication;
    private int _quantity = quantity;
    private readonly int _expiryDay = expiryDay;
    public int Quantity => _quantity;
    public bool IsExpired(int today) => today > _expiryDay;
    public bool Holds(Medication m) => m.Title == _medication.Title;
    public void Consume(int count, int today)
    {
        if (IsExpired(today)) throw new ExpiredMedicationException(_medication.Title);
        if (count <= 0 || count > _quantity) throw new OutOfStockException(_medication.Title);
        _quantity -= count;
    }
    public int WriteOffExpired(int today)
    {
        if (!IsExpired(today)) return 0;
        int lost = _quantity;
        _quantity = 0;
        return lost;
    }
}

public class PharmacyStock
{
    private readonly List<MedicationBatch> _batches = new();
    private readonly int _minimumLevel = 10;
    public void ReceiveBatch(MedicationBatch batch) => _batches.Add(batch);
    public int CountAvailable(Medication m, int today) =>
        _batches.Where(b => b.Holds(m) && !b.IsExpired(today)).Sum(b => b.Quantity);
    public void Issue(Medication m, int count, int today)
    {
        if (CountAvailable(m, today) < count) throw new OutOfStockException(m.Title);
        foreach (var b in _batches.Where(b => b.Holds(m) && !b.IsExpired(today) && b.Quantity > 0))
        {
            if (count == 0) break;
            int part = Math.Min(count, b.Quantity);
            b.Consume(part, today);
            count -= part;
        }
    }
    public bool NeedsReorder(Medication m, int today) => CountAvailable(m, today) < _minimumLevel;
    public int PurgeExpired(int today) => _batches.Sum(b => b.WriteOffExpired(today));
}

public class Dosage
{
    private readonly int _milligrams;
    private readonly int _timesPerDay;
    private readonly int _days;
    public Dosage(int milligrams, int timesPerDay, int days)
    {
        if (milligrams <= 0 || timesPerDay <= 0 || days <= 0) throw new InvalidDataException("дозировка");
        (_milligrams, _timesPerDay, _days) = (milligrams, timesPerDay, days);
    }
    public int TotalMilligrams() => _milligrams * _timesPerDay * _days;
    public int PacksNeeded(int mgPerPack)
    {
        if (mgPerPack <= 0) throw new InvalidDataException("объём упаковки");
        return (TotalMilligrams() + mgPerPack - 1) / mgPerPack;
    }
}

public class Prescription(Doctor author, Medication medication, Dosage dosage)
{
    private readonly Doctor _author = author;
    private readonly Medication _medication = medication;
    private readonly Dosage _dosage = dosage;
    private bool _used;
    public Medication Medication => _medication;
    public void VerifyFor(Patient p) => p.Record.CheckAllergy(_medication.Substance);
    public int CountPacks(int mgPerPack)
    {
        if (_used) throw new InvalidStateException("рецепт уже использован");
        return _dosage.PacksNeeded(mgPerPack);
    }
    public void MarkUsed() => _used = true;
    public string Print() => $"{_medication.Title}, врач {_author.Name}";
}

public class Pharmacist(int id, Person person, long salary) : Employee(id, person, salary)
{
    private int _dispensedCount;
    private bool _narcoticsPermit;
    public void Dispense(Prescription rx, Patient p, PharmacyStock stock, int today)
    {
        rx.VerifyFor(p);
        stock.Issue(rx.Medication, rx.CountPacks(5000), today);
        rx.MarkUsed();
        _dispensedCount++;
    }
    public void GrantPermit() => _narcoticsPermit = true;
    public void EnsureCanIssueControlled() { if (!_narcoticsPermit) throw new AccessDeniedException(Name); }
}

public class Supplier(string company)
{
    private readonly string _company = company;
    private int _rating = 5;
    public void Deliver(PharmacyStock stock, Medication m, int quantity, int expiry)
    {
        if (!IsReliable()) throw new InvalidStateException("ненадёжный поставщик " + _company);
        stock.ReceiveBatch(new MedicationBatch(m, quantity, expiry));
    }
    public void Penalize() => _rating = Math.Max(0, _rating - 1);
    public bool IsReliable() => _rating >= 3;
}

public class PurchaseOrder(Supplier supplier, Medication medication, int amount)
{
    private readonly Supplier _supplier = supplier;
    private readonly Medication _medication = medication;
    private readonly int _amount = amount;
    private bool _delivered;
    public long EstimateCost() => _medication.CostFor(_amount);
    public void Fulfill(PharmacyStock stock, int expiry)
    {
        if (_delivered) throw new InvalidStateException("заказ уже доставлен");
        _supplier.Deliver(stock, _medication, _amount, expiry);
        _delivered = true;
    }
}
