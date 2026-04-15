using static System.Windows.Forms.AxHost;

namespace poker;

public partial class Form : System.Windows.Forms.Form
{
    GameStage stage = new GameStage();
    Class1 myclass = new Class1();
    Deck deck = new Deck();
    List<Card> tableCards = new List<Card>();

    Ai re = new Ai();
    int re_bet = 0;
    int re_balance = 1000;
    Ai te = new Ai();
    int te_bet = 0;
    int te_balance = 1000;
    Ai le = new Ai();
    int le_bet = 0;
    int le_balance = 1000;

    int currentTurn = 0;
    bool[] isFolded = new bool[4];

    private readonly Random _rnd = new Random();

    static string[] directions = ["Bottom", "Right", "Top", "Left"];
    int bank = 0;
    int bet = 0;
    int BB = 50;
    int SB = 25;
    int ante = 10;
    int balance = 1000;
    int curbet = 25;
    string dealer = directions[0];

    public Form()
    {
        InitializeComponent();
    }

    private void updateUi()
    {
        trackBar1.Minimum = SB;
        trackBar1.Maximum = balance;
        labelBalance.Text = $"Balance: ${Convert.ToString(balance)}";
        labelAnte.Text = $"Ante: ${Convert.ToString(ante)}";
        labelBet.Text = $"${Convert.ToString(curbet)}";
        labelBank.Text = $"Bank: ${Convert.ToString(bank)}";
    }

    private void chechWin(Card playerCard1, Card playerCard2, Card[] tableCards)
    {
        List<Card> playerHand = new List<Card>();
        playerHand.Add(playerCard1); // Ваши переменные карт
        playerHand.Add(playerCard2);
        playerHand.AddRange(tableCards); // 5 карт со стола
        int score = myclass.GetHandValue(playerHand);
        if (score >= 900) labelStatus.Text = "Стрит-Флеш!";
        else if (score >= 800) labelStatus.Text = "Каре!";
        else if (score >= 700) labelStatus.Text = "Фулл-Хаус!";
        else if (score >= 600) labelStatus.Text = "Флеш!";
        else if (score >= 500) labelStatus.Text = "Стрит!";
        else if (score >= 400) labelStatus.Text = "Сет!";
        else if (score >= 300) labelStatus.Text = "Две пары!";
        else if (score >= 200) labelStatus.Text = "Пара!";
        else labelStatus.Text = "Старшая карта!";
    }
    Card top1 = new Card();
    Card top2 = new Card();
    Card right1 = new Card();
    Card right2 = new Card();
    Card left1 = new Card();
    Card left2 = new Card();
    Card playerCard1 = new Card();
    Card playerCard2 = new Card();
    private void preflop()
    {
        stage = GameStage.PreFlop;
        bank = ante * 4;
        balance -= ante;
        re_balance -= ante;
        te_balance -= ante;
        le_balance -= ante;

        updateUi();

        top1 = deck.DrawCard();
        top2 = deck.DrawCard();
        topCard1.Image = myclass.GetCard(Suit.Other, Rank.Three);
        topCard2.Image = myclass.GetCard(Suit.Other, Rank.Three);

        right1 = deck.DrawCard();
        right2 = deck.DrawCard();
        rigthCard1.Image = myclass.GetCard(Suit.Other, Rank.Three);
        rigthCard2.Image = myclass.GetCard(Suit.Other, Rank.Three);

        left1 = deck.DrawCard();
        left2 = deck.DrawCard();
        leftCard1.Image = myclass.GetCard(Suit.Other, Rank.Three);
        leftCard2.Image = myclass.GetCard(Suit.Other, Rank.Three);

        playerCard1 = deck.DrawCard();
        playerCard2 = deck.DrawCard();
        bottomCard1.Image = myclass.GetCard(playerCard1.Suit, playerCard1.Rank);
        bottomCard2.Image = myclass.GetCard(playerCard2.Suit, playerCard2.Rank);

        updateUi();
    }

