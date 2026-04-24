using System;

class TicTacToe
{
    static char[] board = {'1','2','3',
                           '4','5','6',
                           '7','8','9'};

    static char player = 'X';


    /**
    * Entry point of the program.
    * Handles game setup, main game loop, and replay logic.
    */
    static void Main()
    {
        
        Console.Title = "Tic Tac Toe";
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("\n=== Tic Tac Toe ===");

        bool inProgress = true;

        string? resp;
        do
        {
            Console.WriteLine("\nPlay against AI ? (y/n) :");
            resp = Console.ReadLine()?.ToLower();
        } while (resp != "y" && resp != "n"); 

        bool vsAI = resp == "y";

        while(inProgress)
        {
            Console.Clear();
            Console.WriteLine("\n=== Tic Tac Toe ===");
            Console.WriteLine("Player 1 = X  |  Player 2 = O\n");
            displayBoard();

            if (player == 'O' && vsAI)
            {
                aiMove();
            }
            else
            {
                makeAMove();
            }

            if (hasWon())
            {
                Console.Clear();
                displayBoard();
                Console.WriteLine($"\nPlayer {player} won !\n");
                inProgress = false;
            }
            else if (isTied())
            {
                Console.Clear();
                displayBoard();
                Console.WriteLine("\nDraw ! Well played everyone :)\n");
                inProgress = false;
            }
            else
            {
                player = (player == 'X') ? 'O' : 'X';
            }
        } 

        Console.Write("Would you like to play again ? (y/n) : ");
        string response = Console.ReadLine();
        if (response?.ToLower() == "y")
        {
            board = ['1', '2', '3', '4', '5', '6', '7', '8', '9'];
            player = 'X';
            Console.Clear();
            Main();
        }
        else
        {
            Console.WriteLine("\nThanks for playing !");
        }
    } // Main()


    /**
     * Displays game board.
     */
    static void displayBoard()
    {
        Console.WriteLine($" {board[0]} | {board[1]} | {board[2]}");
        Console.WriteLine("---|---|---");
        Console.WriteLine($" {board[3]} | {board[4]} | {board[5]}");
        Console.WriteLine("---|---|---");
        Console.WriteLine($" {board[6]} | {board[7]} | {board[8]}");
    } // displayBoard()
    

    /**
     * Asks player what cell they want to place their mark in,
     * places their mark in it if it's available.
     */
    static void makeAMove()
    {
        bool validMove = false;
        int cell; 
        Console.WriteLine($"\nPlayer {player}, choose a cell");
        
        while (!validMove)
        {
            try
            {
                cell = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Please enter a number.");
                continue;
            }

            if (cell >= 1 && cell <= 9)
            {
                int cellIndex = cell - 1;

                if (board[cellIndex] != 'X' && board[cellIndex] != 'O')
                {
                    board[cellIndex] = player;
                    validMove = true;
                }
                else
                {
                    Console.WriteLine("This cell is already taken");
                }

            }
            else
            {
                Console.WriteLine("Must be a number between 1 and 9.");
            }
        }
    } // makeAMove()


    /**
     * Looks for all available cells, then chooses one randomly.
     */
    static void aiMove()
    {
        List<int> availableCells = new List<int>();

        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] != 'X' && board[i] != 'O')
            {
                availableCells.Add(i);
            }
        }

        Random rdm = new Random();

        int randomIndex = rdm.Next(0, availableCells.Count);
        int cellIndex = availableCells[randomIndex];
        board[cellIndex] = 'O';

        Console.WriteLine($"\nAI plays cell {cellIndex + 1}.\n");
        Thread.Sleep(2000);
    } // aiMove()


    /**
     * Checks if the player has won the game,
     * by going through all possible win combinations.
     *
     * Returns true if the player has one of the win combinations , false otherwise
     */
    static bool hasWon()
    {
        int[,] winConditions = {
                    { 0, 1, 2 }, // 1st row
                    { 3, 4, 5 }, // 2nd row
                    { 6, 7, 8 }, // 3rd row
                    { 0, 3, 6 }, // 1st column
                    { 1, 4, 7 }, // 2nd column
                    { 2, 5, 8 }, // 3rd column
                    { 0, 4, 8 }, // \
                    { 2, 4, 6 }  // /
        };

        for (int i = 0; i < winConditions.GetLength(0); i++)
        {
            int a = winConditions[i, 0];
            int b = winConditions[i, 1];
            int c = winConditions[i, 2];

            if (board[a] == player &&
                board[b] == player &&
                board[c] == player)
            {
                return true;
            }
        }
        
        return false;
    } // hasWon()


    /**
     * Checks if the game is tied.
     * 
     * Returns true if there are no more available cells, false otherwise
     */
    static bool isTied ()
    {
        foreach (char c in board)
        {
            if (c != 'X' && c != 'O')
                return false;
        }
        return true;
    } // isTied()

} // TicTacToe