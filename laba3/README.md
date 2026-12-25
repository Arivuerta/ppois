# Система управления больницей (C#, .NET 8)

## Сборка и запуск
```bash
dotnet run
```
Программа открывает консольное меню (`Menu.cs`); пункт 11 запускает демонстрацию (`Demo.cs`). Классы `Menu` и `Demo` относятся к интерфейсу и в статистику не входят.

## Статистика
| Показатель | Значение | Требование |
|---|---|---|
| Классы (без исключений) | 57 | ≥ 50 |
| Поля | 162 | ≥ 150 |
| Поведения (без конструкторов и свойств) | 177 | ≥ 100 |
| Из них с уникальными именами | 174 | ≥ 100 |
| Ассоциации | 90 | ≥ 30 |
| Классы исключений | 16 | ≥ 12 |

## Сводная таблица
| Класс | Поля | Методы | Ассоциации |
|---|---|---|---|
| Address | 3 | 2 | — |
| ContactInfo | 2 | 3 | — |
| Person | 4 | 2 | Address, ContactInfo |
| UserAccount | 5 | 5 | — |
| Employee | 4 | 5 | Person, UserAccount |
| Specialization | 2 | 2 | — |
| Doctor | 3 | 4 | Person, Specialization |
| Surgeon | 2 | 3 | Person, Specialization |
| Nurse | 2 | 3 | Person |
| Allergy | 2 | 2 | — |
| BloodType | 2 | 2 | — |
| VitalSigns | 3 | 3 | — |
| Diagnosis | 3 | 3 | — |
| MedicalRecord | 4 | 7 | Allergy, VitalSigns, Diagnosis |
| EmergencyContact | 3 | 2 | ContactInfo |
| InsurancePolicy | 4 | 3 | — |
| Patient | 5 | 3 | Person, BloodType, MedicalRecord, InsurancePolicy |
| Medication | 4 | 3 | — |
| MedicationBatch | 3 | 4 | Medication |
| PharmacyStock | 2 | 5 | Medication, MedicationBatch |
| Dosage | 3 | 2 | — |
| Prescription | 4 | 4 | Doctor, Patient, Medication, Dosage |
| Pharmacist | 2 | 3 | Person, Patient, PharmacyStock, Prescription |
| Supplier | 2 | 3 | Medication, MedicationBatch, PharmacyStock |
| PurchaseOrder | 4 | 2 | Medication, PharmacyStock, Supplier |
| Bed | 3 | 5 | Patient |
| Ward | 3 | 5 | Patient, Bed |
| Department | 4 | 6 | Doctor, Patient, Ward |
| Equipment | 3 | 4 | — |
| MriScanner | 1 | 1 | — |
| Ventilator | 1 | 1 | — |
| OperatingRoom | 3 | 4 | Equipment |
| Ambulance | 3 | 3 | Address |
| Paramedic | 2 | 2 | Address, Person, Ambulance |
| TriageQueue | 2 | 3 | VitalSigns, Patient |
| Cleaner | 1 | 2 | Person, Ward, OperatingRoom |
| Appointment | 5 | 5 | Doctor, Diagnosis, Patient |
| Schedule | 2 | 3 | Doctor, Patient, Appointment |
| Receptionist | 2 | 3 | Person, Doctor, Patient, Schedule |
| LabSample | 3 | 3 | Patient |
| LabTest | 4 | 2 | — |
| LabResult | 3 | 2 | Doctor, LabTest |
| LabTechnician | 2 | 3 | Person, LabSample, LabTest, LabResult |
| Surgery | 6 | 3 | Surgeon, Diagnosis, Patient, OperatingRoom |
| BloodUnit | 3 | 3 | BloodType, Patient |
| BloodBank | 2 | 3 | Patient, BloodUnit |
| TreatmentPlan | 3 | 3 | Patient, Prescription |
| ServiceItem | 2 | 2 | — |
| Invoice | 4 | 5 | Patient, ServiceItem |
| Payment | 3 | 2 | Invoice |
| CashRegister | 2 | 3 | Payment |
| Budget | 2 | 4 | PurchaseOrder |
| Payroll | 2 | 3 | Employee, Budget |
| Feedback | 3 | 2 | Doctor |
| QualityMonitor | 2 | 3 | Feedback |
| AuditLog | 2 | 2 | — |
| Administrator | 2 | 2 | Person, UserAccount, Employee, AuditLog |

## Описание классов

### Address
Файл: `People.cs`.

- Поля: `_city`, `_street`, `_postalCode`
- Методы: `Format`, `IsSameCity`
- Ассоциации: —

### ContactInfo
Файл: `People.cs`.

- Поля: `_phone`, `_email`
- Методы: `IsValidEmail`, `ChangePhone`, `MaskPhone`
- Ассоциации: —

