using poker;
namespace poker;
public enum GameStage { PreFlop, Flop, Turn, River }
internal class Ai
{
    private readonly Random _rnd = new Random();
    Class1 evaluator = new Class1();
    public int balance;
    public int bet;

    public string Think(List<Card> hand, GameStage stage)
    {
        int score = evaluator.GetHandValue(hand);
        return GetAction(score, stage);
    }

    private string GetAction(int score, GameStage stage)
    {
        int bluffChance = _rnd.Next(1, 101);
        int aggressionMod = (stage == GameStage.PreFlop || stage == GameStage.Flop) ? 15 : 0;

        // 1. ОЧЕНЬ СИЛЬНЫЕ РУКИ (Фулл-Хаус, Каре, Стрит-Флеш)
        // Теперь это 7,000,000 и выше
        if (score >= 7000000) return "Raise";

        // 2. СИЛЬНЫЕ РУКИ (Стрит, Флеш)
        // От 5,000,000 до 6,999,999
        if (score >= 5000000)
            return (_rnd.Next(100) < 80) ? "Raise" : "Call";

        // 3. СРЕДНИЕ РУКИ (Сет, Две пары)
        // От 3,000,000 до 4,999,999
        if (score >= 3000000)
        {
            if (stage == GameStage.River) return "Call";
            return (_rnd.Next(100) < 40 + aggressionMod) ? "Raise" : "Call";
        }

        // 4. СЛАБЫЕ РУКИ (Пара)
        // От 2,000,000 до 2,999,999
        if (score >= 2000000)
        {
            if (bluffChance <= 10 + aggressionMod) return "Raise";
            if (bluffChance <= 60) return "Call";
            return (stage == GameStage.River) ? "Fold" : "Check";
        }

        // 5. ПУСТАЯ РУКА (Старшая карта)
        // Меньше 2,000,000
        if (stage == GameStage.Flop && bluffChance <= 20) return "Raise";
        if (stage == GameStage.River && bluffChance > 5) return "Fold";

        return "Fold";
    }
}