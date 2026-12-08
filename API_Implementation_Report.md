# Отчет о реализации архитектуры DTO и RESTful Web API для всех моделей

## 1. Описание выполненных шагов

В рамках практической работы проект ASP.NET Core 8.0 был полностью переведён на архитектуру **DTO (Data Transfer Object)** для всех доменных моделей:
- **Изоляция Entity-слоя**: Доменные сущности Entity Framework Core (`Product`, `Category`, `Role`, `User`, `Cart`, `CartItem`, `Order`, `OrderItem`) полностью скрыты от внешнего API. Любое взаимодействие с клиентом происходит исключительно через строго типизированные DTO.
- **Поддержка стандартных HTTP-кодов REST**:
  - `200 OK` — успешное получение списка или единичной записи;
  - `201 Created` — успешное создание ресурса с заголовком `Location`;
  - `204 NoContent` — успешное полное/частичное обновление (`PUT`, `PATCH`) и удаление (`DELETE`);
  - `400 BadRequest` — непройденная валидация модели (`ModelState.IsValid`), нарушение ограничений или некорректный статус;
  - `404 NotFound` — запрашиваемый ресурс с указанным идентификатором не найден.
- **Статические мапперы**: Реализованы классы-мапперы со строгими методами преобразования: `ToDto`, `ToEntity`, `ApplyUpdate`, `ApplyPatch`.
- **Безопасность учетных записей**: В `UserDTO` поле хэша пароля исключено из публичного контракта. При создании и обновлении пользователя открытый пароль безопасно хэшируется через библиотеку BCrypt.
- **Пагинация и производительность**: Все методы `GetAll` поддерживают пагинацию (`page`, `pageSize`), ограничение максимального размера страницы (`pageSize <= 100`) и выполняются в режиме `AsNoTracking()` для оптимизации работы с памятью.
- **Интерактивная документация Swagger UI**: Все 8 контроллеров и связанные DTO автоматически регистрируются в OpenAPI спецификации.

---

## 2. Список реализованных DTO, Мапперов и Контроллеров

| Сущность | Файл DTO | Файл Маппера | API Контроллер | Базовый маршрут |
| :--- | :--- | :--- | :--- | :--- |
| **Product** | [`pr3withDB/DTOs/ProductDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/ProductDTOs.cs) | [`pr3withDB/DTOs/ProductMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/ProductMapper.cs) | [`ProductsApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/ProductsApiController.cs) | `/api/products` |
| **Category** | [`pr3withDB/DTOs/CategoryDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/CategoryDTOs.cs) | [`pr3withDB/DTOs/CategoryMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/CategoryMapper.cs) | [`CategoriesApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/CategoriesApiController.cs) | `/api/categories` |
| **Role** | [`pr3withDB/DTOs/RoleDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/RoleDTOs.cs) | [`pr3withDB/DTOs/RoleMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/RoleMapper.cs) | [`RolesApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/RolesApiController.cs) | `/api/roles` |
| **User** | [`pr3withDB/DTOs/UserDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/UserDTOs.cs) | [`pr3withDB/DTOs/UserMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/UserMapper.cs) | [`UsersApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/UsersApiController.cs) | `/api/users` |
| **Cart** | [`pr3withDB/DTOs/CartDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/CartDTOs.cs) | [`pr3withDB/DTOs/CartMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/CartMapper.cs) | [`CartsApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/CartsApiController.cs) | `/api/carts` |
| **CartItem** | [`pr3withDB/DTOs/CartItemDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/CartItemDTOs.cs) | [`pr3withDB/DTOs/CartItemMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/CartItemMapper.cs) | [`CartItemsApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/CartItemsApiController.cs) | `/api/cart-items` |
| **Order** | [`pr3withDB/DTOs/OrderDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/OrderDTOs.cs) | [`pr3withDB/DTOs/OrderMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/OrderMapper.cs) | [`OrdersApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/OrdersApiController.cs) | `/api/orders` |
| **OrderItem** | [`pr3withDB/DTOs/OrderItemDTOs.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/OrderItemDTOs.cs) | [`pr3withDB/DTOs/OrderItemMapper.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/DTOs/OrderItemMapper.cs) | [`OrderItemsApiController.cs`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/Controllers/Api/OrderItemsApiController.cs) | `/api/order-items` |

---

## 3. Инструменты тестирования и валидации

1. **Файл HTTP-запросов**: [`pr3withDB/ShopApiTests.http`](file:///c:/Users/User/Desktop/pr9ASP.NET/pr3withDB/ShopApiTests.http)
   - Содержит готовые интерактивные сценарии запросов для каждого контроллера, включая проверку позитивных кейсов и валидационных ошибок.
2. **Автоматический тестовый скрипт**: [`test_api.ps1`](file:///c:/Users/User/Desktop/pr9ASP.NET/test_api.ps1)
   - Выполняет комплексное сквозное тестирование всех 8 контроллеров по всем методам REST (GET, POST, PUT, PATCH, DELETE).
   - Результат прогона:
     ```
     ====================================================
                       TEST SUMMARY                      
     Total Tests:   72
     Passed Tests:  72
     Failed Tests:  0
     ====================================================
     ALL API TESTS PASSED SUCCESSFULLY!
     ```

---

## 4. Инструкция по запуску

1. Сборка решения:
   ```powershell
   dotnet build pr9ASP.NET.sln
   ```
2. Запуск приложения:
   ```powershell
   dotnet run --project pr3withDB\pr3withDB.csproj --urls "http://localhost:5019"
   ```
3. Интерактивная документация Swagger UI:
   `http://localhost:5019/swagger`
4. Запуск автоматических тестов:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\test_api.ps1
   ```
