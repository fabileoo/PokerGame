using System.Collections.Generic;

namespace PokerGame.Models;

public class Player
{
    public string Name{get;set;}
    public List<Card> Hand {get;set;}
    public int Chips {get;set;} // stek
    public int CurrentBet {get;set;}
    public bool IsFolded {get;set;}
    public bool IsUser {get;set;}

    
    public Player(string name,int initialChips, bool isuser)
    {
        Name = name;
        Chips = initialChips;
        Hand = new List<Card>();
        IsFolded = false;
        CurrentBet = 0;
        IsUser = isuser;
        
    }

    public void PlaceBet(int amount)
    {
        if (amount > Chips)
        throw new InvalidOperationException("Not enough chips to place this bet.");
        Chips -=amount;
        CurrentBet += amount;
    }

    public void Fold()
    {
        IsFolded = true;
    }
}