# VoiceFileTransmogrifier-Redux

A Windows desktop tool that matches loose voice recordings to the dialogue lines in a Skyrim SE plugin, and works out the file name each recording should have.

It transcribes your audio offline with [Vosk](https://alphacephei.com/vosk/), reads the dialogue from the plugin with [Mutagen](https://github.com/Mutagen-Modding/Mutagen), and pairs each line with the recording whose transcription is most similar.

> **Work in progress:** the tool currently only previews matches. It does not rename any files yet, and the Quests tab is empty.

## Requirements

- Windows
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later to build, and the .NET 6 Desktop Runtime to run
- A [Vosk model](https://alphacephei.com/vosk/models) for the language of your recordings, downloaded and unzipped
- Recordings as `.wav` files at 44.1 kHz (16-bit mono PCM, as Vosk expects), all directly in one folder; subfolders are not searched

## Build and run

From the repository root:

```
dotnet run --project VoiceFileTransmogrifier-Redux
```

Or open `VoiceFileTransmogrifier-Redux.sln` in Visual Studio or Rider.

## Usage

1. On the **Getting Started** tab, choose your plugin (`.esp`, `.esm` or `.esl`), the Vosk model folder and the audio folder.
2. Click **Start!** and wait for the status bar to say "Done!".
3. Open the **Overview** tab. Matches are grouped by quest, showing the original line, the transcription, the similarity score and the target file name.

Matches with a similarity of 0.60 or higher are enabled by default.

## Limitations

- Only dialogue whose quest is defined in the selected plugin is matched; lines attached to quests from its masters are skipped.
- Every line is given its closest recording, so the same recording can appear against several lines. Check low scores by hand.
- The Vosk model is loaded once per session. Restart the app to switch models.
