using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Concurrent;
using System.ComponentModel;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject menuScreen, animationScreen;
    [SerializeField] private  Slider speedSlider;
    [SerializeField] private  TMP_InputField elementCountInputField;
    [SerializeField] private  TextMeshProUGUI statsText, benchmarkText;
    [SerializeField] private  TMP_Dropdown arrayTypeDropdown;

    private SortingManager sortingManager;
    private Benchmark benchmark;
    
    private void Start() {
        sortingManager = SortingManager.GetSingleton();
        benchmark = new Benchmark(benchmarkText);
    }

    public void ChooseAlgorithm(int algorithm_index)
    {
        benchmarkText.text = "";

        SortSettings sort_settings = new()
        {
            arraySize = int.Parse(elementCountInputField.text),
            stepTimeMs = (int)Mathf.Pow(speedSlider.value, 2),
            arrayType = (ArrayType)arrayTypeDropdown.value,
            sortType = (SortType)algorithm_index
        };

        menuScreen.SetActive(false);
        animationScreen.SetActive(true);
        sortingManager.StartSortingAnimation(sort_settings);
    }

    public void BackToMenu()
    {
        benchmark.SetBenchmarking(false);
        
        menuScreen.SetActive(true);
        sortingManager.Stop();
        animationScreen.SetActive(false);
        FindAnyObjectByType<AudioSource>().Stop();
    }

    public void UpdateStats(SortStats stats)
    {
        statsText.text = $"Read operations: {stats.read_count}\nWrite operations: {stats.write_count}\nCurrent time: {Time.time-stats.start_time}";
    }

    public void StartBenchmark()
    {
        benchmark.SetBenchmarking(true);
        StartCoroutine(benchmark.Benchmark_Coroutine());

        menuScreen.SetActive(false);
        animationScreen.SetActive(true);
    }


}

public struct SortStats
{
    public int read_count;
    public int write_count;
    public float start_time, end_time;

    public SortStats(int read_count, int write_count, float start_time, float end_time = 0)
    {
        this.read_count = read_count;
        this.write_count = write_count;
        this.start_time = start_time;
        this.end_time = end_time;
    }
}