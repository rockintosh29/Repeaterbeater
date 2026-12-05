using Godot;
using Repeaterbeater.Core.Pdf;

public partial class Main : Node
{
	public override void _Ready()
	{
		// res:// is the app/ folder; the sample PDF lives in ../.lab/samples
		var appDir = ProjectSettings.GlobalizePath("res://");
		var pdfPath = System.IO.Path.GetFullPath(
			System.IO.Path.Combine(appDir, "..", ".lab", "samples", "testbook.pdf"));

		using var pdf = new PdfTextExtractor(pdfPath);
		var text = pdf.GetPageText(6);

		GD.Print($"Pages: {pdf.PageCount}");
		GD.Print(text[..System.Math.Min(200, text.Length)]);
	}
}
