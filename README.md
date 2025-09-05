Contact Manager Application is a simple CSV helper. This project is a C# .NET ASP MVC Web-Application which can:

1) Read CSV file
2) Write data in SQL database from CSV file
3) Has simple implementation of cell editing.

In this project I used Entity Framework migration to automatically generate necessary DB on local machine. You just have to change DB connection string in appsetting.json file on line 3 to your own localhost. 

There is a line you need to modifie: 
"DefaultConnection": "Server=XxXxX\\SQLEXPRESS;Database=FileUploads;Trusted_Connection=True;MultipleActiveResultSets=true; TrustServerCertificate=True" 

Pay attention on strict CSV table construction, there is example from CSV file (Test1) which I add to this repository:

<img width="820" height="191" alt="image" src="https://github.com/user-attachments/assets/37893159-5171-42d4-9d12-6eccc8fbc97d" />
 
There is a fields data types of CSV file:

public int Id { get; set; }

public string Name { get; set; }

public DateTime DateOfBirth { get; set; }

public bool IsMarried { get; set; }

public string Phone { get; set; }

public decimal Salary { get; set; }

