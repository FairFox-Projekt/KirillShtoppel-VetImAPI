using VetImAPI.Entities;

namespace VetImAPI.Dtos;

//Запрос
public record AnimalRequest(
    string Species,
    string Breed,
    string Name,
    DateOnly BirthDate,
    AnimalSex Sex,
    int OwnerId);

//Ответ
public record AnimalResponse(
    int Id,
    string Species,
    string Breed,
    string Name,
    DateOnly BirthDate,
    AnimalSex Sex,
    int OwnerId,
    string OwnerName);
