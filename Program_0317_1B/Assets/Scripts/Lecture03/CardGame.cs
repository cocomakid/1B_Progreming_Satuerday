using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardGame : MonoBehaviour
{
    public List<Card> cards;
    private Card firstCard = null;
    private Card secondCard = null;

    // Update is called once per frame
    void Update()
    {
        
    }

    void Start()
    {
        StartGame();
    }

    private void StartGame()
    {
        List<int> randomPairNumbers = GeneratePairNumbers(cards.Count);

        for (int i = 0; i < cards.Count; ++i)
        {
            cards[i].SetCardNumber(randomPairNumbers[i]);
            cards[i].isClick = false;
        }
    }
    private void CheckCard()
    { // 두 카드가 맞는지?
        if (firstCard.cardNum == secondCard.cardNum)
        {
            firstCard.isMatched = true;
            secondCard.isMatched = true;

            firstCard.ChangeColor(Color.black);
            secondCard.ChangeColor(Color.black);

            firstCard = null;
            secondCard = null;
        }
        else
        {
            // 다시 원래대로
            // 지연
            Invoke("HideCard", 1.0f);
        }
    }

    private void HideCard()
    {
        firstCard.isClick = false;
        secondCard.isClick = false;

        firstCard = null;
        secondCard = null;
    }

    public void OnClickCard(Card card)
    {
        if (firstCard == null)
        {
            firstCard = card;
        }
        else
        {
            secondCard = card;
        }

        if (firstCard != null && secondCard != null)
        {
            CheckCard();
        }
    }

    List<int> GeneratePairNumbers(int cardCount)
    {
        // 페어 카드 넘버 생성
        // 10
        int pairCount = cardCount / 2;
        List<int> newCardNumbers = new List<int>();

        for (int i = 0; i < pairCount; ++i)
        {
            newCardNumbers.Add(i);
            newCardNumbers.Add(i);
        }

        // [0] [0] [1] [1] [2] [2] [3] [3]
        // 셔플
        for (int i = newCardNumbers.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            int temp = newCardNumbers[i];
            newCardNumbers[i] = newCardNumbers[rnd];
            newCardNumbers[rnd] = temp;
        }

        return newCardNumbers;
    }

}
