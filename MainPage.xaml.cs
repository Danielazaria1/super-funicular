using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;

namespace Hangman5
{
    public partial class MainPage : ContentPage, IHangmanUI
    {
        private GameManager gameManager;
        private Dictionary<char, Button> letterButtons;

        public MainPage()
        {
            InitializeComponent();
            InitializeLetterButtons();
            gameManager = new GameManager(this);
        }

        private void InitializeLetterButtons()
        {
            letterButtons = new Dictionary<char, Button>()
            {
                {'A', btnA}, {'B', btnB}, {'C', btnC}, {'D', btnD}, {'E', btnE}, {'F', btnF}, {'G', btnG},
                {'H', btnH}, {'I', btnI}, {'J', btnJ}, {'K', btnK}, {'L', btnL}, {'M', btnM}, {'N', btnN},
                {'O', btnO}, {'P', btnP}, {'Q', btnQ}, {'R', btnR}, {'S', btnS}, {'T', btnT},
                {'U', btnU}, {'V', btnV}, {'W', btnW}, {'X', btnX}, {'Y', btnY}, {'Z', btnZ}
            };
        }

        private void LetterClick(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                char letter = btn.Text[0];
                gameManager.GuessLetter(letter);
            }
        }

        private void OnRestartClicked(object sender, EventArgs e)
        {
            // Reset all buttons visually
            foreach (var btn in letterButtons.Values)
            {
                btn.IsEnabled = true;
                btn.BackgroundColor = Colors.LightGray; // מחזיר את הצבע הרגיל
                btn.TextColor = Colors.Black; // אם שינית את הצבע בטקסט, מחזיר אותו
            }

            gameManager.StartNewGame();
        }


        // IHangmanUI implementations
        public void DrawHangman(int misses)
        {
            HangmanImage.Source = $"hm{misses}.png"; // hm0.png..hm6.png
        }

        public void UpdateLetters(char[] guessed)
        {
            // לא חובה כרגע
        }

        public void UpdateDisplayWord(string dispWord)
        {
            WordDisplay.Text = string.Join(" ", dispWord.ToCharArray());
        }

        public void DisableLetterButton(char letter, bool correct)
        {
            if (letterButtons.ContainsKey(letter))
            {
                letterButtons[letter].IsEnabled = false;
                letterButtons[letter].BackgroundColor = correct ? Colors.Green : Colors.Red;
            }
        }

        public async void GameOver(bool victory, string word)
        {
            string message = victory ? "You won!" : $"You lost! The word was: {word}";
            await DisplayAlert("Game Over", message, "OK");

            // Disable all buttons
            foreach (var btn in letterButtons.Values)
            {
                btn.IsEnabled = false;
            }
        }
    }
}
