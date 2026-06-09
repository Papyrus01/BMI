using System;

namespace BMI
{
    // Представляет одну запись в истории расчётов ИМТ.
    public class BMIRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public double BMI { get; set; }
        public string Category { get; set; }

        // Для отображения в списке
        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy HH:mm} | {HeightCm} см | {WeightKg} кг | ИМТ: {BMI:F1} | {Category}";
        }
    }
}