### Person
Файл: `People.cs`.

- Поля: `_name`, `_birthYear`, `_address`, `_contact`
- Методы: `CalculateAge`, `Relocate`
- Ассоциации: Address, ContactInfo

### UserAccount
Файл: `People.cs`.

- Поля: `_login`, `_salt`, `_passwordHash`, `_failedAttempts`, `_locked`
- Методы: `Hash`, `IsStrongPassword`, `Authenticate`, `ChangePassword`, `Unlock`
- Ассоциации: —

### Employee
Файл: `People.cs`. Наследует: Person.

- Поля: `_id`, `_salary`, `_account`, `_vacationDays`
- Методы: `AssignAccount`, `SignIn`, `RaiseSalary`, `TakeVacation`, `CalculateMonthlyPay`
- Ассоциации: Person, UserAccount

### Specialization
Файл: `People.cs`.

- Поля: `_title`, `_consultationFee`
- Методы: `PriceForVisit`, `Matches`
- Ассоциации: —

### Doctor
Файл: `People.cs`. Наследует: Employee.

- Поля: `_specialization`, `_busySlots`, `_maxDailyPatients`
- Методы: `IsAvailable`, `ReserveSlot`, `ReleaseSlot`, `QuoteVisit`
- Ассоциации: Person, Specialization

### Surgeon
Файл: `People.cs`. Наследует: Doctor.

- Поля: `_operationsDone`, `_category`
- Методы: `CanOperate`, `RecordOperation`, `CalculateMonthlyPay`
- Ассоциации: Person, Specialization

### Nurse
Файл: `People.cs`. Наследует: Employee.

- Поля: `_patientsUnderCare`, `_nightShift`
- Методы: `TakeCareOf`, `SwitchShift`, `CalculateMonthlyPay`
- Ассоциации: Person

### Allergy
Файл: `Medical.cs`.

- Поля: `_substance`, `_severity`
- Методы: `ConflictsWith`, `IsLifeThreatening`
- Ассоциации: —

### BloodType
Файл: `Medical.cs`.

- Поля: `_group`, `_rhPositive`
- Методы: `CanReceiveFrom`, `Describe`
- Ассоциации: —

### VitalSigns
Файл: `Medical.cs`.

- Поля: `_temperature`, `_pulse`, `_systolic`
- Методы: `HasFever`, `IsCritical`, `TriageScore`
- Ассоциации: —

### Diagnosis
Файл: `Medical.cs`.

- Поля: `_code`, `_description`, `_chronic`
- Методы: `Summarize`, `RequiresFollowUp`, `BelongsToGroup`
- Ассоциации: —

### MedicalRecord
Файл: `Medical.cs`.

- Поля: `_diagnoses`, `_vitals`, `_allergies`, `_closed`
- Методы: `EnsureOpen`, `AddDiagnosis`, `AddVitals`, `RegisterAllergy`, `CheckAllergy`, `NeedsMonitoring`, `Archive`
- Ассоциации: Allergy, VitalSigns, Diagnosis

### EmergencyContact
Файл: `Medical.cs`.

- Поля: `_relation`, `_personName`, `_phone`
- Методы: `BuildAlert`, `IsCloseRelative`
- Ассоциации: ContactInfo

### InsurancePolicy
Файл: `Medical.cs`.

- Поля: `_number`, `_expiryDay`, `_coveragePercent`, `_remainingLimit`
- Методы: `Validate`, `CoverAmount`, `Renew`
- Ассоциации: —

### Patient
Файл: `Medical.cs`. Наследует: Person.

- Поля: `_cardNumber`, `_blood`, `_record`, `_insurance`, `_balance`
- Методы: `AttachInsurance`, `Deposit`, `Withdraw`
- Ассоциации: Person, BloodType, MedicalRecord, InsurancePolicy

### Medication
Файл: `Pharmacy.cs`.

- Поля: `_title`, `_activeSubstance`, `_price`, `_prescriptionOnly`
- Методы: `CostFor`, `IsAnalogOf`, `EnsureDispensable`
- Ассоциации: —

### MedicationBatch
Файл: `Pharmacy.cs`.

- Поля: `_medication`, `_quantity`, `_expiryDay`
- Методы: `IsExpired`, `Holds`, `Consume`, `WriteOffExpired`
- Ассоциации: Medication

### PharmacyStock
Файл: `Pharmacy.cs`.

- Поля: `_batches`, `_minimumLevel`
- Методы: `ReceiveBatch`, `CountAvailable`, `Issue`, `NeedsReorder`, `PurgeExpired`
- Ассоциации: Medication, MedicationBatch

### Dosage
Файл: `Pharmacy.cs`.

