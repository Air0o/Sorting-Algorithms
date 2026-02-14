using System.Diagnostics;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
public enum SortType
{
    BubbleSort,
    SelectionSort,
    InsertionSort,
    QuickSort,
    MergeSort,
    HeapSort,
    CocktailSort,
    BogoSort,
    PancakeSort,
    BitonicSort,
    RadixSort,
    last
}

public enum ArrayType
{
    Random,
    Inverted,
}

[Singleton]
public class SortingManager : MonoBehaviour
{
    private static SortingManager singleton;
    private ArrayVisualizer visualizer;

    private void Start()
    {
        visualizer = FindAnyObjectByType<ArrayVisualizer>();
        singleton = FindAnyObjectByType<SortingManager>();
    }

    public static SortingManager GetSingleton()
    {
        return singleton;
    }

    private int[] GetNewArray(SortSettings settings)
    {
        return GetNewArray(settings.arraySize, settings.arrayType);
    }

    private int[] GetNewArray(int arraySize, ArrayType type)
    {
        int[] arr = new int[arraySize];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = arraySize - i;
        }

        if (type == ArrayType.Random)
        {
            RandomizeArray(arr);
        }

        return arr;
    }

    private void RandomizeArray(int[] arr)
    {
        System.Random rng = new();
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (arr[j], arr[i]) = (arr[i], arr[j]);
        }
    }

    public void StartSortingAnimation(SortSettings settings)
    {
        if (settings.arraySize <= 0)
        {
            settings.arraySize = 1;
        }

        int[] arr = GetNewArray(settings);

        switch (settings.sortType)
        {
            case SortType.BubbleSort:
                StartCoroutine(Sort_Animated.BubbleSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.SelectionSort:
                StartCoroutine(Sort_Animated.SelectionSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.InsertionSort:
                StartCoroutine(Sort_Animated.InsertionSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.QuickSort:
                StartCoroutine(Sort_Animated.QuickSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.MergeSort:
                StartCoroutine(Sort_Animated.MergeSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.HeapSort:
                StartCoroutine(Sort_Animated.HeapSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.CocktailSort:
                StartCoroutine(Sort_Animated.CocktailSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.BogoSort:
                StartCoroutine(Sort_Animated.BogoSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.PancakeSort:
                StartCoroutine(Sort_Animated.PancakeSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.BitonicSort:
                StartCoroutine(Sort_Animated.BitonicSort(visualizer, arr, settings.stepTimeMs));
                break;
            case SortType.RadixSort:
                StartCoroutine(Sort_Animated.RadixSort(visualizer, arr, settings.stepTimeMs));
                break;
        }
    }
    public long StartSortingNormal(SortSettings settings)
    {
        if (settings.arraySize <= 0) {
            return 0;
            }

        int[] arr = GetNewArray(settings);

        Stopwatch stopwatch = Stopwatch.StartNew();

        switch (settings.sortType)
        {
            case SortType.BubbleSort:
                Sort_Normal.BubbleSort(arr);
                break;
            case SortType.SelectionSort:
                Sort_Normal.SelectionSort(arr);
                break;
            case SortType.InsertionSort:
                Sort_Normal.InsertionSort(arr);
                break;
            case SortType.QuickSort:
                Sort_Normal.QuickSort(arr);
                break;
            case SortType.MergeSort:
                Sort_Normal.MergeSort(arr);
                break;
            case SortType.HeapSort:
                Sort_Normal.HeapSort(arr);
                break;
            case SortType.CocktailSort:
                Sort_Normal.CocktailSort(arr);
                break;
        }

        return stopwatch.ElapsedMilliseconds;
    }

    public void Stop()
    {
        StopAllCoroutines();
        visualizer.Reset();
    }
}

public struct SortSettings
{
    public SortType sortType;
    public ArrayType arrayType;
    public int arraySize;
    public int stepTimeMs;

    public SortSettings(SortType sortType, ArrayType arrayType, int arraySize, int stepTimeMs)
    {
        this.sortType = sortType;
        this.arrayType = arrayType;
        this.arraySize = arraySize;
        this.stepTimeMs = stepTimeMs;
    }
}