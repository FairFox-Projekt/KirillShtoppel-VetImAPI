# Vet Immunization API

Билет №23 - Vet Immunization API - реестр вакцинации животных.
Студент - Штоппель Кирилл Александрович (без группы).

## Для кого и зачем

Предполагается, что это сервис для ветеринарных клиник и служб учёта. 
Он хранит владельцев, животных, вакцины и записи о прививках, считает дату следующей прививки и показывает просроченные прививки.
Здесь, однако, простейшие формы таблиц, какие-то важные для реальной работы подобного сервиса данные могут быть не реализованы.

## Стек, технологии

ASP.NET Core + EF Core + PostgreSQL. 
Работает на SDK 10.0.405
Используются: EF Core 10 + Npgsql, FluentValidation, Swashbuckle (Swagger UI)
Для организации тестов использовались xUnit + Moq (первое фреймворк, второе для заглушек чтобы не приходилось возиться с БД)

## Предположенные сценарии

Внести владельца и его животное (вид, порода, кличка, дата рождения, пол).
Внести вакцину: от какой болезни, для каких видов, срок действия в днях.
Записать прививку животному. Если дата следующей прививки не указана, она считается как дата прививки + срок действия вакцины.
Посмотреть прививки конкретного животного.
Получить список просроченных прививок (GET /api/vaccinations/overdue).

## Архитектура
Controllers (HTTP)>Services (бизнес-правила)>Repositories (доступ к данным)>AppDbContext (PostgreSQL)


Controllers - только приём запроса и ответ.
Services - доп правила - даты прививок, вид животного и вакцины, запрет удаления.
Repositories - слой, который работает с DbContext.
Dto - модели запросов и ответов, отдельные от сущностей БД (Entities).
Validators - проверка входных данных (через FluentValidation).
Middleware/GlobalExceptionHandler - единый формат ошибок (ProblemDetails).

## Модель данных

Owner 1 --- * Animal 1 --- * Vaccination * --- 1 Vaccine
(у одного владельца много животных, у одного животного может быть много вакцинаций, у одной вакцинации может быть учтена только одна вакцина)

| Таблица | Поля |
|---|---|
| Owner | Id, FullName (ФИО или организация), Phone, Address |
| Animal | Id, Species, Breed, Name, BirthDate, Sex, OwnerId |
| Vaccine | Id, Name, Disease, TargetSpecies, ValidityDays |
| Vaccination | Id, AnimalId, VaccineId, VaccinationDate, NextVaccinationDate, Note |

Удаление: владельца с животными и вакцину с прививками удалить нельзя (409), при удалении животного удаляются его прививки.

## Настройка БД и запуск

Пароля в репозитории (или архиве) нету, нужно самому указать User Secrets:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=vetim;Username=postgres;Password=Сюда_Пропишите_Свой_Пароль" --project src/VetImAPI
```
Вместо пользователя postgres можете подставить своего.
Вместо Сюда_Пропишите_Свой_Пароль - пропишите свой пароль (duh).
Можно оформить через переменную окружения в том числе

База и все таблицы создаются автоматически при первом запуске (миграции применяются на старте).

Далее - запуск

Для полноценного запуска:
```
dotnet run --project src/VetImAPI
```

Для тестов (xUnit + Moq):
```
dotnet test
```

- Swagger UI (документация и ввод данных): <http://localhost:5281/swagger>
- Страница просмотра данных (только чтение без реализованной админ-панели): <http://localhost:5281/> . Файлы страницы лежат в src/VetImAPI/wwwroot.

## Эндпоинты

| Метод | URL | Описание | Коды |
|---|---|---|---|
| GET | `/api/owners` | список владельцев | 200 |
| GET | `/api/owners/{id}` | владелец | 200, 404 |
| POST | `/api/owners` | создать | 201 (+Location), 400 |
| PUT | `/api/owners/{id}` | изменить | 200, 400, 404 |
| DELETE | `/api/owners/{id}` | удалить | 204, 404, 409 |
| GET | `/api/animals?ownerId=` | список животных (фильтр по владельцу) | 200 |
| GET/POST/PUT/DELETE | `/api/animals[/{id}]` | как у владельцев | 200, 201, 204, 400, 404 |
| GET/POST/PUT/DELETE | `/api/vaccines[/{id}]` | вакцины, удаление - 409, если есть прививки | 200, 201, 204, 400, 404, 409 |
| GET | `/api/vaccinations?animalId=` | список прививок (фильтр по животному) | 200 |
| GET | `/api/vaccinations/overdue` | просроченные прививки | 200 |
| GET/POST/PUT/DELETE | `/api/vaccinations[/{id}]` | прививки | 200, 201, 204, 400, 404 |

Ошибки возвращаются в формате ProblemDetails (`application/problem+json`).

## Примеры запросов

Создать владельца:
```
curl -X POST http://localhost:5281/api/owners -H "Content-Type: application/json" `
  -d '{"fullName":"Тест Тестов Тестович","phone":"+8 800 555 35 35","address":"Алматы"}'
```

Добавить вакцину
```
curl -X POST http://localhost:5281/api/vaccines -H "Content-Type: application/json" `
  -d '{"name":"Узбагоин","disease":"Бешенство","targetSpecies":["Dog","Cat"],"validityDays":365}'
```

Добавить животное
```
curl -X POST http://localhost:5281/api/animals -H "Content-Type: application/json" `
  -d '{"species":"Dog","breed":"Хаски","name":"Рекс","birthDate":"2024-03-10","sex":"Male","ownerId":1}'
```

Записать прививку (дата следующей рассчитывается внутри самостоятельно, если не вводится дополнительная дата после первой, тогда она считается датой следующей прививки):
```
curl -X POST http://localhost:5281/api/vaccinations -H "Content-Type: application/json" `
  -d '{"animalId":1,"vaccineId":1,"vaccinationDate":"2026-06-01"}'
```

Пример ошибки 400 (она же бизнес-ошибка):

```json
{
  "title": "Нарушено бизнес-правило",
  "status": 400,
  "detail": "Дата прививки не может быть в будущем.",
  "instance": "/api/vaccinations"
}
```