- Поля: `_milligrams`, `_timesPerDay`, `_days`
- Методы: `TotalMilligrams`, `PacksNeeded`
- Ассоциации: —

### Prescription
Файл: `Pharmacy.cs`.

- Поля: `_author`, `_medication`, `_dosage`, `_used`
- Методы: `VerifyFor`, `CountPacks`, `MarkUsed`, `Print`
- Ассоциации: Doctor, Patient, Medication, Dosage

### Pharmacist
Файл: `Pharmacy.cs`. Наследует: Employee.

- Поля: `_dispensedCount`, `_narcoticsPermit`
- Методы: `Dispense`, `GrantPermit`, `EnsureCanIssueControlled`
- Ассоциации: Person, Patient, PharmacyStock, Prescription

### Supplier
Файл: `Pharmacy.cs`.

- Поля: `_company`, `_rating`
- Методы: `Deliver`, `Penalize`, `IsReliable`
- Ассоциации: Medication, MedicationBatch, PharmacyStock

### PurchaseOrder
Файл: `Pharmacy.cs`.

- Поля: `_supplier`, `_medication`, `_amount`, `_delivered`
- Методы: `EstimateCost`, `Fulfill`
- Ассоциации: Medication, PharmacyStock, Supplier

### Bed
Файл: `Facilities.cs`.

- Поля: `_number`, `_occupant`, `_clean`
- Методы: `IsFree`, `Hosts`, `Occupy`, `Vacate`, `Sanitize`
- Ассоциации: Patient

### Ward
Файл: `Facilities.cs`.

- Поля: `_number`, `_beds`, `_quarantine`
- Методы: `CountFreeBeds`, `Admit`, `Discharge`, `StartQuarantine`, `CleanAll`
- Ассоциации: Patient, Bed

### Department
Файл: `Facilities.cs`.

- Поля: `_title`, `_wards`, `_doctors`, `_head`
- Методы: `AddWard`, `Hire`, `AppointHead`, `FindFreeDoctor`, `Hospitalize`, `AnnounceHead`
- Ассоциации: Doctor, Patient, Ward

### Equipment
Файл: `Facilities.cs`.

- Поля: `_serial`, `_usageHours`, `_inUse`
- Методы: `Reserve`, `Release`, `NeedsService`, `Service`
- Ассоциации: —

### MriScanner
Файл: `Facilities.cs`. Наследует: Equipment.

- Поля: `_tesla`
- Методы: `ScanMinutes`
- Ассоциации: —

### Ventilator
Файл: `Facilities.cs`. Наследует: Equipment.

- Поля: `_oxygenPercent`
- Методы: `AdjustOxygen`
- Ассоциации: —

### OperatingRoom
Файл: `Facilities.cs`.

- Поля: `_number`, `_sterile`, `_equipment`
- Методы: `Install`, `Prepare`, `Finish`, `Sterilize`
- Ассоциации: Equipment

### Ambulance
Файл: `Facilities.cs`.

- Поля: `_plate`, `_fuel`, `_onCall`
- Методы: `Dispatch`, `ReturnToBase`, `Refuel`
- Ассоциации: Address

### Paramedic
Файл: `Facilities.cs`. Наследует: Employee.

- Поля: `_vehicle`, `_callsHandled`
- Методы: `BoardAmbulance`, `Respond`
- Ассоциации: Address, Person, Ambulance

### TriageQueue
Файл: `Facilities.cs`.

- Поля: `_queue`, `_served`
- Методы: `Enqueue`, `CallNext`, `IsOverloaded`
- Ассоциации: VitalSigns, Patient

### Cleaner
Файл: `Facilities.cs`. Наследует: Employee.

- Поля: `_wardsCleaned`
- Методы: `CleanWard`, `Disinfect`
- Ассоциации: Person, Ward, OperatingRoom

### Appointment
Файл: `Services.cs`.

- Поля: `_patient`, `_doctor`, `_slot`, `_cancelled`, `_completed`
- Методы: `EnsureActive`, `Cancel`, `Reschedule`, `Complete`, `Overlaps`
- Ассоциации: Doctor, Diagnosis, Patient

### Schedule
Файл: `Services.cs`.

- Поля: `_appointments`, `_day`
- Методы: `Book`, `CountBooked`, `IsExpired`
- Ассоциации: Doctor, Patient, Appointment

### Receptionist
Файл: `Services.cs`. Наследует: Employee.

- Поля: `_registry`, `_callsAnswered`
- Методы: `RegisterPatient`, `FindPatient`, `BookVisit`
- Ассоциации: Person, Doctor, Patient, Schedule

### LabSample
Файл: `Services.cs`.

- Поля: `_patient`, `_material`, `_spoiled`
- Методы: `MarkSpoiled`, `EnsureUsable`, `BelongsTo`
- Ассоциации: Patient

