 // Глобальное определение playerAction
 function playerAction(playerName, action) {
    let amount = 0;
    if (action === 'raise') {
        amount = parseInt(prompt("Enter raise amount:"));
        if (isNaN(amount) || amount <= 0) {
            alert("Invalid raise amount");
            return;
        }
    }

    console.log(`Player action: ${action}`, { playerName, amount });

    fetch('@Url.Action("PlayerAction", "Game")', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            PlayerName: playerName,
            Action: action,
            Amount: amount || 0
        })
    })
    .then(response => {
        if (!response.ok) {
            throw new Error(`HTTP error! Status: ${response.status}`);
        }
        return response.json();
    })
    .then(data => {
        console.log("Player action processed:", data);
        updateGameState(data); // Обновляем состояние игры
    })
    .catch(error => console.error("Error processing player action:", error));
    location.reload();
}

function updateGameState(gameState) {
    // Обновляем состояние игры с полученными данными от сервера
    if (!gameState) {
        console.error("No game state data received.");
        return;
    }

    // Обновляем банк
    document.querySelector('.game-pot').innerText = `Pot: ${gameState.Pot}`;

    // Обновляем карты на столе
    const communityCardsContainer = document.querySelector('.community-cards');
    communityCardsContainer.innerHTML = '';
    if (gameState.CommunityCards && Array.isArray(gameState.CommunityCards)) {
        gameState.CommunityCards.forEach(card => {
            const cardElem = document.createElement('span');
            cardElem.classList.add('card');
            cardElem.innerText = card;
            communityCardsContainer.appendChild(cardElem);
        });
    } else {
        communityCardsContainer.innerText = 'No community cards dealt yet.';
    }

    // Обновляем данные игроков
    if (gameState.Players && Array.isArray(gameState.Players)) {
        gameState.Players.forEach(player => {
            const playerElem = document.querySelector(`.player[data-player="${player.Name}"]`);
            if (playerElem) {
                playerElem.querySelector('.player-stats').innerHTML = `
                    Chips: ${player.Chips}<br>
                    Bet: ${player.CurrentBet}<br>
                    ${player.IsFolded ? "<span style='color: red;'>Folded</span>" : ""}
                `;

                // Обновляем карты игрока
                const handElem = playerElem.querySelector('.player-hand');
                handElem.innerHTML = '';
                if (player.Hand && Array.isArray(player.Hand)) {
                    player.Hand.forEach(card => {
                        const cardElem = document.createElement('span');
                        cardElem.classList.add('card');
                        cardElem.innerText = card;
                        handElem.appendChild(cardElem);
                    });
                } else {
                    handElem.innerText = 'Hidden';
                }
            }
        });
    } else {
        console.error("Invalid or missing Players data in gameState.");
    }

    // Если этап завершен, запускаем следующий
    if (gameState.RoundComplete) {
        console.log("Round complete. Advancing to the next stage...");
        fetch('@Url.Action("StartRound", "Game")', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            }
        })
        .then(response => response.json())
        .then(nextStageData => {
            console.log("Next stage started:", nextStageData);
            updateGameState(nextStageData); // Обновляем состояние игры с новыми данными
        })
        .catch(error => console.error("Error advancing to the next stage:", error));
    }
}




// Старт раунда
document.addEventListener("DOMContentLoaded", () => {
    // Инициализация кнопок действий
    document.querySelectorAll('.action-buttons button').forEach(button => {
        button.addEventListener('click', (e) => {
            const action = e.target.getAttribute('data-action');
            const playerName = e.target.closest('.player').getAttribute('data-player');
            playerAction(playerName, action);
        });
    });

    // Функция для старта раунда
    document.getElementById("startRoundButton").addEventListener("click", () => {
        console.log("Starting round...");
        fetch('@Url.Action("StartRound", "Game")', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            }
        })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            console.log("Round started successfully:", data);
            updateGameState(data); // Обновляем состояние игры с новыми данными
        })
        .catch(error => {
            console.error("Error starting round:", error);
        });
        location.reload();
    });
});