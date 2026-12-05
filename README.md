# Repeaterbeater 🎧

A pixel-art desktop pet that reads PDFs aloud and highlights the word being
spoken. 100% local: no internet, no accounts, no paid services.

## Features (planned)
- Read PDFs with selectable text
- Spanish and English voices (Kokoro via [KokoroSharp](https://github.com/Lyrcaxis/KokoroSharp), CPU only)
- Highlight the current word
- Remember where you left off

## Repository layout
| Folder | What it is |
|---|---|
| `.lab/` | Python sandbox used to evaluate voices and speed |
| `engine/` | C# engine: PDF → clean text → speech |
| *(soon)* `app/` | Godot 4 project with the pet and the UI |

## Engine (requirements)
- Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download)
- No GPU needed. The Kokoro model (~320 MB) is downloaded on first run.

```
cd engine/Repeaterbeater.Engine
dotnet run -- path/to/file.pdf 6 es
```

## App (requirements)
- [Godot 4.7.2 .NET](https://godotengine.org/download) — the **.NET** edition (the standard/Steam one has no C# support)

## Lab (optional)
- [uv](https://docs.astral.sh/uv/), [espeak-ng](https://github.com/espeak-ng/espeak-ng/releases)

```
cd .lab
uv sync
uv run python scripts/poc.py path/to/file.pdf --lang es --page 0
```

## License
MIT