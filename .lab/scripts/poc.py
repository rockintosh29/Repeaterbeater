import argparse, time
from pathlib import Path

import numpy as np
import soundfile as sf
import pypdfium2 as pdfium
from kokoro import KPipeline

SR = 24000  # Kokoro genera audio a 24 kHz
LANGS = {"es": ("e", "ef_dora"), "en": ("a", "af_heart")}

def extraer_texto(ruta: Path, pagina: int) -> str:
    pdf = pdfium.PdfDocument(ruta)
    texto = pdf[pagina].get_textpage().get_text_range()
    texto = " ".join(texto.split())
    return texto

def main():
    p = argparse.ArgumentParser()
    p.add_argument("pdf", type=Path)
    p.add_argument("--lang", choices=LANGS, default="es")
    p.add_argument("--page", type=int, default=0)
    p.add_argument("--voice")
    p.add_argument("--device", choices=["cuda", "cpu"], default="cuda")
    args = p.parse_args()

    lang_code, voz_default = LANGS[args.lang]
    voz = args.voice or voz_default
    texto = extraer_texto(args.pdf, args.page)
    print(f"{len(texto)} caracteres: {texto[:120]}...")

    t0 = time.perf_counter()
    pipe = KPipeline(lang_code=lang_code, repo_id="hexgrad/Kokoro-82M", device=args.device)
    print(f"Carga del modelo: {time.perf_counter() - t0:.1f}s")

    pedazos, palabras = [], []
    offset = 0.0
    t0 = time.perf_counter()
    for r in pipe(texto, voice=voz, speed=1.0):
        if r.audio is None:
            continue
        audio = r.audio.cpu().numpy()
        pedazos.append(audio)
        for tok in (r.tokens or []):
            if tok.start_ts is not None and tok.end_ts is not None:
                palabras.append((tok.text, offset + tok.start_ts, offset + tok.end_ts))
        offset += len(audio) / SR
    t_gen = time.perf_counter() - t0

    audio = np.concatenate(pedazos)
    dur = len(audio) / SR
    out = Path("out"); out.mkdir(exist_ok=True)
    salida = out / f"{args.pdf.stem}_p{args.page}_{args.lang}_{args.device}.wav"
    sf.write(salida, audio, SR)

    print(f"Audio: {dur:.1f}s | Generación: {t_gen:.1f}s | RTF: {t_gen / dur:.2f}")
    print(f"Palabras con tiempo: {len(palabras)}")
    for txt, a, b in palabras[:15]:
        print(f"  {a:6.2f} – {b:6.2f}  {txt}")
    print(f"Guardado en {salida}")

if __name__ == "__main__":
    main()