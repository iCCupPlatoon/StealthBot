# Порт StealthBot: VB6 -> VB.NET (.NET 10)

## Структура
- `src-vb6/`    — оригинальные исходники Visual Basic 6 (Bot.vbp, .bas/.cls/.frm)
- `tools/vb6_to_vbn.py` — скрипт-конвертер (Python 3). Запуск: `python3 tools/vb6_to_vbn.py`
- `src-vb-net/` — результат конвертации, проект VB.NET:
  - `StealthBot.vbproj` — SDK-style проект, TargetFramework `net10.0-windows`, WinForms
  - `Modules/` — 40 модулей (.bas -> Module)
  - `Classes/` — 40 классов (.cls -> Class, Class_Initialize -> New)
  - `Forms/`   — 21 формы (.frm -> Partial Class ... Inherits Form; код форм, дизайн не перенесён)

## Что делает конвертер
- Type/End Type -> Structure/End Structure
- Long -> Integer, Integer -> Short, Variant -> Object
- MsgBox -> MessageBox.Show и т.п.
- Declare ... Lib -> P/Invoke-объявления (сигнатуры проверить!)
- Удаляет VB6-атрибуты (Attribute ...)

## Что осталось сделать вручную (в Visual Studio 2026)
1. Открыть `src-vb-net/StealthBot.vbproj`, запускать `dotnet build` и итеративно править ошибки.
2. Заменить OCX/VB6-контролы на аналоги .NET: Winsock -> System.Net.Sockets,
   Timer/Tick -> System.Windows.Forms.Timer, MSComm -> System.IO.Ports, CommonDialog -> OpenFileDialog и т.д.
3. В дизайнере воссоздать элементы управления 21 формы (каждая помечена TODO),
   добавить файлы Designer.vb с InitializeComponent.
4. Проверить P/Invoke-сигнатуры (особенно указатели/структуры wsock32, BNCSutil.dll, Warden.dll).
5. Выбрать корректную StartupObject (сейчас указан StealthBot.frmChat).
