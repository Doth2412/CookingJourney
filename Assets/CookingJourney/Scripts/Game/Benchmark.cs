using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CookingJourney.Game
{
    /// <summary>
    /// Started with "CookingJourney.exe -benchmark folder". Runs a busy shift of every act without anyone at the controls,
    /// writes the frame times and a picture of each to the folder, and quits. The player's save is not touched.
    /// </summary>
    public sealed class Benchmark : MonoBehaviour
    {
        private const string Argument = "-benchmark";
        private const float WarmUpSpeed = 8;
        private const float WarmUpSeconds = 4;
        private const float MeasuredSeconds = 6;
        private const float DegreesPerSecond = 60;

        private readonly float[] sound = new float[1024];
        private string folder;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartWhenAsked()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(arguments, Argument);
            if (index < 0 || index + 1 >= arguments.Length) return;
            var runner = new GameObject("Benchmark").AddComponent<Benchmark>();
            runner.folder = arguments[index + 1];
            DontDestroyOnLoad(runner);
            GameRoot.SaveStoreOverride = new MemorySaveStore();
        }

        private IEnumerator Start()
        {
            Directory.CreateDirectory(folder);
            // The first scene has to finish starting, or it would use up what is set for the next one.
            yield return null;
            yield return null;
            var report = new List<string> { $"{SystemInfo.graphicsDeviceName}, {Screen.width}x{Screen.height}" };
            for (int act = 0; act < GameCatalog.Create().Acts.Count; act++)
            {
                yield return LoadBusyShift(act);
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                yield return Measure(act, report);
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"act{act + 1}.png"));
                yield return null;
            }
            File.WriteAllLines(Path.Combine(folder, "benchmark.txt"), report);
            Application.Quit();
        }

        private static IEnumerator LoadBusyShift(int act)
        {
            GameRoot.SaveStoreOverride = MemorySaveStore.AtAct(act);
            GameRoot.SkipsTitle = true;
            yield return SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
            yield return null;
            DayCycle day = FindAnyObjectByType<GameRoot>().Session.Day;
            day.OpenKitchen();
            day.StartService();
            Time.timeScale = WarmUpSpeed;
            yield return new WaitForSecondsRealtime(WarmUpSeconds);
            Time.timeScale = 1;
        }

        /// <summary>Looks all the way around, because some directions cost more than others.</summary>
        private IEnumerator Measure(int act, List<string> report)
        {
            Transform player = FindAnyObjectByType<PlayerController>().transform;
            var frames = new List<float>();
            float loudest = 0;
            float start = Time.realtimeSinceStartup;
            yield return null;
            while (Time.realtimeSinceStartup - start < MeasuredSeconds)
            {
                player.Rotate(0, DegreesPerSecond * Time.unscaledDeltaTime, 0);
                yield return null;
                frames.Add(Time.unscaledDeltaTime);
                AudioListener.GetOutputData(sound, 0);
                loudest = Mathf.Max(loudest, sound.Max(Mathf.Abs));
            }
            frames.Sort();
            float slowPart = frames.Skip(frames.Count * 99 / 100).Average();
            report.Add($"Act {act + 1}: {1 / frames.Average():0} FPS on average, {1 / slowPart:0} FPS in the slowest 1%, " +
                $"slowest frame {frames.Last() * 1000:0.0} ms, loudest sound {loudest:0.00}");
        }
    }
}
