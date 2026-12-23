using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DynamicData;

namespace VoiceFileTransmogrifier_Redux
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private DispatcherTimer dispatcherTimer;
		private Stopwatch timer = new Stopwatch();

		public ObservableCollection<VoiceFileMatch> voicedFileMatches { get; } = new();
		public ObservableCollection<QuestToggles> questMatches { get; } = new();

		public MainWindow()
		{
			InitializeComponent();

			/*
			var rand = new Random();

			for (int i = 0; i < 10; i++)
			{
				VoiceFileMatches.Add(new VoiceFileMatch((float)rand.NextDouble(), "Test Phrase",
					"Test phrase", "\\SomeFile", 
					"AnotherFile.text"));
			}
			*/

			dispatcherTimer = new DispatcherTimer();
			dispatcherTimer.Tick += dispatcherTimer_Tick;
			dispatcherTimer.Interval = TimeSpan.FromSeconds(1);
		}

		private void dispatcherTimer_Tick(object? sender, EventArgs e)
		{
			StatusLabel.Content = timer.Elapsed;
		}

		private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{

		}

		private void BrowsePlugin_Button_Click(object sender, RoutedEventArgs e)
		{
			// Configure open file dialog box
			var dialog = new Ookii.Dialogs.Wpf.VistaOpenFileDialog()
			{
				Filter = "All files (*.*)|*.*|Creation Kit Plugins (*.esp)|*.esp|Creation Kit Masters (*.esm)|*.esm |Creation Kit Light Plugin (*.esl)|*.esl" // Filter files by extension
			};

			// Show open file dialog box
			var result = dialog.ShowDialog();

			// Process open file dialog box results
			if (result == true)
			{
				PathToPlugin.Text = dialog.FileName;
			}
		}

		private void BrowseVosk_Button_Click(object sender, RoutedEventArgs e)
		{
			// Configure open file dialog box
			var dialog = new Ookii.Dialogs.Wpf.VistaFolderBrowserDialog();

			// Show open file dialog box
			var result = dialog.ShowDialog();

			// Process open file dialog box results
			if (result == true)
			{
				PathToVosk.Text = dialog.SelectedPath;
			}
		}

		private void BrowseAudio_Button_Click(object sender, RoutedEventArgs e)
		{
			// Configure open file dialog box
			var dialog = new Ookii.Dialogs.Wpf.VistaFolderBrowserDialog();

			// Show open file dialog box
			var result = dialog.ShowDialog();

			// Process open file dialog box results
			if (result == true)
			{
				PathToAudioFiles.Text = dialog.SelectedPath;
			}
		}

		private async void StartProcessing_Button_Click(object sender, RoutedEventArgs e)
		{
			StatusLabel.Content = "Working...";

			var voskPath = PathToVosk.Text;
			var pluginPath = PathToPlugin.Text;
			var audioPath = PathToAudioFiles.Text;

			timer.Restart();
			dispatcherTimer.Start();

			var matchesList = await Task.Run(() => ProcessingLogic.StartProcessing(voskPath, pluginPath, audioPath));

			//matchesList.W.GroupBy()

			voicedFileMatches.Clear();
			voicedFileMatches.AddRange(matchesList);

			dispatcherTimer.Stop();
			ProgressBar.Value = 100;
			StatusLabel.Content = "Done!";
		}
	}
}
