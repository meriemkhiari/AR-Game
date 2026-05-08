using System.Collections.Generic;

public static class FruitNutritionDatabase
{
    public sealed class NutritionData
    {
        public string FruitName;
        public float Calories;
        public float CarbohydratesG;
        public float FiberG;
        public float SugarG;
        public float ProteinG;
        public float FatG;
        public float VitaminCMg;
        public float PotassiumMg;
    }

    public static readonly Dictionary<string, NutritionData> Data = new Dictionary<string, NutritionData>
    {
        { "Cherry", new NutritionData { FruitName = "Cherry", Calories = 50, CarbohydratesG = 12.8f, FiberG = 1.6f, SugarG = 10.2f, ProteinG = 1f, FatG = 0.3f, VitaminCMg = 7f, PotassiumMg = 173f } },
        { "Banana", new NutritionData { FruitName = "Banana", Calories = 89, CarbohydratesG = 23f, FiberG = 2.6f, SugarG = 12f, ProteinG = 1.1f, FatG = 0.3f, VitaminCMg = 8.7f, PotassiumMg = 358f } },
        { "Orange", new NutritionData { FruitName = "Orange", Calories = 47, CarbohydratesG = 11.8f, FiberG = 2.4f, SugarG = 9.4f, ProteinG = 0.9f, FatG = 0.1f, VitaminCMg = 53.2f, PotassiumMg = 181f } },
        { "Pineapple", new NutritionData { FruitName = "Pineapple", Calories = 50, CarbohydratesG = 13.1f, FiberG = 1.4f, SugarG = 9.9f, ProteinG = 0.5f, FatG = 0.1f, VitaminCMg = 47.8f, PotassiumMg = 109f } },
        { "Watermelon", new NutritionData { FruitName = "Watermelon", Calories = 30, CarbohydratesG = 7.6f, FiberG = 0.4f, SugarG = 6.2f, ProteinG = 0.6f, FatG = 0.2f, VitaminCMg = 8.1f, PotassiumMg = 112f } }
    };
}