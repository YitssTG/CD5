# V7.5.3 — 01. Pulido Global de Tablet UI

## Alcance
Unificación tipográfica, alineación, márgenes internos, contraste de botones y uso de sprites compartidos en `RoleTerminalUI`, `FieldUI`, `UIFactory`, `SqlDiagnosisView` y `PhishingInspectionView`.

## Cambios verificados
- **`Assets/Scripts/Incidents/UI/FieldUI.cs`**:
  - Tipografía unificada con `FieldTerminalMono` en `FieldUI.Text(...)` y `FieldUI.Style(...)`.
  - Márgenes internos uniformes (`new Vector4(4f, 2f, 4f, 2f)` en textos y `new Vector4(8f, 4f, 8f, 4f)` en botones).
  - Alineación automática: `TextAlignmentOptions.TopLeft` en textos multilínea y `TextAlignmentOptions.MidlineLeft` en líneas simples; `TextAlignmentOptions.Center` en botones.
  - Contraste de botones primarios (`cardGreen`) corregido a texto blanco (`White = #E4EDF5`) en lugar de texto oscuro (`Bg`).
- **`Assets/Scripts/Incidents/UI/UIFactory.cs`**:
  - Fallback a `FieldTerminalMono` cuando `skin == null` y márgenes uniformes (`4f, 3f, 4f, 3f` / `7f, 4f, 7f, 4f`).
- **`Assets/Scripts/Roles/RoleTerminalUI.cs` y `RoleTerminalUI.Design.cs`**:
  - Pestañas (`Operaciones`, `Tickets`, `Historial`, `Tutorial`), tarjetas de dashboard y metadatos de tickets estilizados con `MinigameArtCatalog` (`panelTechA`, `panelTechB`, `cardSlate`, `cardCyan`).
- **`Assets/Scripts/Incidents/UI/PhishingInspectionView.cs`**:
  - Margen izquierdo ampliado a `48f` en las filas de evidencias para evitar superposición del corchete `[  ]` con el borde izquierdo de `su_card_slate`.

## Verificación
- `ValidateAll8Views.Run()`: `8_VIEWS_OK; catalog=OK`.
- Captura en Play Mode (`Screenshots/V7_5_3_Preview_SqlDiagnosis.png`, `Screenshots/V7_5_3_Preview_PhishingInspection.png`): textos legibles, botones primarios con contraste correcto y sin recortes.
