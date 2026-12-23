using System.IO;
using Mutagen.Bethesda.Skyrim;

namespace VoiceFileTransmogrifier_Redux;

public class VoiceFileMatch
{
	public bool DoRename { get; set; }
	public double Similarity { get; init; }
	public string OriginalText { get; init; }
	public string TranscribedText { get; init; }
	public string OriginalFilePath { get; init; }
	public string OriginalFileName => Path.GetFileName(OriginalFilePath);
	public string TargetFileName { get; init; }

	public IQuestGetter? Quest { get; init; }

	public string QuestId => Quest?.EditorID ?? Quest?.FormKey.ToString() ?? string.Empty;
	//public IDialogTopic? Topic { get; init; }

	public VoiceFileMatch(double similarity, string originalText, string transcribedText, string originalFilePath, string targetFileName, IQuestGetter quest)
	{
		Similarity = similarity;
		OriginalText = originalText;
		TranscribedText = transcribedText;
		OriginalFilePath = originalFilePath;
		TargetFileName = targetFileName;

		Quest = quest;
		//Topic = null;

		DoRename = Similarity >= 0.60f;
	}

	public void RenameFile()
	{
		//Todo
	}
}