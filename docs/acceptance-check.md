# Проверка критериев приёмки ЛР1

База `payment_system_ef`, mock выключен. ЛР12: id=4, number=1004, «Оплата компьютерного оборудования», 85000 руб. Повторный прогон ЛР13 проводится отдельно на новой заявке; см. [чеклист предзащиты](predefense-check.md).

| Критерий | Дано / когда | Тогда | Факт ЛР12 / доказательство |
|---|---|---|---|
| REQ-01 / ФТ-1, ФТ-2: создать | manager вошёл, заполнил форму, нажал Создать | POST 201, уникальные id и number, New | Да: [UI и 201](lab-12-screens/created.png), [Response](lab-12-screens/network.png) |
| REQ-02 / ФТ-5: назначить | head вошёл, запись New; выбрал директора 5 | assigneeUserId=5, New, PATCH 200 | UI подтверждает назначение и New: [скрин](lab-12-screens/assignee.png); отдельный Network PATCH не сохранён |
| REQ-03 / ФТ-6, НФТ-3: в работу | director назначен; director2 пытается изменить чужую | InProgress для своего; 403 для чужого | [Статус](lab-12-screens/status.png), [SQL](lab-12-screens/database.png), [403](lab-12-screens/forbidden_2.png) |
| НФТ-1: сохранность | остановить API, снова запустить, войти | та же запись | По подтверждению студента и [UI после рестарта](lab-12-screens/restart.png) |

## Повтор ЛР13

ID = 5, number = 1005. Тема «Оплата рекламных материалов», сумма 18000, контрагент 2.

| Критерий | UI / Network | SQL | Факт |
|---|---|---|---|
| REQ-01 | [UI и 201](lab-13-screens/create.png), [Response](lab-13-screens/network.png) | [New](lab-13-screens/sql_new.png) | Создана новая запись, исполнитель NULL |
| REQ-02 | [UI/Response](lab-13-screens/assign.png) | [Исполнитель 5](lab-13-screens/sql_assigned.png) | Назначение без изменения New |
| REQ-03 | [UI/Response](lab-13-screens/status.png) | [InProgress](lab-13-screens/sql_status.png) | Статус изменён для назначенного директора |
| НФТ-3 | [401](lab-13-screens/guest401_2.png), [403](lab-13-screens/owner403_2.png) | — | Отказы по правилам |
| НФТ-1 | [Итоговый UI после заявленного рестарта](lab-13-screens/restart.png) | [Сохранённая запись](lab-13-screens/sql_status.png) | id, number, статус и исполнитель совпадают |

На снимках обоих PATCH есть Response, HTTP-код отдельно не виден. Независимый запуск и время репетиции не подтверждены.
