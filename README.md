# Repeaterbeater 🎧

Una mascota pixel art que vive en tu escritorio y te lee PDFs en voz alta,
resaltando la palabra que va diciendo. 100% local: sin internet, sin cuentas,
sin servicios de pago.

> 🚧 En desarrollo. Hecho con cariño para Noa.

## Características (planeadas)
- Lectura de PDFs con texto seleccionable
- Voces en español e inglés (Kokoro vía ONNX)
- Resaltado de la palabra actual
- Recuerda dónde te quedaste

## Estructura
| Carpeta | Qué es |
|---|---|
| `.lab/` | Laboratorio en Python para probar voces y velocidad |
| *(pronto)* `engine/` | Motor en C#: PDF → texto → voz |
| *(pronto)* `app/` | Proyecto Godot 4 con la mascota y la interfaz |

## Laboratorio (requisitos)
- Windows 10/11, [uv](https://docs.astral.sh/uv/), [espeak-ng](https://github.com/espeak-ng/espeak-ng/releases)
- GPU NVIDIA opcional

```
cd .lab
uv sync
uv run python scripts/poc.py ruta/al.pdf --lang es --page 0
```

## Licencia
MIT