# SerialTVCatalog — версия без оформления

Откройте `SerialTVCatalog-Без-дизайна.sln` в Visual Studio и запустите на Windows (F5). Требуется workload «Разработка классических приложений .NET» и .NET Framework 4.8 Developer Pack. Форма поддерживает **Просмотреть конструктор** для настройки свойств окна; элементы таблицы создаются в `MainForm.cs`. Подробности: [`../SerialTVCatalog/РАБОТА_В_VISUAL_STUDIO.md`](../SerialTVCatalog/РАБОТА_В_VISUAL_STUDIO.md). Это простая WinForms-версия с уже заполненным стартовым каталогом, поиском и фильтрацией таблицы. Добавление пользовательских карточек отключено; данные сериалов хранятся в `%AppData%\SerialTVCatalog\series.json`.

## Как добавить оформление
Самый быстрый способ — скопировать папку `SerialTVCatalog` (с оформленной версией) и сохранить ее отдельно, чтобы не смешивать простую и оформленную реализации. Либо перенесите из нее `MainForm.cs` в этот проект (заменив старый `MainForm.cs`) и добавьте необходимые ссылки `System.Drawing`, `System.Windows.Forms`, `System.Web.Extensions` в проект.

Чтобы сделать свое оформление поверх этой версии:
1. В `MainForm` измените `BackColor`, `ForeColor`, шрифты и `FlatStyle` у формы, кнопок и таблицы.
2. Для карточек вместо таблицы создайте `FlowLayoutPanel`, а на каждый объект сериализуйте `Panel`-карточку. Установите карточке `Margin`, `Padding`, скругление через собственный `Panel.OnPaint` и `Cursor = Cursors.Hand`.
3. Градиент рисуйте в переопределенном `OnPaintBackground`: `LinearGradientBrush(ClientRectangle, color1, color3, angle)`. Для трех оттенков используйте `ColorBlend` и `InterpolationColors`.
4. На карточке поместите `PictureBox` с постером; загрузите изображение в `Image.FromFile` или `WebClient`, а `SizeMode` установите `Zoom`.
5. Для эффекта движения подпишитесь на `MouseEnter` и `MouseLeave` и плавно изменяйте позицию/тень карточки (например, `Timer` для интерполяции). Не создавайте повторные подписки при перерисовке.
6. Храните палитры жанров в словаре `Dictionary<string,string[]>`; цвета из ТЗ уже внесены в оформленный проект.

Подробная готовая реализация эффектов и палитр — в `../SerialTVCatalog/MainForm.cs`.
