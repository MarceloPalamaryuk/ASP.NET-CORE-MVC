# ASP.NET-CORE-MVC

docker compose up -d

cd \EmployeesManagement
dotnet run
dotnet watch run

dotnet ef

dotnet tool install --global dotnet-ef

(Adicionar tabela na ApplicationDbContext)
dotnet ef migrations add CriarTabelaEmployees
dotnet ef database update

