using System;
using System.Collections.Generic;
using PokerGame.Models;

namespace PokerGame.Model;

public class Deck
{
    private List<Card> cards;
    private static readonly string[] suits = {"Hearts","Diamods","Clubs","Spades"};
    private static readonly string[] ranks = {"2","3","4","5","6","7","8","9","10","J","Q","K","A",};
    private static readonly int[] values = {2,3,4,5,6,7,8,9,10,11,12,13,14};
    
    public Deck()
    {
        cards = new List<Card>();
        InitializeDeck();
        Shuffle();
    }

    private void InitializeDeck()
    {
        for(int i=0; i<suits.Length; i++)
        {
            for (int j=0; j<ranks.Length; j++)
            {
                cards.Add(new Card(suits[i],ranks[j],values[j]));
            }
        }
    }

    public void Shuffle()
    {
        Random rnd = new Random();
        for (int i = cards.Count-1; i > 0; i--)
        {
            int j =rnd.Next(i+1);
            var temp = cards[i];
            cards[i]=cards[j];
            cards[j] = temp;

        }
    }

    public List<Card> Deal(int count)
    {
        var dealtCards = cards.GetRange(0,count);
        cards.RemoveRange(0,count);
        return dealtCards;
    }
}