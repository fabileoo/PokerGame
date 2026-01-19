using System.Collections.Generic;
using System.Linq;

namespace PokerGame.Models
{
    public static class HandEvaluator
    {
        public static string GetBestHand(List<Card> playerCards, List<Card> communityCards)
        {
            var allCards = playerCards.Concat(communityCards).ToList();
            var allCombinations = GetCombinations(allCards, 5);

            string bestHand = "High Card";

            foreach (var combination in allCombinations)
            {
                string hand = EvaluateHand(combination);
                if (CompareHands(hand, bestHand) > 0)
                {
                    bestHand = hand;
                }
            }

            return bestHand;
        }

        private static List<List<Card>> GetCombinations(List<Card> cards, int combinationSize)
        {
            var results = new List<List<Card>>();
            GetCombinationsRecursive(cards, combinationSize, 0, new List<Card>(), results);
            return results;
        }

        private static void GetCombinationsRecursive(List<Card> cards, int combinationSize, int startIndex, List<Card> current, List<List<Card>> results)
        {
            if (current.Count == combinationSize)
            {
                results.Add(new List<Card>(current));
                return;
            }

            for (int i = startIndex; i < cards.Count; i++)
            {
                current.Add(cards[i]);
                GetCombinationsRecursive(cards, combinationSize, i + 1, current, results);
                current.RemoveAt(current.Count - 1);
            }
        }

        public static string EvaluateHand(List<Card> hand)
        {
            hand = hand.OrderBy(card => card.Value).ToList();

            if (IsRoyalFlush(hand)) return "Royal Flush";
            if (IsStraightFlush(hand)) return "Straight Flush";
            if (IsFourOfAKind(hand)) return "Four of a Kind";
            if (IsFullHouse(hand)) return "Full House";
            if (IsFlush(hand)) return "Flush";
            if (IsStraight(hand)) return "Straight";
            if (IsThreeOfAKind(hand)) return "Three of a Kind";
            if (IsTwoPair(hand)) return "Two Pair";
            if (IsOnePair(hand)) return "One Pair";

            return "High Card";
        }

        private static bool IsRoyalFlush(List<Card> hand)
        {
            return IsStraightFlush(hand) && hand.Min(card => card.Value) == 10;
        }

        private static bool IsStraightFlush(List<Card> hand)
        {
            return IsFlush(hand) && IsStraight(hand);
        }

        private static bool IsFourOfAKind(List<Card> hand)
        {
            return hand.GroupBy(card => card.Value).Any(group => group.Count() == 4);
        }

        private static bool IsFullHouse(List<Card> hand)
        {
            var groupedByValue = hand.GroupBy(card => card.Value).ToList();
            return groupedByValue.Count == 2 && 
           (groupedByValue[0].Count() == 3 && groupedByValue[1].Count() == 2 ||
            groupedByValue[0].Count() == 2 && groupedByValue[1].Count() == 3);
        }

        private static bool IsFlush(List<Card> hand)
        {
            return hand.All(card => card.Suit == hand[0].Suit);
        }

        private static bool IsStraight(List<Card> hand)
        {
            hand = hand.OrderBy(card => card.Value).ToList();
            for (int i = 0; i < hand.Count - 1; i++)
            {
                if (hand[i + 1].Value - hand[i].Value != 1)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsThreeOfAKind(List<Card> hand)
        {
            return hand.GroupBy(card => card.Value).Any(group => group.Count() == 3);
        }

        private static bool IsTwoPair(List<Card> hand)
        {
            return hand.GroupBy(card => card.Value).Count(group => group.Count() == 2) == 2;
        }

        private static bool IsOnePair(List<Card> hand)
        {
            return hand.GroupBy(card => card.Value).Any(group => group.Count() == 2);
        }

        internal static int CompareHands(string hand1, string hand2)
        {
            var handRanking = new Dictionary<string, int>
            {
                { "High Card", 1 },
                { "One Pair", 2 },
                { "Two Pair", 3 },
                { "Three of a Kind", 4 },
                { "Straight", 5 },
                { "Flush", 6 },
                { "Full House", 7 },
                { "Four of a Kind", 8 },
                { "Straight Flush", 9 },
                { "Royal Flush", 10 }
            };

            return handRanking[hand1].CompareTo(handRanking[hand2]);
        }
    }
}