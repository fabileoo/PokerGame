using Microsoft.AspNetCore.Mvc;
using PokerGame.Models;
using System.Linq;


namespace PokerGame.Controllers
{
    public class GameController : Controller
    {
        private static Game? _currentGame;

        // Метод для старта игры
        [HttpPost]
        public IActionResult StartGame(string playerName, int numPlayers, int stackAmount)
        {
            // Создаем список игроков
            var players = new List<Player>
            {
                new Player(playerName, stackAmount, true) // Первый игрок - пользователь
            };

            // Добавляем ботов
            for (int i = 1; i < numPlayers; i++)
            {
                players.Add(new Player($"Bot {i}", stackAmount, false));
            }

            // Инициализируем игру
            _currentGame = new Game(players);

            // Переход на страницу игры
            return RedirectToAction("Index", "Game");
        }

        // Отображение текущей игры
        public IActionResult Index()
        {
            if (_currentGame == null)
            {
                return RedirectToAction("Index", "Home"); // Если игра не начата, вернуться на главную
            }

            // Передаем модель текущей игры
            return View(_currentGame);
        }

        // Запуск нового раунда
    [HttpPost]
        public IActionResult StartRound()
        {
            if (_currentGame == null)
            {
                return RedirectToAction("Index", "Home");
            }

            try
            {
                // Проверяем наличие игроков
                if (_currentGame.Players == null || !_currentGame.Players.Any())
                {
                    return BadRequest("No players available for the game.");
                }

                _currentGame.StartRound();

                bool roundComplete = _currentGame.AllBetsEqual();
                if (roundComplete)
                {
                    _currentGame.ResetBets();

                    if (!_currentGame.Dealer.CommunityCards.Any())
                    {
                        _currentGame.Dealer.DealFlop(); // Первый этап (Флоп)
                    }
                    else if (_currentGame.Dealer.CommunityCards.Count == 3)
                    {
                        _currentGame.Dealer.DealTurnRiver(); // Второй этап (Терн)
                    }
                    else if (_currentGame.Dealer.CommunityCards.Count == 4)
                    {
                        _currentGame.Dealer.DealTurnRiver(); // Третий этап (Ривер)
                    }
                    else
                    {
                        var winner = _currentGame.DetermineWinner();
                        _currentGame.DistributePot(winner);
                        return Ok(new
                        {
                            Message = $"{winner.Name} wins with {string.Join(", ", winner.Hand)}!",
                            Pot = _currentGame.Pot,
                            Players = _currentGame.Players.Select(p => new
                            {
                                p.Name,
                                p.Chips,
                                p.CurrentBet,
                                p.IsFolded
                            }),
                            CommunityCards = _currentGame.Dealer.CommunityCards.Select(c => c.ToString()).ToList(),
                            RoundComplete = true,
                            Winner = new
                            {
                                winner.Name,
                                Hand = winner.Hand.Select(c => c.ToString()).ToList()
                            }
                        });
                    }
                }

                return Ok(new
                {
                    Pot = _currentGame.Pot,
                    Players = _currentGame.Players.Select(p => new
                    {
                        p.Name,
                        p.Chips,
                        p.CurrentBet,
                        p.IsFolded
                    }),
                    CommunityCards = _currentGame.Dealer.CommunityCards.Select(c => c.ToString()).ToList(),
                    RoundComplete = roundComplete
                });
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                Console.WriteLine($"Ошибка в StartRound: {ex.Message}");
                return StatusCode(500, "An error occurred while starting the round.");
            }
        }


        // Получение состояния игры (для AJAX-запросов)
        [HttpGet]
        public IActionResult GetGameState()
        {
            if (_currentGame == null)
            {
                return NotFound("Game not started.");
            }

             return Json(new
             {
                Players = _currentGame.Players.Select(p => new
            {
                p.Name,
                p.Chips,
                p.CurrentBet,
                p.IsFolded,
                Hand = p.IsUser ? p.Hand.Select(c => c.ToString()).ToList() : null, // Отдаем только текущему пользователю его карты
                p.IsUser
            }),
            CommunityCards = _currentGame.Dealer.CommunityCards.Select(c => c.ToString()).ToList(),
            Pot = _currentGame.Pot,
            CurrentBet = _currentGame.currentBet,
            Logs = _currentGame.Logs
        });
        }

