using System;
using System.Collections.Generic;

namespace Hangman5
{
    public class Dictionary
    {
        private List<string> wordList;
        private int current;
        private Random rand;

        public Dictionary()
        {
            wordList = new List<string>();
            rand = new Random();

            // מוסיפים מילים באותיות גדולות בלבד
            wordList.Add("COMPUTER");
            wordList.Add("PROGRAM");
            wordList.Add("HANGMAN");
            wordList.Add("PYRAMID");
            wordList.Add("SOFTWARE");

            Shuffle();
            current = 0;
        }

        private void Shuffle()
        {
            // ערבוב פשוט של הרשימה
            int n = wordList.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                string temp = wordList[i];
                wordList[i] = wordList[j];
                wordList[j] = temp;
            }
        }

        public string GetRandomWord()
        {
            if (current >= wordList.Count)
            {
                Shuffle();
                current = 0;
            }

            string word = wordList[current];
            current++;
            return word;
        }

        public int Size()
        {
            return wordList.Count;
        }
    }
}
