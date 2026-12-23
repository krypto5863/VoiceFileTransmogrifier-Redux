using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using F23.StringSimilarity;
using Mutagen.Bethesda.Skyrim;
using Newtonsoft.Json;
using Vosk;
using Model = Vosk.Model;

namespace VoiceFileTransmogrifier_Redux;

public class ProcessingLogic
{
	private static Model? _loadedModel;
	private static readonly VoskObjectPool<VoskRecognizer> VoskRecognizerPool = new(() => new VoskRecognizer(_loadedModel, 44100.0f));

	public static List<VoiceFileMatch> StartProcessing(string voskModelDirectory, string pluginPath, string audioDirectory)
	{
		Vosk.Vosk.SetLogLevel(-1);
		_loadedModel ??= new Model(voskModelDirectory);

		var fileTranscribed = new ConcurrentDictionary<string, string>();

		var audioFiles = Directory.EnumerateFiles(audioDirectory, "*.wav");

		Debug.WriteLine("Done loading Vosk");

		Parallel.ForEach(audioFiles, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, file =>
		{
			var rec = VoskRecognizerPool.Get();
			var transcription = TranscribeFile(rec, file);
			VoskRecognizerPool.Return(rec);

			fileTranscribed[file] = transcription.text ?? string.Empty;
		});

		Debug.WriteLine("Done Transcribing");

		var mod = SkyrimMod.CreateFromBinary(pluginPath, SkyrimRelease.SkyrimSE);
		var linkCache = mod.ToImmutableLinkCache();

		var matches = new List<VoiceFileMatch>();

		Debug.WriteLine("Now Matching");

		foreach (var topic in mod.DialogTopics.Records)
		{
			var quest = topic.Quest.TryResolve(linkCache);

			if (quest == null)
			{
				continue;
			}

			foreach (var response in topic.Responses)
			{
				var key = "00" + response.FormKey.IDString();

				Debug.WriteLine(key);

				foreach (var lines in response.Responses)
				{
					var match = FindClosestString(fileTranscribed, lines.Text, out var similarity);
					matches.Add(new VoiceFileMatch(similarity, lines.Text, match.Value, match.Key, MakeAudioFileName(quest.EditorID, topic.EditorID, key, lines.ResponseNumber.ToString()), quest));
				}
			}
		}

		Debug.WriteLine("Done Matching.");

		return matches;
	}

	public static VoskResult TranscribeFile(VoskRecognizer? recognizer, string file)
	{
		Debug.Assert(recognizer != null, nameof(recognizer) + " != null");

		recognizer.SetMaxAlternatives(0);
		recognizer.SetWords(true);

		using (Stream source = File.OpenRead(file))
		{
			var buffer = new byte[4096];
			int bytesRead;

			while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
			{
				recognizer.AcceptWaveform(buffer, bytesRead);
			}
		}

		var transcribedResult = JsonConvert.DeserializeObject<VoskResult>(recognizer.FinalResult());
		return transcribedResult!;
	}

	private static readonly Cosine CosineStringDistance = new();
	public static KeyValuePair<string, string> FindClosestString(ICollection<KeyValuePair<string, string>> transcribedFiles, string targetString, out double similarity)
	{
		var closestMatch = transcribedFiles.MaxBy(r => CosineStringDistance.Similarity(r.Value, targetString));
		similarity = CosineStringDistance.Similarity(closestMatch.Value, targetString);

		return closestMatch;
	}

	private static string NormalizeResponseText(string input)
	{
		input = Regex.Replace(input, @"\(.*?\)", "");
		input = Regex.Replace(input, @"\{.*?\}", "");
		input = new string(input.ToLower().Where(c => !char.IsPunctuation(c) || c == '\'').ToArray());

		return input;
	}

	public static string MakeAudioFileName(string questId, string topicId, string responseFormKey,
		string responseIndex)
	{
		questId = questId ?? string.Empty;
		topicId = topicId ?? string.Empty;

		var name = questId[..Math.Min(questId.Length, 10)] + "_" + topicId[..Math.Min(topicId.Length, 20)];
		name = name[..Math.Min(name.Length, 26)];

		return name + "_" + responseFormKey + "_" + responseIndex;
	}
}