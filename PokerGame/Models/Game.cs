using System.Collections.Generic;
using System.Linq;
using PokerGame.Model;

namespace PokerGame.Models
{
    public class Game
    {
    public List<Player> Players { get; private set; }
    public Dealer Dealer { get; private set; }
    public int Pot { get; private set; } // Общий банк
    public int bigBlind = 10; // Размер большого блайнда
    public int currentBet = 0; // Текущая ставка для раунда
    public int dealerPosition = 0; // Позиция дилера

    public int currentPlayerPosition { get; private set; } 
    
    public List<string> Logs { get; private set; } = new List<string>();

        // Метод для добавления лога
        public void AddLog(string message)
        {
            Logs.Add(message);
            Console.WriteLine(message); // Вывод в консоль сервера
        }
        public Game(List<Player> players)
        {
            Players = players;
            Dealer = new Dealer();
            Pot = 0;
        }

       public void StartRound()
        {
            AddLog("Начало нового раунда!");

            Dealer.ResetCommunityCards();
            Dealer.ShuffleDeck();
            Pot = 0;
            currentBet = bigBlind;
            currentPlayerPosition = (dealerPosition + 3) % Players.Count;

            AddLog("Карты на столе сброшены и колода перемешана.");
            
            foreach (var player in Players)
            {
                player.Hand.Clear();
                player.IsFolded = false;
                player.CurrentBet = 0;
                Dealer.DealToPlayer(player);

                AddLog($"Игрок {player.Name} получил карты: {string.Join(", ", player.Hand)}");
            }

            SetBlinds();
            AddLog($"Блайнды установлены: Малый блайнд - {bigBlind/2}, Большой блайнд - {bigBlind}. Текущая ставка: {currentBet}");
            AddLog("Начинается первый этап торгов (Pre-Flop).");
        }

        public void SetBlinds()
        {     
            ResetBets();
            int smallBlindPosition = (dealerPosition + 1) % Players.Count;
            int bigBlindPosition = (dealerPosition + 2) % Players.Count;
            
            Players[smallBlindPosition].PlaceBet(bigBlind/2);
            Pot += bigBlind /2;
            Players[smallBlindPosition].CurrentBet = bigBlind / 2;
        
            Players[bigBlindPosition].PlaceBet(bigBlind);
            Pot += bigBlind;
            Players[bigBlindPosition].CurrentBet = bigBlind;

            currentBet = bigBlind;
        }
        
        public void PreFlopBetting()
        {
            PlaceBet();
            
        }
        public void FlopBetting()
        {
            PlaceBet();
        }
        public void TurnRiverBetting()
        {
            PlaceBet();
        }

