using System.Diagnostics;
using System.Text;
using KokoroSharp;
using Repeaterbeater.Engine.Narration;
using Repeaterbeater.Engine.Pdf;
using KokoroSharp.Processing;

Console.OutputEncoding = Encoding.UTF8;

const int SampleRate = 24000;
const int BytesPerSample = 2; // KokoroSharp returns raw 16-bit mono PCM
const double BytesPerSecond = SampleRate * BytesPerSample;

if (args.Length < 3)
{
    Console.WriteLine("Usage: dotnet run -- <file.pdf> <page (1-based)> <es|en> [voice]");
    return 1;
}

var path = args[0];
var pageNumber = int.Parse(args[1]);
var lang = args[2];

var defaultVoices = new Dictionary<string, string> { ["es"] = "ef_dora", ["en"] = "af_heart" };
if (!defaultVoices.TryGetValue(lang, out var voiceName))
{
    Console.WriteLine("Unsupported language. Use 'es' or 'en'.");
    return 1;
}
if (args.Length >= 4) voiceName = args[3];

using var pdf = new PdfTextExtractor(path);
var text = pdf.GetPageText(pageNumber);
var sentences = SentenceSplitter.Split(text);
Console.WriteLine($"{text.Length} chars, {sentences.Count} sentences");

var sw = Stopwatch.StartNew();
var synth = KokoroWavSynthesizer.LoadModel(); 
var voice = KokoroVoiceManager.GetVoice(voiceName);
var pipeline = new KokoroTTSPipelineConfig
{
    SecondsOfPauseBetweenProperSegments = new PauseAfterSegmentStrategy(
        CommaPause: 0.1f, PeriodPause: 0.25f, QuestionMarkPause: 0.25f,
        ExclamationMarkPause: 0.25f, NewLinePause: 0.25f, OthersPause: 0.25f)
};
synth.Synthesize(lang == "es" ? "Hola." : "Hello.", voice, pipeline);
Console.WriteLine($"Model load (incl. warm-up): {sw.Elapsed.TotalSeconds:F1}s");

var audio = new List<byte>();
var words = new List<WordTiming>();
double firstAudioAt = 0;

sw.Restart();
foreach (var sentence in sentences)
{
    var pcm = synth.Synthesize(sentence, voice, pipeline);
    if (firstAudioAt == 0) firstAudioAt = sw.Elapsed.TotalSeconds;

    var start = audio.Count / BytesPerSecond;
    var duration = pcm.Length / BytesPerSecond;
    words.AddRange(WordTimingEstimator.Estimate(sentence, start, duration));
    audio.AddRange(pcm);
}
var genSeconds = sw.Elapsed.TotalSeconds;
var audioSeconds = audio.Count / BytesPerSecond;

Directory.CreateDirectory("out");
var output = Path.Combine("out", $"{Path.GetFileNameWithoutExtension(path)}_p{pageNumber}_{lang}_{voiceName}_sent.wav");
KokoroWavSynthesizer.SaveAudioToFile(audio.ToArray(), output);

Console.WriteLine($"Audio: {audioSeconds:F1}s | Generation: {genSeconds:F1}s | RTF: {genSeconds / audioSeconds:F2}");
Console.WriteLine($"First audio ready after: {firstAudioAt:F2}s");
Console.WriteLine($"Saved to {output}");
Console.WriteLine();

void Print(int i) => Console.WriteLine($"{i,4}  {words[i].Start,7:F2} – {words[i].End,7:F2}  {words[i].Word}");
for (var i = 0; i < Math.Min(15, words.Count); i++) Print(i);
Console.WriteLine("   ...");
for (var i = Math.Max(15, words.Count - 5); i < words.Count; i++) Print(i);

return 0;