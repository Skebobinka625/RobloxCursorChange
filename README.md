# RobloxCursorChange

A small Windows app for changing the two Roblox arrow cursors. Preview either PNG before applying it and undo the last replacement for each Roblox version.

**Made by Skebobinka625/Lyasya_coolest_cat**

[Русская инструкция](#русская-инструкция) · [MIT license](LICENSE)

![RobloxCursorChange in English](docs/en.png)

Roblox updates very frequently, which causes your custom cursors to disappear; that’s why I’ve prepared a program that handles this for you.

## Build and run

On Windows with .NET Framework 4.8, download the source ZIP, extract it and double-click `build.cmd`. Run `bin\RobloxCursorChange.exe`. The build uses the Windows .NET Framework C# compiler and requires no external packages.

## Change your cursors

1. Close Roblox. Start RobloxCursorChange and confirm the version folder. Choose **No** to check the next matching folder.
2. Drop a PNG onto either slot or click it to browse. The slot determines the target, so the source can have any filename.
3. To import by name, drop one or both files onto **Match PNGs by filename**. Only `ArrowCursor.png` and `ArrowFarCursor.png` are accepted. Renaming another format to `.png` will not work. Each PNG must be at most 16 MB.
4. Check the previews, click **Replace cursors** and reopen Roblox.

**Clear** discards pending selections. **Undo replacement** restores the files saved immediately before your latest replacement for that version. Each new replacement overwrites the previous backup. A Roblox update may install a new version and reset your cursors.

English is the default. Choose **Settings → Русский** to switch languages. Your choice is saved locally.

## Local files

- Cursor directory — `%LOCALAPPDATA%\Roblox\Versions\version*\content\textures\Cursors\KeyboardMouse`
- Backup — `%LOCALAPPDATA%\RobloxCursorChange\<version>\last`
- Language — `%LOCALAPPDATA%\RobloxCursorChange\language.txt`

RobloxCursorChange is an independent project and is not affiliated with Roblox.

## Similar projects

I developed RobloxCursorChange independently. Other projects didn’t inspire it. I discovered these similar projects on GitHub only after building the app.

- [pattada28958/roblox-cursor-changer](https://github.com/pattada28958/roblox-cursor-changer)
- [RealZ9R/RobloxAutoCursorChanger](https://github.com/RealZ9R/RobloxAutoCursorChanger)
- [szimione/RobloxCursorChanger](https://github.com/szimione/RobloxCursorChanger)

## Русская инструкция

**Автор — Skebobinka625/Lyasya_coolest_cat**

![Интерфейс на русском](docs/ru.png)

Роблокс очень часто обновляется, из за чего ваши смененные курсоры пропадают, поэтому я подготовил программу которая делает это дело за вас

Для сборки на Windows с .NET Framework 4.8 распакуйте архив исходников и запустите `build.cmd`. Программа появится в `bin\RobloxCursorChange.exe`.

1. Закройте Roblox. Запустите программу и подтвердите папку версии. Кнопка **No** покажет следующую подходящую папку, если она есть.
2. Выберите **Settings → Русский**. Программа запомнит выбор.
3. Перетащите PNG до 16 МБ в нужную ячейку. Имя может быть любым. Другие форматы не принимаются, даже если поменять расширение на `.png`. Для автоматической замены по имени используйте кнопку **Выбрать PNG по имени файла** и файлы `ArrowCursor.png` или `ArrowFarCursor.png`.
4. Проверьте изображения, нажмите **Заменить курсоры** и снова запустите Roblox.

Кнопка **Очистить** сбрасывает выбор. Кнопка **Отменить замену** восстанавливает файлы до последней операции. Для каждой версии хранится одна резервная копия. После обновления Roblox замену может потребоваться повторить.

## Похожие проекты

Я разработал RobloxCursorChange самостоятельно, не вдохновляясь чужими проектами. Уже после создания программы я узнал, что на GitHub есть похожие решения.

- [pattada28958/roblox-cursor-changer](https://github.com/pattada28958/roblox-cursor-changer)
- [RealZ9R/RobloxAutoCursorChanger](https://github.com/RealZ9R/RobloxAutoCursorChanger)
- [szimione/RobloxCursorChanger](https://github.com/szimione/RobloxCursorChanger)
