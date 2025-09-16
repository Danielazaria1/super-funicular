using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman5
{
    public interface IHangmanUI
    {
        void DrawHangman(int misses);
        void UpdateLetters(char[] guessed);
        void UpdateDisplayWord(string dispWord);
        void DisableLetterButton(char letter, bool correct);
        void GameOver(bool victory, string word);
    }
}

