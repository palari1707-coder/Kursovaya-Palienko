# ConcertHallApp (WinForms + MySQL Workbench)

## Что внутри
- WinForms приложение (C#) с ролями: manager / client
- Функции:
  1) Авторизация и регистрация
  2) ЛК менеджера: CRUD бронирований + подтверждение/отклонение
  3) ЛК клиента: просмотр своих заявок, создание бронирования, фильтрация, сортировка, поиск
- MySQL в Docker (инициализация схемы + тестовые данные)
- start.bat: поднимает БД и запускает приложение

## Как запустить (Windows)
1. Установите Docker Desktop (и включите WSL2 backend).
2. Установите .NET SDK 8 (или новее).
3. Запустите `start.bat` из корня проекта.

## Данные для входа (из seed)
- manager1 / Manager123
- manager2 / Manager123
- client1  / Client123
- client2  / Client123
- client3  / Client123

## Подключение к БД
- host: localhost
- port: 3306
- database: concert_hall_db
- user: appuser
- password: apppass
- charset: utf8mb4

> Примечание: WinForms GUI обычно запускают на хосте Windows, а БД — в контейнере (так и сделано).
> Полная контейнеризация WinForms (с GUI) возможна только через Windows containers и специфичные настройки.