### LabTest
Файл: `Services.cs`.

- Поля: `_title`, `_minNormal`, `_maxNormal`, `_price`
- Методы: `IsWithinNorm`, `PriceWithUrgency`
- Ассоциации: —

### LabResult
Файл: `Services.cs`.

- Поля: `_test`, `_value`, `_signedBy`
- Методы: `Sign`, `Interpret`
- Ассоциации: Doctor, LabTest

### LabTechnician
Файл: `Services.cs`. Наследует: Employee.

- Поля: `_analysesDone`, `_certification`
- Методы: `Analyze`, `Certify`, `IsExperienced`
- Ассоциации: Person, LabSample, LabTest, LabResult

### Surgery
Файл: `Services.cs`.

- Поля: `_surgeon`, `_patient`, `_room`, `_complexity`, `_started`, `_consent`
- Методы: `ObtainConsent`, `Start`, `Conclude`
- Ассоциации: Surgeon, Diagnosis, Patient, OperatingRoom

### BloodUnit
Файл: `Services.cs`.

- Поля: `_type`, `_collectedDay`, `_used`
- Методы: `IsFresh`, `Suits`, `Spend`
- Ассоциации: BloodType, Patient

### BloodBank
Файл: `Services.cs`.

- Поля: `_units`, `_transfusions`
- Методы: `Donate`, `Transfuse`, `CountFresh`
- Ассоциации: Patient, BloodUnit

### TreatmentPlan
Файл: `Services.cs`.

- Поля: `_prescriptions`, `_durationDays`, `_progress`
- Методы: `Include`, `AdvanceDay`, `PercentComplete`
- Ассоциации: Patient, Prescription

### ServiceItem
Файл: `Finance.cs`.

- Поля: `_label`, `_cost`
- Методы: `ToLine`, `ApplyDiscount`
- Ассоциации: —

### Invoice
Файл: `Finance.cs`.

- Поля: `_patient`, `_items`, `_covered`, `_paid`
- Методы: `AddItem`, `ComputeTotal`, `ApplyInsurance`, `ComputeDue`, `MarkPaid`
- Ассоциации: Patient, ServiceItem

### Payment
Файл: `Finance.cs`.

- Поля: `_invoice`, `_amount`, `_refunded`
- Методы: `Process`, `Refund`
- Ассоциации: Invoice

### CashRegister
Файл: `Finance.cs`.

- Поля: `_cash`, `_receipts`
- Методы: `Accept`, `CloseShift`, `AverageReceipt`
- Ассоциации: Payment

### Budget
Файл: `Finance.cs`.

- Поля: `_funds`, `_spent`
- Методы: `Allocate`, `Replenish`, `IsRunningLow`, `PayPurchase`
- Ассоциации: PurchaseOrder

### Payroll
Файл: `Finance.cs`.

- Поля: `_staff`, `_month`
- Методы: `Enroll`, `ComputeFund`, `PayOut`
- Ассоциации: Employee, Budget

### Feedback
Файл: `Finance.cs`.

- Поля: `_rating`, `_comment`, `_doctor`
- Методы: `IsComplaint`, `Forward`
- Ассоциации: Doctor

### QualityMonitor
Файл: `Finance.cs`.

- Поля: `_feedback`, `_complaints`
- Методы: `Collect`, `AverageRating`, `RequiresInspection`
- Ассоциации: Feedback

### AuditLog
Файл: `Finance.cs`.

- Поля: `_entries`, `_capacity`
- Методы: `Write`, `CountMentions`
- Ассоциации: —

### Administrator
Файл: `Finance.cs`. Наследует: Employee.

- Поля: `_accessLevel`, `_unlocked`
- Методы: `RestoreAccess`, `ApproveRaise`
- Ассоциации: Person, UserAccount, Employee, AuditLog

## Исключения
Все наследуются от `HospitalException` (потомок `Exception`).

| Класс | Когда возникает |
|---|---|
| HospitalException | базовый класс |
| InvalidDataException | Некорректные данные |
| AuthenticationException | Ошибка входа |
| AccessDeniedException | Доступ запрещён |
| PatientNotFoundException | Пациент не найден |
| DoctorUnavailableException | Врач недоступен |
| AppointmentConflictException | Конфликт записи |
| NoFreeBedException | Нет свободных мест |
| OutOfStockException | Нет на складе |
| ExpiredMedicationException | Просрочено |
| AllergyConflictException | Аллергия |
| InsufficientFundsException | Недостаточно средств |
| InsuranceExpiredException | Страховка недействительна |
| EquipmentUnavailableException | Оборудование недоступно |
| BloodIncompatibleException | Несовместимость крови |
| InvalidStateException | Недопустимая операция |
