# DeliveryRental API

Este projeto implementa um sistema de gerenciamento de motos, entregadores e contratos de aluguel, com regras de negócio específicas e integração com RabbitMQ.

🔧 Requisitos

- .NET 8 SDK
- Docker
- Docker Compose
- RabbitMQ (via Docker)
- PostgreSQL (via Docker)

▶️ Como Executar
1. Clone o repositório
```bash
git clone https://github.com/Jailson083/delivery-management.git
cd delivery-management
Suba os serviços com Docker

bash
Copy
Edit
docker-compose up -d
Isso irá subir:

PostgreSQL (porta 5432)

RabbitMQ (portas 5672 e 15672)

Admin RabbitMQ: http://localhost:15672
Login: guest | Senha: guest

Configure a conexão com o banco

No arquivo appsettings.json ou via variáveis de ambiente:

json
Copy
Edit
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=deliveryrental_db;Username=admin;Password=admin123"
}
Rode as migrations

bash
Copy
Edit
dotnet ef database update --project DeliveryRental.Infrastructure --startup-project DeliveryRental.API
Execute a aplicação

bash
Copy
Edit
dotnet run --project DeliveryRental.API
Rodar testes

bash
Copy
Edit
dotnet test DeliveryRental.Tests
✅ Funcionalidades

Cadastro de motos com validação de placa única

Consulta de motos (com filtro por placa)

Atualização de placa

Exclusão de moto (somente se não houver contrato ativo)

Cadastro de entregadores

Upload e validação da CNH (PNG/BMP, unicidade, tipo válido)

Criação de contratos de aluguel (com planos e regras de multa)

Devolução de moto com cálculo automático do valor total

Publicação de evento motorcycle.created no RabbitMQ

Consumer armazena MotorcycleNotification para motos do ano 2024

🗂 Estrutura do Projeto

css
Copy
Edit
DeliveryRental.API/            → API REST
DeliveryRental.Application/    → Casos de uso, serviços e DTOs
DeliveryRental.Domain/         → Entidades e interfaces
DeliveryRental.Infrastructure/ → Repositórios, DbContext, migrações
DeliveryRental.Tests/          → Testes unitários e integrados
docker-compose.yml             → Infraestrutura Docker
🔗 Endpoints

Base URL (dev): http://localhost:5000
Headers: Content-Type: application/json

🚚 Delivery Driver — /api/DeliveryDriver

Criar entregador

h
Copy
Edit
POST /api/DeliveryDriver
{
  "name": "João Silva",
  "cnpj": "12345678900001",
  "birthDate": "1990-01-01T00:00:00Z",
  "cnhNumber": "12345678901",
  "cnhType": "A",
  "cnhImageBase64": "data:image/png;base64,iVBORw0KGgoAAA..."
}
Listar todos

http
Copy
Edit
GET /api/DeliveryDriver
Buscar por ID

http
Copy
Edit
GET /api/DeliveryDriver/{id}
🏍️ Motorcycle — /api/Motorcycle

Criar moto

http
Copy
Edit
POST /api/Motorcycle
{
  "identifier": "MOTO-0001",
  "year": 2024,
  "model": "Honda CG 160",
  "plate": "ABC1D23"
}
Listar (com filtro opcional)

http
Copy
Edit
GET /api/Motorcycle
GET /api/Motorcycle?plate=ABC1D23
Buscar por ID

http
Copy
Edit
GET /api/Motorcycle/{id}
Buscar por placa

http
Copy
Edit
GET /api/Motorcycle/plate/{plate}
Atualizar placa

h
Copy
Edit
PUT /api/Motorcycle/{id}/plate
{
  "newPlate": "XYZ9Z99"
}
Deletar

http
Copy
Edit
DELETE /api/Motorcycle/{id}
📑 Rental Contract — /api/RentalContract

Criar contrato

h
Copy
Edit
POST /api/RentalContract
{
  "deliveryDriverId": "GUID-ENTREGADOR",
  "motorcycleId": "GUID-MOTO",
  "startDate": "2025-08-18T00:00:00Z",
  "plan": "SevenDays"
}
Finalizar contrato

http
Copy
Edit
POST /api/RentalContract/{id}/finalize
{
  "returnDate": "2025-08-25T00:00:00Z"
}
⚠️ Importante: returnDate deve ser >= startDate para evitar erro de validação.

Buscar contrato por ID

http
Copy
Edit
GET /api/RentalContract/{id}
📜 Regras de Negócio

Planos disponíveis

7 dias → R$30/dia

15 dias → R$28/dia

30 dias → R$22/dia

45 dias → R$20/dia

50 dias → R$18/dia

Multas e Atrasos

Devolução antecipada:

7 dias → multa 20% sobre diárias não usadas

15 dias → multa 40% sobre diárias não usadas

Atraso: R$50 por diária adicional

CNH e Habilitação

Apenas motoristas com CNH A ou A+B podem alugar motos

Imagens devem ser PNG ou BMP

Não são salvas no banco, mas em storage (ex.: disco local)

📖 Swagger

A API está documentada via Swagger UI:
http://localhost:5000/swagger

Segue o Swagger de referência usado no desafio:
👉 SwaggerHub - Desafio Backend

👨‍💻 Autor
Jailson Evangelista Teixeira
Desenvolvedor .NET | Desafio Backend

yaml
Copy
Edit