        // Обработка действий игрока
        [HttpPost]
       
        public IActionResult PlayerAction([FromBody] PlayerActionModel model)
        {
            if (_currentGame == null)
            {
                return BadRequest("Game not started.");
            }

            var player = _currentGame.Players.FirstOrDefault(p => p.Name == model.PlayerName);
            if (player == null)
            {
                return NotFound("Player not found.");
            }

            // Обрабатываем действие игрока
            switch (model.Action.ToLower())
            {
                case "call":
                    _currentGame.Call(player);
                    break;
                case "raise":
                    if (model.Amount <= 0)
                    {
                        return BadRequest("Raise amount must be greater than zero.");
                    }
                    _currentGame.Raise(player, model.Amount); 
                    break;
                case "fold":
                    _currentGame.Fold(player);
                    break;
                case "check":
                    if (player.CurrentBet < _currentGame.currentBet)
                    {
                        return BadRequest("Cannot check; you must call or raise.");
                    }
                    break;
                case "allin":
                    _currentGame.AllIn(player);
                    break;
                default:
                    return BadRequest("Invalid action.");
            }

            var nextPlayer = _currentGame.GetNextPlayer();
            Console.WriteLine($"Следующий игрок: {nextPlayer.Name}");

            // Проверяем, завершен ли этап ставок
            bool roundComplete = _currentGame.AllBetsEqual();

            if (roundComplete)
            {    _currentGame.ResetBets();
                // Переход к следующему этапу игры
                if (!_currentGame.Dealer.CommunityCards.Any())
                {
                    _currentGame.Dealer.DealFlop(); // Первый этап (Флоп)
                }
                else if (_currentGame.Dealer.CommunityCards.Count == 3)
                {
                    _currentGame.Dealer.DealTurnRiver(); // Второй этап (Терн)
                }
                else if (_currentGame.Dealer.CommunityCards.Count == 4)
                {
                    _currentGame.Dealer.DealTurnRiver(); // Третий этап (Ривер)
                }
                else
                {
                    // Этап ставок завершен, можно определить победителя
                    var winner = _currentGame.DetermineWinner();
                    _currentGame.DistributePot(winner);
                    return Ok(new
                    {
                        Message = $"{winner.Name} wins with {string.Join(", ", winner.Hand)}!",
                        Pot = _currentGame.Pot,
                        Players = _currentGame.Players.Select(p => new
                        {
                            p.Name,
                            p.Chips,
                            p.CurrentBet,
                            p.IsFolded
                        }),
                        CommunityCards = _currentGame.Dealer.CommunityCards.Select(c => c.ToString()).ToList(),
                        RoundComplete = true,
                        Winner = new
                        {
                            winner.Name,
                            Hand = winner.Hand.Select(c => c.ToString()).ToList()
                        }
                    });
                }
            }

            // Возвращаем текущее состояние игры
            return Ok(new
            {
                Pot = _currentGame.Pot,
                Players = _currentGame.Players.Select(p => new
                {
                    p.Name,
                    p.Chips,
                    p.CurrentBet,
                    p.IsFolded
                }),
                CommunityCards = _currentGame.Dealer.CommunityCards.Select(c => c.ToString()).ToList(),
                RoundComplete = roundComplete
            });
        }


        // Модель для действий игрока
        public class PlayerActionModel
        {
            public required string PlayerName { get; set; } // Имя игрока
            public required string Action { get; set; }    // Действие (call, raise, fold, check, allin)
            public int Amount { get; set; }       // Сумма для raise или all-in
        }
    }
}
