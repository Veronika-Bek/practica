# QuestHouse

Приложение для бронирования и учёта прохождений квест-комнат.

## Автор

Бекaева Вероника, 11/2-РПО-25/1

## О проекте

Тема: квест-комнаты. «QuestHouse» — это заведение, где команды проходят сюжетные квесты разного уровня страха. Приложение нужно администратору и клиентам: через него можно выбрать квест, записать команду на сеанс и посмотреть историю прохождений. Отличие заведения в том, что у каждого квеста есть рейтинг страха и ограничение по времени, а для постоянных команд действует отметка «бывалые». База хранит квесты, команды и сеансы их прохождения.

## Схема базы

```mermaid
erDiagram
    Quests ||--o{ Sessions : "проходит в"
    Teams ||--o{ Sessions : "бронирует"

    Quests {
        int Id PK
        string Title
        int FearLevel
        int DurationMinutes
        bool IsActive
    }

    Teams {
        int Id PK
        string CaptainName
        string Phone
        int MembersCount
        bool IsVeteran
    }

    Sessions {
        int Id PK
        int QuestId FK
        int TeamId FK
        DateTime StartDate
        int TotalPrice
        bool IsCompleted
    }