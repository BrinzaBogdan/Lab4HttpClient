# Lab4HttpClient
# Lab4HttpClient

## Laborator #4 - Aplicație de tip client HTTP

## Descriere
Aplicație de consolă scrisă în C# care comunică prin HTTP cu un Web API pentru gestionarea unui magazin online.

Clientul folosește:
- HttpClient
- JSON Serialization / Deserialization
- HTTP Methods: GET, POST, PUT, DELETE

---

## Funcționalități implementate

1. Lista tuturor categoriilor  
2. Detalii categorie după ID  
3. Creare categorie nouă  
4. Ștergere categorie  
5. Modificare titlu categorie  
6. Creare produs într-o categorie  
7. Lista produselor dintr-o categorie  

---

## Tehnologii folosite

- C#
- .NET
- Console App
- ASP.NET Core Web API
- Swagger
- JSON

---

## Cum se rulează proiectul

## 1. Pornește API-ul (serverul)

Deschide proiectul Web API și rulează:

Swagger se deschide în browser la:

https://localhost:5001/swagger

---

## 2. Pornește clientul

Deschide proiectul:

Lab4HttpClient

Rulează aplicația din Visual Studio.

---

## Meniu aplicație

1 - Lista categorii  
2 - Detalii categorie  
3 - Creează categorie  
4 - Șterge categorie  
5 - Modifică categorie  
6 - Creează produs  
7 - Produse categorie  
0 - Exit

---

## Exemple utilizare

### Creare categorie
Alege: 3

### Modificare categorie
Alege: 5

### Creare produs
Alege: 6

### Lista produse categorie
Alege: 7

---

## Structura proiectului

- Models/CategoryDto.cs
- Models/ProductDto.cs
- Services/ShopApiService.cs
- Program.cs

---

## Autor

Bogdan Brinza
