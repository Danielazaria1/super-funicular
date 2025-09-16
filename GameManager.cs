using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Hangman5
{
    public class GameManager
    {
        private Word currentWord;
        private Dictionary dictionary;
        private IHangmanUI ui;
        private int misses;
        private const int MaxMisses = 6;

        public GameManager(IHangmanUI ui)
        {
            this.ui = ui;
            dictionary = new Dictionary();
            StartNewGame();
        }

        public void StartNewGame()
        {
            string word = dictionary.GetRandomWord();
            currentWord = new Word(word);
            misses = 0;
            ui.UpdateDisplayWord(currentWord.GetDisplayWord());
            ui.DrawHangman(misses);
        }

        public void GuessLetter(char letter)
        {
            if (currentWord.CheckLetter(letter))
            {
                ui.DisableLetterButton(letter, true);
            }
            else
            {
                misses++;
                ui.DisableLetterButton(letter, false);
                ui.DrawHangman(misses);
            }

            ui.UpdateDisplayWord(currentWord.GetDisplayWord());

            if (currentWord.Check4Victory())
            {
                ui.GameOver(true, null);
            }
            else if (misses >= MaxMisses)
            {
                ui.GameOver(false, currentWord.GetDisplayWord());
            }
        }
    }
}

