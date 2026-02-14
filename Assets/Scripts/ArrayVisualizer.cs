using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ArrayVisualizer : MonoBehaviour
{
    [SerializeField] private Vector2 view_size = Vector2.one;
    [SerializeField] private Sprite sprite;

    private AudioSource audio_source;
    private List<GameObject> arrayElements = new List<GameObject>();
    private int currentHighlightIndex = -1;

    private void Start()
    {
        audio_source = FindAnyObjectByType<AudioSource>();
    }

    public void VisualizeArray(int[] array, int indexToHighlight)
    {
        if (currentHighlightIndex > array.Length)
        {
            currentHighlightIndex = -1;
        }

        for (int i = 0; i < array.Length; i++)
        {
            if (i >= arrayElements.Count)
            {
                arrayElements.Add(CreateNewArrayElement(i, array[i], array.Max(), array.Length));
            }
            else
            {
                UpdateArrayElement(arrayElements[i], i, array[i], array.Max(), array.Length);
            }

            if (indexToHighlight == -1)
            {
                if (currentHighlightIndex != -1)
                {
                    RemoveHighlightElement(currentHighlightIndex);
                    currentHighlightIndex = -1;
                }
            }
            else if (i == indexToHighlight)
            {
                HighlightElement(i);

                if (currentHighlightIndex != -1)
                {
                    RemoveHighlightElement(currentHighlightIndex);
                }
                currentHighlightIndex = i;  
            }
        }


        if (indexToHighlight >= 0 && indexToHighlight < array.Length)
        {
            UpdateAndPlayAudio(array[indexToHighlight], array.Max());
        }
    }



    private void UpdateAndPlayAudio(int val, int maxVal)
    {
        audio_source.pitch = Utils.MapValue(val, maxVal, 3f);
        audio_source.Play();
    }

    private void ChangeElementColor(int index, Color color)
    {
        arrayElements[index].GetComponent<SpriteRenderer>().color = color;
        
    }
    private void HighlightElement(int index)
    {
        ChangeElementColor(index, Color.red);
    }
    private void RemoveHighlightElement(int index)
    {
        ChangeElementColor(index, Color.white);
    }


    private GameObject CreateNewArrayElement(int index, int value, int max_value, int max_count)
    {
        GameObject elementObject = new GameObject($"Array element ({value})");
        elementObject.transform.SetParent(transform);

        SpriteRenderer renderer = elementObject.GetOrAddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Color.white;

        UpdateArrayElement(elementObject, index, value, max_value, max_count);

        return elementObject;
    }

    private void UpdateArrayElement(GameObject elementObject, int index, int value, int max_value, int max_count)
    {
        float size_x = view_size.x / max_count;
        float size_y = view_size.y / max_value;
        float x = -view_size.x / 2 + size_x / 2 + size_x * index;
        float y = -view_size.y / 2 + size_y * value / 2;
        elementObject.transform.localPosition = new Vector2(x, y);
        elementObject.transform.localScale = new Vector3(size_x, size_y * value);
    }

    public void Reset()
    {
        foreach (GameObject obj in arrayElements)
        {
            Destroy(obj);
        }
        arrayElements = new();
        currentHighlightIndex = -1;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, view_size);
    }
}
