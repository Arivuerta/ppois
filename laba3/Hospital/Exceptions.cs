namespace Hospital;

// Базовое исключение: один catch ловит любую ошибку больницы
public class HospitalException : Exception { public HospitalException(string m) : base(m) { } }
public class InvalidDataException(string m) : HospitalException("Некорректные данные: " + m);
public class AuthenticationException(string m) : HospitalException("Ошибка входа: " + m);
public class AccessDeniedException(string m) : HospitalException("Доступ запрещён: " + m);
public class PatientNotFoundException(string m) : HospitalException("Пациент не найден: " + m);
public class DoctorUnavailableException(string m) : HospitalException("Врач недоступен: " + m);
public class AppointmentConflictException(string m) : HospitalException("Конфликт записи: " + m);
public class NoFreeBedException(string m) : HospitalException("Нет свободных мест: " + m);
public class OutOfStockException(string m) : HospitalException("Нет на складе: " + m);
public class ExpiredMedicationException(string m) : HospitalException("Просрочено: " + m);
public class AllergyConflictException(string m) : HospitalException("Аллергия: " + m);
public class InsufficientFundsException(string m) : HospitalException("Недостаточно средств: " + m);
public class InsuranceExpiredException(string m) : HospitalException("Страховка недействительна: " + m);
public class EquipmentUnavailableException(string m) : HospitalException("Оборудование недоступно: " + m);
public class BloodIncompatibleException(string m) : HospitalException("Несовместимость крови: " + m);
public class InvalidStateException(string m) : HospitalException("Недопустимая операция: " + m);
