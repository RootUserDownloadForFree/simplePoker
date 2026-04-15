using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poker
{
    internal class Deck
    {
        private List<Card> cards = new List<Card>();
        private Random rnd = new Random();

        public Deck()
        {
            Reset();
        }

        // Заполняем колоду заново всеми 52 картами
        public void Reset()
        {
            cards.Clear();
            // Проходим по всем мастям (кроме Other) и номиналам
            for (int s = 0; s < 4; s++)
            {
                for (int r = 0; r < 13; r++)
                {
                    cards.Add(new Card { Suit = (Suit)s, Rank = (Rank)r });
                }
            }
            Shuffle();
        }

        // Перемешивание (алгоритм Фишера-Йетса)
        public void Shuffle()
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
        }

        // Взять одну карту из колоды
        public Card DrawCard()
        {
            if (cards.Count == 0) Reset(); // Если карты кончились, пересобираем
            Card card = cards[0];
            cards.RemoveAt(0);
            return card;
        }
    }
}