        public void PlaceBet()
        {
            AddLog("Начало круга ставок.");
            int activePlayers = Players.Count(p => !p.IsFolded && p.Chips > 0);

            while (true)
            {
                // Получаем текущего игрока
                var currentPlayer = Players[currentPlayerPosition];
                AddLog($"Ходит игрок: {currentPlayer.Name}");

                if (currentPlayer.IsFolded || currentPlayer.Chips == 0)
                {
                    GetNextPlayer(); // Пропускаем, если игрок сбросил карты или без фишек
                    continue;
                }

                // Действие игрока (должно передаваться через контроллер)
                AddLog($"{currentPlayer.Name}, выбери действие: Call, Raise, Fold, Check, All-In");

                // Здесь обычно вызывается метод контроллера с действием игрока

                // Проверка завершения круга
                if (AllBetsEqual() && Players.All(p => p.IsFolded || p.CurrentBet >= currentBet))
                {
                    AddLog("Круг ставок завершен.");
                    break;
                }

                GetNextPlayer(); // Переход к следующему игроку
            }
        }
        public void Fold(Player player)
        {
            player.IsFolded = true;
            AddLog($"{player.Name} сбросил карты.");
        }
        public void AllIn(Player player)
        {
            int allInAmount = player.Chips;
            player.PlaceBet(allInAmount);
            Pot += allInAmount;

            AddLog($"{player.Name} идет ва-банк на {allInAmount}. Общий банк: {Pot}");

            if (player.CurrentBet > currentBet)
            {
                currentBet = player.CurrentBet; // Обновляем текущую ставку, если она выше
                AddLog($"Новая максимальная ставка: {currentBet}");
            }
        }
        public void Call(Player player)
        {
            int callAmount = currentBet - player.CurrentBet;
            if (callAmount > player.Chips) callAmount = player.Chips; // All-in, если недостаточно фишек

            player.PlaceBet(callAmount);
            Pot += callAmount;

            AddLog($"{player.Name} уравнивает ставку на {callAmount}. Общий банк: {Pot}");
        }
        // peredelaj
       public void Raise(Player player, int raiseAmount)
        {
            if (raiseAmount <= 0 || raiseAmount > player.Chips)
            {
                AddLog($"{player.Name} не может повысить ставку на {raiseAmount}. Недостаточно фишек.");
                return;
            }

            int totalBet = currentBet + raiseAmount;
            int raiseDiff = totalBet - player.CurrentBet;

            player.PlaceBet(raiseDiff);
            Pot += raiseDiff;

            currentBet = totalBet; // Обновляем текущую ставку
            AddLog($"{player.Name} повысил ставку до {totalBet}. Общий банк: {Pot}");
        }
       public bool AllBetsEqual()
        {
            var activePlayers = Players.Where(p => !p.IsFolded && p.Chips > 0).ToList();
            if (activePlayers.Count <= 1) return true; // Если один игрок остался, завершить круг

            int maxBet = activePlayers.Max(p => p.CurrentBet);
            return activePlayers.All(p => p.CurrentBet == maxBet);
        }
        public Player DetermineWinner() 
        { 
            var activePlayers = Players.Where(p => !p.IsFolded).ToList(); 
            var playerHands = new List<(Player Player, string HandRanking)>();
             foreach (var player in activePlayers) 
             {
                string hand = HandEvaluator.GetBestHand(player.Hand, Dealer.CommunityCards); 
                playerHands.Add((player, hand));
              } 
              var sortedPlayers = playerHands 
                .OrderByDescending(ph => HandEvaluator.CompareHands(ph.HandRanking, "High Card"))
                .ThenByDescending(ph => ph.Player.CurrentBet)
                .ToList();

                var winner = sortedPlayers.First().Player; 
                AddLog($"{winner.Name}, win with hand: {winner.Hand}");
                return winner;
        } 
        public Player GetNextPlayer()
        {
            do
            {
                currentPlayerPosition = (currentPlayerPosition + 1) % Players.Count;
            } while (Players[currentPlayerPosition].IsFolded || Players[currentPlayerPosition].Chips == 0);

            return Players[currentPlayerPosition];
        }

       public void ResetBets()
        {
            AddLog("Сброс текущих ставок...");
            foreach (var player in Players)
            {
                player.CurrentBet = 0;
            }
            currentBet = 0; // Сброс общей текущей ставки
        }

        public void DistributePot(Player winner) 
        { 
            int mainPot = Pot; Pot = 0; // Сбрасываем общий банк после его распределения 
            // Проверка, есть ли побочные банки 
            if (Players.Any(p => p.Chips == 0 && !p.IsFolded))
            {
                int sidePot = Players.Where(p => !p.IsFolded).Min(p => p.CurrentBet);
                mainPot -= sidePot;
                foreach (var player in Players.Where(p => !p.IsFolded))
                {
                    if (player.CurrentBet >= sidePot)
                    { 
                        player.Chips += sidePot; 
                    } 
                    else 
                    { 
                        player.Chips += mainPot; 
                    } 
                } AddLog($"{winner.Name} wins the main pot of {mainPot} chips!"); 
            } 
            else 
            { 
                winner.Chips += mainPot; AddLog($"{winner.Name} wins the pot of {mainPot} chips!"); 
            }
        }
    } 
}