    private void NextTurn()
    {
        currentTurn++;

        if (currentTurn > 3)
        {
            currentTurn = 0;
            return;
        }

        // Создаем список: две карты бота + все текущие карты на столе
        List<Card> currentHand = new List<Card>();

        if (currentTurn == 1)
        {
            currentHand.AddRange(new[] { right1, right2 });
            currentHand.AddRange(tableCards); // Добавит только те, что уже есть в списке
            AiMove(1, re, ref re_balance, ref re_bet, currentHand);
        }
        else if (currentTurn == 2)
        {
            currentHand.AddRange(new[] { top1, top2 });
            currentHand.AddRange(tableCards);
            AiMove(2, te, ref te_balance, ref te_bet, currentHand);
        }
        else if (currentTurn == 3)
        {
            currentHand.AddRange(new[] { left1, left2 });
            currentHand.AddRange(tableCards);
            AiMove(3, le, ref le_balance, ref le_bet, currentHand);
        }

        if (currentTurn != 0) NextTurn();
    }
    private void AiMove(int aiIndex, Ai bot, ref int botBalance, ref int botBet, List<Card> hand)
    {
        if (isFolded[aiIndex]) return;

        // Вызываем твой метод Ai.Think
        // Передаем ему карты (нужно хранить их в списках для каждого бота)
        string action = bot.Think(hand, stage);

        switch (action)
        {
            case "Raise":
                int raiseAmount = curbet + BB; // Пример логики рейза
                int diff = raiseAmount - botBet;
                botBalance -= diff;
                botBet = raiseAmount;
                curbet = raiseAmount;
                bank += diff;
                labelStatus.Text = $"Бот {aiIndex} поднял до {curbet}";
                break;

            case "Call":
                int callDiff = curbet - botBet;
                botBalance -= callDiff;
                botBet = curbet;
                bank += callDiff;
                labelStatus.Text = $"Бот {aiIndex} ответил (Call)";
                break;

            case "Fold":
                isFolded[aiIndex] = true;
                labelStatus.Text = $"Бот {aiIndex} спасовал (Fold)";
                // Здесь можно скрыть карты бота на форме
                break;

            case "Check":
                labelStatus.Text = $"Бот {aiIndex} сказал Чек";
                break;
        }
        updateUi();
    }

   
    private void flop()
    {
        tableCards.Add(deck.DrawCard());
        card1.Image = myclass.GetCard(tableCards[0].Suit, tableCards[0].Rank);
        tableCards.Add(deck.DrawCard());
        card2.Image = myclass.GetCard(tableCards[1].Suit, tableCards[1].Rank);
        tableCards.Add(deck.DrawCard());
        card3.Image = myclass.GetCard(tableCards[2].Suit, tableCards[2].Rank);
    }

    private void turn()
    {
        tableCards.Add(deck.DrawCard());
        card4.Image = myclass.GetCard(tableCards[3].Suit, tableCards[3].Rank);
    }

    private void river()
    {
        tableCards.Add(deck.DrawCard());
        card5.Image = myclass.GetCard(tableCards[4].Suit, tableCards[4].Rank);
    }
    private void startNewRound()
    {
        deck.Reset();
        card1.Image = null;
        card2.Image = null;
        card3.Image = null;
        card4.Image = null;
        card5.Image = null;

        dealer = directions[_rnd.Next(4)];
        preflop();
    }
    private void Form1_Load(object sender, EventArgs e)
    {
        startNewRound();
        updateUi();
    }
    private void trackBar1_Scroll(object sender, EventArgs e)
    {
        curbet = trackBar1.Value;
        updateUi();
    }

    private void buttonMinus_Click(object sender, EventArgs e)
    {
        curbet -= 1;
        if (curbet < 25) curbet = 25;
        trackBar1.Value = curbet;
        updateUi();
    }

    private void buttonPlus_Click(object sender, EventArgs e)
    {
        curbet += 1;
        if (curbet > balance) curbet = balance;
        trackBar1.Value = curbet;
        updateUi();
    }

    private void check_Click(object sender, EventArgs e)
    {
        NextTurn();

    }

    private void labelblind_Click(object sender, EventArgs e)
    {

    }

    private void button1_Click(object sender, EventArgs e)
    {
        flop();
        updateUi();
    }
}

