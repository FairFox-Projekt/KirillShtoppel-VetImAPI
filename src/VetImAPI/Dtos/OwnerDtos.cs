namespace VetImAPI.Dtos;

//Запрос
public record OwnerRequest(string FullName, string Phone, string Address);

//Ответ
public record OwnerResponse(int Id, string FullName, string Phone, string Address);
