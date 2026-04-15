using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;

namespace poker
{
    // Масти по порядку рядов в вашем атласе
    public enum Suit { Clubs, Diamonds, Hearts, Spades, Other }

    // Номиналы по порядку колонок
    public enum Rank { Ace, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

    public struct Card
    {
        public Suit Suit;
        public Rank Rank;
    }

    internal class Class1
    {
        const int CardWidth = 22;
        const int CardHeight = 32;
        const int Scale = 4; // Масштаб отображения

        private Bitmap cardAtlas;

        public Class1()
        {
            // Укажите ваш рабочий путь к файлу
            string path = @"D:\POKER\poker\atlas.png";
            if (System.IO.File.Exists(path))
                cardAtlas = new Bitmap(path);
        }

        // Удобный метод вызова через Масть и Номинал
        public Bitmap GetCard(Suit suit, Rank rank)
        {
            return GetCardFromAtlas((int)suit, (int)rank);
        }

        public Bitmap GetCardFromAtlas(int row, int column )
        {
            if (cardAtlas == null) return null;

            Bitmap card = new Bitmap(CardWidth * Scale, CardHeight * Scale);

            using (Graphics graphics = Graphics.FromImage(card))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

                // Ваша выверенная формула смещения
                int srcX = column * CardWidth + column + 1;
                int srcY = row * CardHeight + row + 1;

                if (row == 4) 
                {
                    srcY += 1; // Дополнительный сдвиг на 1 пиксель вниз для 5-го ряда
                }

                Rectangle sourceRect = new Rectangle(srcX, srcY, CardWidth, CardHeight);
                Rectangle destRect = new Rectangle(0, 0, card.Width, card.Height);

                graphics.DrawImage(cardAtlas, destRect, sourceRect, GraphicsUnit.Pixel);
            }
            return card;
        }

        public int GetHandValue(List<Card> hand)
        {
            if (hand == null || hand.Count < 5) return 0;

            // 1. Подготовка: Туз в покере обычно старше Короля (Rank 12 + 1 = 13)
            // Превращаем Rank в числа от 2 до 14 для удобства счета
            var cards = hand.Select(c => new {
                Suit = c.Suit,
                Value = (c.Rank == Rank.Ace) ? 14 : (int)c.Rank + 1
            }).OrderByDescending(c => c.Value).ToList();

            // 2. Группировка для поиска пар, сетов, каре
            var groups = cards.GroupBy(c => c.Value)
                              .OrderByDescending(g => g.Count())
                              .ThenByDescending(g => g.Key)
                              .ToList();

            // 3. Проверка на Флеш (5+ карт одной масти)
            var flushGroup = cards.GroupBy(c => c.Suit).FirstOrDefault(g => g.Count() >= 5);
            bool isFlush = flushGroup != null;

            // 4. Проверка на Стрит (учитываем Туза как 14 и как 1)
            var distinctValues = cards.Select(c => c.Value).Distinct().ToList();
            // Для "Колеса" (A-2-3-4-5) добавляем 1, если есть Туз (14)
            if (distinctValues.Contains(14)) distinctValues.Add(1);
            distinctValues = distinctValues.OrderByDescending(v => v).ToList();

            int straightHigh = 0;
            for (int i = 0; i <= distinctValues.Count - 5; i++)
            {
                if (distinctValues[i] - distinctValues[i + 4] == 4)
                {
                    straightHigh = distinctValues[i];
                    break;
                }
            }
            bool isStraight = straightHigh > 0;

            // 5. Проверка на Стрит-Флеш (самая мощная рука)
            if (isFlush && isStraight)
            {
                // Проверяем, есть ли внутри флешевых карт последовательность
                var flushCards = flushGroup.Select(c => c.Value).Distinct().ToList();
                if (flushCards.Contains(14)) flushCards.Add(1);
                flushCards = flushCards.OrderByDescending(v => v).ToList();

                for (int i = 0; i <= flushCards.Count - 5; i++)
                {
                    if (flushCards[i] - flushCards[i + 4] == 4)
                        return 9000000 + flushCards[i];
                }
            }

            // Каре (800)
            if (groups[0].Count() == 4)
                return 8000000 + groups[0].Key * 100 + groups.Last().Key;

            // Фулл-Хаус (700)
            if (groups[0].Count() == 3 && groups.Count >= 2 && groups[1].Count() >= 2)
                return 7000000 + groups[0].Key * 100 + groups[1].Key;

            // Флеш (600)
            if (isFlush) return 6000000 + flushGroup.Max(c => c.Value);

            // Стрит (500)
            if (isStraight) return 5000000 + straightHigh;

            // Сет (400) + два кикера
            if (groups[0].Count() == 3)
                return 4000000 + groups[0].Key * 10000 + groups[1].Key * 100 + groups[2].Key;

            // Две пары (300) + один кикер
            if (groups[0].Count() == 2 && groups.Count >= 2 && groups[1].Count() == 2)
                return 3000000 + groups[0].Key * 10000 + groups[1].Key * 100 + (groups.Count > 2 ? groups[2].Key : 0);

            // Пара (200) + три кикера
            if (groups[0].Count() == 2)
                return 2000000 + groups[0].Key * 10000 + groups[1].Key * 100 + groups[2].Key;

            return cards[0].Value * 10000 + cards[1].Value * 100 + cards[2].Value;
        }
    }
}
