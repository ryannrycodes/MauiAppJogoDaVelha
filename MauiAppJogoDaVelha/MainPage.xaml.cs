namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (!string.IsNullOrEmpty(btn.Text))
                return;

            btn.Text = vez;
            btn.IsEnabled = false;

            // Alternar vez
            vez = (vez == "X") ? "O" : "X";

            VerificarGanhador();
        }

        void VerificarGanhador()
        {
            Button[,] botoes =
            {
                { btn10, btn11, btn12 },
                { btn20, btn21, btn22 },
                { btn30, btn31, btn32 }
            };

            // Verifica linhas
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(botoes[i, 0].Text) &&
                    botoes[i, 0].Text == botoes[i, 1].Text &&
                    botoes[i, 1].Text == botoes[i, 2].Text)
                {
                    DisplayAlert("Parabéns!", $"O jogador {botoes[i, 0].Text} ganhou!", "OK");
                    Zerar();
                    return;
                }
            }

            // Verifica colunas
            for (int j = 0; j < 3; j++)
            {
                if (!string.IsNullOrEmpty(botoes[0, j].Text) &&
                    botoes[0, j].Text == botoes[1, j].Text &&
                    botoes[1, j].Text == botoes[2, j].Text)
                {
                    DisplayAlert("Parabéns!", $"O jogador {botoes[0, j].Text} ganhou!", "OK");
                    Zerar();
                    return;
                }
            }

            // Verifica diagonais
            if (!string.IsNullOrEmpty(botoes[0, 0].Text) &&
                botoes[0, 0].Text == botoes[1, 1].Text &&
                botoes[1, 1].Text == botoes[2, 2].Text)
            {
                DisplayAlert("Parabéns!", $"O jogador {botoes[0, 0].Text} ganhou!", "OK");
                Zerar();
                return;
            }

            if (!string.IsNullOrEmpty(botoes[0, 2].Text) &&
                botoes[0, 2].Text == botoes[1, 1].Text &&
                botoes[1, 1].Text == botoes[2, 0].Text)
            {
                DisplayAlert("Parabéns!", $"O jogador {botoes[0, 2].Text} ganhou!", "OK");
                Zerar();
                return;
            }

            // Verifica empate
            bool empate = true;
            foreach (Button b in botoes)
            {
                if (string.IsNullOrEmpty(b.Text))
                {
                    empate = false;
                    break;
                }
            }

            if (empate)
            {
                DisplayAlert("Empate!", "Ninguém ganhou!", "OK");
                Zerar();
            }
        }

        void Zerar()
        {
            foreach (var view in Tabuleiro.Children)
            {
                if (view is Button btn)
                {
                    btn.Text = "";
                    btn.IsEnabled = true;
                }
            }

            vez = "X";
        }

        private void Reiniciar_Clicked(object sender, EventArgs e)
        {
            Zerar();
        }
    }
}