using System.Collections.Generic;
using PokerGame.Model;

namespace PokerGame.Models;

public class Dealer 
{
    private Deck _deck;
    public List<Card> CommunityCards {get;private set;} //TABLE

    public Dealer()
    {
        _deck = new Deck();
        CommunityCards = new List<Card>();
    }

    public void ShuffleDeck()
    {
        _deck.Shuffle();
    }

    public void DealToPlayer(Player player)
    {
        player.Hand.AddRange(_deck.Deal(2));
    }
    public void DealFlop()
    {
        CommunityCards.AddRange(_deck.Deal(3));
    }
    public void DealTurnRiver()
    {
        CommunityCards.AddRange(_deck.Deal(1));
    }

    public void ResetCommunityCards()
    {
        CommunityCards.Clear();
    }
}