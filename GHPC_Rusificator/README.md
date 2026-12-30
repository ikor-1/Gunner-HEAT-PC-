# GHPC Rusificator — русификатор Gunner, HEAT, PC!

Русификатор для игры **Gunner, HEAT, PC!** (GHPC): меню, интерфейс, брифинги, радиосообщения и субтитры.

Автор: **ZVerOboy125**.
GitHub проекта: [ikor-1/Gunner-HEAT-PC- → GHPC_Rusificator](https://github.com/ikor-1/Gunner-HEAT-PC-/tree/main/GHPC_Rusificator)

## Что сделано

- Переведены главное меню, настройки, справка по управлению, окно «Список изменений».
- Переведены брифинги миссий, описания, задачи и сообщения на карте.
- Переведены радиосообщения HUD (доклады, подкрепления, авиаподдержка) и субтитры экипажа.
- Переведены названия подразделений, техники и вооружения, подсказки по системам управления огнём.
- Русский шрифт подключается автоматически.
- Словарь содержит 5300+ строк; строки, которые игра собирает на ходу, переводятся шаблонами.
- Для панели модов (GHPC Mods Menu) есть страница подробностей: описание, автор, версия, дата и большая иконка.

Название игры «Gunner, HEAT, PC!» в меню оставлено оригинальным. В радиосубтитрах команда переведена как «Наводчик, кумулятивный, БТР!».

## Требования

- Gunner, HEAT, PC! (мод проверялся на версии 0.1.0-alpha+20261222).
- [MelonLoader](https://melonwiki.xyz/) 0.7.5 (ветка Open-Beta, .NET Framework).

## Установка

1. Установите MelonLoader в папку игры.
2. Скопируйте `GHPC_Russian.dll`, `GHPC_Russian.modinfo.json` и `avatar_tricolor.png` в папку `Mods` рядом с `GHPC.exe`.
3. Запустите игру. В логе MelonLoader появится строка `[GHPC_Russian] ready`.

При первом запуске рядом с DLL создаётся файл кэша перевода — его можно удалить, он пересоберётся сам.

## Настройки

Файл `GHPC_Russian.cfg` рядом с DLL:

- `1` или `ru` — русский язык включён (по умолчанию);
- `0` — перевод выключен, текст остаётся английским.

Совместимость с другими модами: мод перехватывает текст через Harmony, поэтому конфликты с модами, которые тоже меняют интерфейс, возможны. Мод «GHPC Mods Menu» поддерживается.

## Поля описания мода

`GHPC_Russian.modinfo.json`:

- `name` — GHPC Rusificator;
- `author` — ZVerOboy125;
- `version`, `date` — версия и дата;
- `description` — полное описание (переносы строк — `\n`);
- `github` — ссылка на проект;
- `image` — файл иконки (`avatar_tricolor.png`).

## Сборка из исходников

Нужны: .NET SDK и ссылка на установленную игру в свойстве `GameDir` в `GHPC_Russian/GHPC_Russian.csproj`.

```bash
cd GHPC_Russian
dotnet build -c Release -nologo
```

Готовая DLL появится в `dist/GHPC_Russian.dll`. Словарь `ru.json` встраивается в DLL как ресурс, поэтому после правок словаря нужна пересборка.

## Структура проекта

```
GHPC_Rusificator/
  GHPC_Russian.dll           — готовый мод
  GHPC_Russian.modinfo.json  — описание мода
  avatar_tricolor.png        — иконка мода
  LICENSE                    — лицензия MIT
  GHPC_Russian/
    Ru.cs               — загрузка словаря, перевод и динамические шаблоны
    Translator.cs       — перехват текста (TMP, legacy, GUI) и подбор шрифта
    ModMain.cs          — точка входа MelonLoader
    MiniJson.cs         — разбор JSON
    ru.json             — словарь английских строк и переводов
    GHPC_Russian.csproj — проект сборки
    GHPC_Russian.modinfo.json — описание мода
```

## Ограничения

- Часть строк генерируется игрой динамически; их перевод сделан шаблонами, поэтому возможны отдельные неточности.
- После обновления игры новые строки могут остаться на английском — сообщайте о них в Issues на GitHub.

## Автор и ссылки

Автор: **ZVerOboy125**.

- GitHub: [github.com/ikor-1](https://github.com/ikor-1)
- GitHub проекта: [ikor-1/Gunner-HEAT-PC-](https://github.com/ikor-1/Gunner-HEAT-PC-/tree/main/GHPC_Rusificator)
- Steam: [steamcommunity.com/id/ZVerOboy125](https://steamcommunity.com/id/ZVerOboy125/)
- Boosty (поддержка автора): [boosty.to/zveroboy125](https://boosty.to/zveroboy125)

## Лицензия

MIT, автор — ZVerOboy125 (см. файл `LICENSE`).
