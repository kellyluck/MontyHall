namespace MontyHall
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }

        enum Result
        {
            Car,
            Goat,
            Invalid
        }
        private void btnGo_Click(object sender, EventArgs e)
        {
            int wins= 0;
            lstLog.Items.Clear();
            for (int i = 0; i < numTrials.Value; i++)
            {
                Log($"Trial {i + 1}:");
                Result result = PlayGameRound();
                Log($"  Result: {(result == Result.Car ? "Win" : "Lose")}");
                if (result == Result.Car) wins += 1;
                lblTotalWins.Text = $"Total Wins: {wins}";
                lblPercentageWins.Text = $"Win Percentage: {(wins / (i + 1.0) * 100):F2}%";
                Refresh();
            }
        }

        void Log(string msg)
        {
            lstLog.Items.Add(msg);
            lstLog.SelectedIndex = lstLog.Items.Count - 1; // Scroll to the latest entry
        }

        Result PlayGameRound()
        {
            // Step 1: Randomly place the car behind one of the three doors
            Random rand = new Random();
            Result[] doors = new Result[3] { Result.Goat, Result.Goat, Result.Goat };
            doors[rand.Next(0,2)] = Result.Car;
            Log($"  Car is behind door {Array.IndexOf(doors, Result.Car) + 1}");

            int firstGuess=rand.Next(0, 3); // Player's initial guess
            Log($"  Player's first guess: door {firstGuess + 1}");

            int revealedDoor = -1;
            while (revealedDoor == -1)
            {
                int doorToReveal = rand.Next(0, 3);
                if (doorToReveal != firstGuess && doors[doorToReveal] == Result.Goat)
                {
                    revealedDoor = doorToReveal;
                }
            }
            Log($"  Monty reveals door {revealedDoor + 1} with a goat");

            // Determine the remaining door (player switches)
            int secondGuess = 3 - firstGuess - revealedDoor;
            Log($"  Switches to door {secondGuess + 1}");

            return doors[secondGuess];
        }
    }
}
