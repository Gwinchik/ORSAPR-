# Папка lib

Сюда нужно положить файл `Autodesk.Inventor.Interop.dll` (его нельзя распространять
отдельно, он ставится вместе с Autodesk Inventor):

```
C:\Program Files\Autodesk\Inventor 2025\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
```

Проекты `Wrapper` и `View` ссылаются на этот файл через `HintPath`
(`..\..\lib\Autodesk.Inventor.Interop.dll`), свойство «Встроить типы взаимодействия»
выключено (`EmbedInteropTypes = False`).
