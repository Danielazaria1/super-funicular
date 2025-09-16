using System;

namespace Hangman5
{
    public class Word
    {
        private string theWord;
        private char[] displayWord;

        public Word(string _theWord)
        {
            theWord = _theWord;
            displayWord = new char[theWord.Length];
            for (int i = 0; i < theWord.Length; i++)
            {
                displayWord[i] = '_';
            }
        }

        public string GetDisplayWord()
        {
            return new string(displayWord);
        }

        public bool CheckLetter(char letter)
        {
            bool found = false;
            for (int i = 0; i < theWord.Length; i++)
            {
                if (theWord[i] == letter)
                {
                    displayWord[i] = letter;
                    found = true;
                }
            }
            return found;
        }

        public bool Check4Victory()
        {
            for (int i = 0; i < displayWord.Length; i++)
            {
                if (displayWord[i] == '_')
                    return false;
            }
            return true;
        }
    }
}

