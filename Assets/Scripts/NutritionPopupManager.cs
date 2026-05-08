using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public sealed class NutritionPopupManager : MonoBehaviour
{
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI nutritionText;
    [SerializeField] private TextMeshProUGUI totalText;

    public static NutritionPopupManager Instance { get; private set; }

    private CanvasGroup _canvasGroup;
    private Coroutine _hideCoroutine;

    private readonly struct NutritionData
    {
        public readonly int Calories;
        public readonly float Carbs, Fiber, Sugar, Protein, Fat, VitaminC, Potassium;

        public NutritionData(int calories, float carbs, float fiber, float sugar,
                             float protein, float fat, float vitaminC, float potassium)
        {
            Calories = calories; Carbs = carbs; Fiber = fiber; Sugar = sugar;
            Protein = protein; Fat = fat; VitaminC = vitaminC; Potassium = potassium;
        }
    }

    private struct NutritionTotals
    {
        public int Calories;
        public float Carbs, Fiber, Sugar, Protein, Fat, VitaminC, Potassium;

        public void Add(in NutritionData d)
        {
            Calories += d.Calories;
            Carbs += d.Carbs;
            Fiber += d.Fiber;
            Sugar += d.Sugar;
            Protein += d.Protein;
            Fat += d.Fat;
            VitaminC += d.VitaminC;
            Potassium += d.Potassium;
        }
    }

    private NutritionTotals _totals;

    private static readonly Dictionary<string, NutritionData> NutritionDB =
        new Dictionary<string, NutritionData>
        {
            { "Cherries",   new NutritionData(50,  12.2f, 1.6f, 8.5f,  0.8f, 0.3f, 7.0f,  222f) },
            { "Banana",     new NutritionData(89,  23.0f, 2.6f, 12.2f, 1.1f, 0.3f, 8.7f,  358f) },
            { "Orange",     new NutritionData(47,  11.8f, 2.4f, 9.4f,  0.9f, 0.1f, 53.2f, 181f) },
            { "Pineapple",  new NutritionData(50,  13.1f, 1.4f, 9.9f,  0.5f, 0.1f, 47.8f, 109f) },
            { "Watermelon", new NutritionData(30,  7.6f,  0.4f, 6.2f,  0.6f, 0.2f, 8.1f,  112f) },
        };

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        _canvasGroup = GetComponent<CanvasGroup>();
        SetCanvasGroupState(false);
    }

    public void Show(string fruitName)
    {
        if (!NutritionDB.TryGetValue(fruitName, out NutritionData data))
        {
            Debug.LogError($"Fruit key '{fruitName}' not found in NutritionDB.");
            return;
        }

        _totals.Add(data);
        UpdateTotalDisplay();

        nutritionText.text =
            $"<b>{fruitName}</b>  <size=70%>(per 100g)</size>\n\n" +
            $"Calories:      {data.Calories} kcal\n" +
            $"Carbs:         {data.Carbs}g\n" +
            $"Fiber:           {data.Fiber}g\n" +
            $"Sugar:          {data.Sugar}g\n" +
            $"Protein:       {data.Protein}g\n" +
            $"Fat:              {data.Fat}g\n" +
            $"Vitamin C:   {data.VitaminC}mg\n" +
            $"Potassium: {data.Potassium}mg";

        popupPanel.SetActive(true);
        SetCanvasGroupState(true);

        if (_hideCoroutine != null) StopCoroutine(_hideCoroutine);
        _hideCoroutine = StartCoroutine(AutoHide(60f));
    }

    public void Hide()
    {
        SetCanvasGroupState(false);
        popupPanel.SetActive(false);
    }

    public void ResetTotals()
    {
        _totals = default;
        UpdateTotalDisplay();
    }

    private void UpdateTotalDisplay()
    {
        if (totalText == null) return;
        totalText.text =
            $"<b>Session Totals</b>\n\n" +
            $"Calories:      {_totals.Calories} kcal\n" +
            $"Carbs:         {_totals.Carbs:F1}g\n" +
            $"Fiber:           {_totals.Fiber:F1}g\n" +
            $"Sugar:          {_totals.Sugar:F1}g\n" +
            $"Protein:       {_totals.Protein:F1}g\n" +
            $"Fat:              {_totals.Fat:F1}g\n" +
            $"Vitamin C:   {_totals.VitaminC:F1}mg\n" +
            $"Potassium: {_totals.Potassium:F1}mg";
    }

    private void SetCanvasGroupState(bool visible)
    {
        if (_canvasGroup == null) return;
        _canvasGroup.alpha = visible ? 1f : 0f;
        _canvasGroup.interactable = visible;
        _canvasGroup.blocksRaycasts = visible;
    }

    private IEnumerator AutoHide(float delay)
    {
        yield return new WaitForSeconds(delay);
        Hide();
    }
}