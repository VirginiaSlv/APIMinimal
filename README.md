# APIMinimal

# 📘 Projeto API Minimal C# - Sistema de Monitoria

Este projeto é uma API construída com .NET 8 usando o padrão **Minimal API**, com persistência de dados via **Entity Framework Core** e banco de dados **SQL Server**.

---

## 🧱 Tecnologias Utilizadas

- .NET 8 (Minimal API)
- Entity Framework Core
- SQL Server (Regulus)
- Migrations
---

## 🧩 Modelos

### 🎓 Monitor

| Campo      | Tipo     | Descrição               |
|------------|----------|-------------------------|
| idMonitor  | int (PK) | Identificador do monitor|
| RA         | string   | Registro Acadêmico      |
| nome       | string   | Nome completo           |
| apelido    | string   | Nome informal           |

---

### ⏰ Horário

| Campo      | Tipo     | Descrição                            |
|------------|----------|----------------------------------------|
| idHorario  | int (PK) | Identificador do horário              |
| diaSemana  | int      | Dia da semana (0 = Domingo, 6 = Sábado)|
| horario    | string   | Faixa de horário (ex: "14:00 - 16:00")|
| idMonitor  | int (FK) | Chave estrangeira para o Monitor      |


