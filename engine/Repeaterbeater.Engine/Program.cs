using System.Diagnostics;
using System.Text;
using KokoroSharp;
using Repeaterbeater.Engine.Pdf;

Console.OutputEncoding = Encoding.UTF8;

if (args.Length < 3)
{
    Console.WriteLine("Uso: dotnet run -- <ruta.pdf> <página (desde 1)> <es|en> [voz]");
    return 1;
}

var ruta = args[0];
var numPagina = int.Parse(args[1]);
var lang = args[2];

var vocesPorDefecto = new Dictionary<string, string> { ["es"] = "ef_dora", ["en"] = "af_heart" };
if (!vocesPorDefecto.TryGetValue(lang, out var nombreVoz))
{
    Console.WriteLine("Idioma no soportado. Usa 'es' o 'en'.");
    return 1;
}
if (args.Length >= 4) nombreVoz = args[3];

using var pdf = new PdfTextExtractor(ruta);
var texto = pdf.GetPageText(numPagina);
Console.WriteLine($"{texto.Length} caracteres: {texto[..Math.Min(120, texto.Length)]}...");

var sw = Stopwatch.StartNew();
var synth = KokoroWavSynthesizer.LoadModel(); // la primera vez descarga el modelo
var voz = KokoroVoiceManager.GetVoice(nombreVoz);
Console.WriteLine($"Carga del modelo: {sw.Elapsed.TotalSeconds:F1}s");

sw.Restart();
byte[] wav = synth.Synthesize(texto, voz);
var tGen = sw.Elapsed.TotalSeconds;

// Duración a partir del encabezado WAV: bytes de audio / bytes por segundo (offset 28)
var bytesPorSegundo = BitConverter.ToInt32(wav, 28);
var dur = (double)(wav.Length - 44) / bytesPorSegundo;

Directory.CreateDirectory("out");
var salida = Path.Combine("out", $"{Path.GetFileNameWithoutExtension(ruta)}_p{numPagina}_{lang}_{nombreVoz}_ks.wav");
KokoroWavSynthesizer.SaveAudioToFile(wav, salida);

Console.WriteLine($"Audio: {dur:F1}s | Generación: {tGen:F1}s | RTF: {tGen / dur:F2}");
Console.WriteLine($"Guardado en {salida}");

return 0;