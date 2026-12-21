namespace VetImAPI.Dtos;

//Запрос (NextVaccinationDate необязательна)
public record VaccinationRequest(
    int AnimalId,
    int VaccineId,
    DateOnly VaccinationDate,
    DateOnly? NextVaccinationDate,
    string? Note);

//Ответ
public record VaccinationResponse(
    int Id,
    int AnimalId,
    string AnimalName,
    int VaccineId,
    string VaccineName,
    DateOnly VaccinationDate,
    DateOnly NextVaccinationDate,
    string? Note);
