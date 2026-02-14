using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Benchmark 
{
    private bool benchmarking;
    private TextMeshProUGUI benchmarkText;
    private SortingManager sortingManager;
    
    int maxArrayLength = 100000;
    int runCount = 5;
    int testCount = 4;
    


    public void SetBenchmarking(bool state)
    {
        benchmarking = state;
    }

    public Benchmark(TextMeshProUGUI benchmarkText)
    {
        this.benchmarkText = benchmarkText;
        this.sortingManager = SortingManager.GetSingleton();
    }

    public IEnumerator Benchmark_Coroutine()
    {
        string text = $"Benchmark results (Random array)):\n";
        benchmarkText.text = text;

        int step = Math.Max(1, maxArrayLength / runCount);

        for (int run = 1; run <= runCount; run++)
        {
            int currentSize = step * run;
            
            SortSettings sort_settings = new(0, ArrayType.Random, currentSize, 0);

            text += $"\n=== Array size {currentSize:N0} ===\n";
            benchmarkText.text = text;

            var results = new ConcurrentQueue<string>();
            var threads = new List<Thread>();

            for (int i = 0; i < (int)SortType.last; i++)
            {
                if ((SortType)i == SortType.BogoSort)
                    continue;

                SortSettings local_settings = sort_settings;
                local_settings.sortType = (SortType)i;

                Thread t = new Thread(() =>
                {
                    // Warm-up
                        _ = sortingManager.StartSortingNormal(local_settings);

                        long[] times = new long[testCount];
                        for (int j = 0; j < testCount && benchmarking; j++)
                            times[j] = sortingManager.StartSortingNormal(local_settings);

                        string algoName = (int)local_settings.sortType switch
                        {
                            (int)SortType.BubbleSort => "BubbleSort",
                            (int)SortType.SelectionSort => "SelectionSort",
                            (int)SortType.InsertionSort => "InsertionSort",
                            (int)SortType.QuickSort => "QuickSort",
                            (int)SortType.MergeSort => "MergeSort",
                            (int)SortType.HeapSort => "HeapSort",
                            (int)SortType.CocktailSort => "CocktailSort",
                            (int)SortType.BitonicSort => "BitonicSort",
                            (int)SortType.BogoSort => "BogoSort",
                            (int)SortType.PancakeSort => "PancakeSort",
                            (int)SortType.RadixSort => "RadixSort",
                            _ => "Unknown"
                        };

                        double avg = times.Average();

                        // Highlight average in bold and green
                        string avgPretty = avg >= 1000
                            ? $"<b><color=#00FF00>{avg:N0} ms ({avg / 1000:F2} s)</color></b>"
                            : $"<b><color=#00FF00>{avg:N0} ms</color></b>";

                        // Make individual runs smaller and gray
                        string runTimes = string.Join(", ", times.Select(ti =>
                            $"<color=#888888>{ti:N0} ms</color>"));

                        string result = $"{algoName,-12}: {avgPretty}\n   Tries: {runTimes}\n";
                        results.Enqueue(result);
                        
                });

                threads.Add(t);
            }

            foreach (Thread t in threads)
                t.Start();

            int finishedCount = 0;
            while (finishedCount < threads.Count)
            {
                if (!benchmarking)
                {
                    benchmarkText.text = "";
                    yield break;
                }

                while (results.TryDequeue(out string result))
                {
                    text += result;
                    benchmarkText.text = text;
                    finishedCount++;
                }
                
                yield return null;
            }

            foreach (var t in threads)
                t.Join();
        }
    }
}
