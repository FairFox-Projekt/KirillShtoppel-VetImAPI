namespace VetImAPI.Dtos;

//Запрос
public record VaccineRequest(
    string Name,
    string Disease,
    List<string> TargetSpecies,
    int ValidityDays);

//Ответ
public record VaccineResponse(
    int Id,
    string Name,
    string Disease,
    List<string> TargetSpecies,
    int ValidityDays);
