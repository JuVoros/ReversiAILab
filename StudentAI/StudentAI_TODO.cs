using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.IO.Pipes;
using FullSailAFI.GamePlaying.CoreAI;

namespace FullSailAFI.GamePlaying
{
    public class StudentAI : Behavior
    {
        TreeVisLib treeVisLib;  // lib functions to communicate with TreeVisualization
        bool visualizationFlag = false;  // turn this on to use tree visualization (which you will have to implement via the TreeVisLib API)
                                         // WARNING: Will hang program if the TreeVisualization project is not loaded!

        public StudentAI()
        {
            if (visualizationFlag == true)
            {
                if (treeVisLib == null)  // should always be null, but just in case
                    treeVisLib = TreeVisLib.getTreeVisLib();  // WARNING: Creation of this object will hang if the TreeVisualization project is not loaded!
            }
        }

        //
        // This function starts the look ahead process to find the best move
        // for this player color.

        public ComputerMove Run(int _nextColor, Board _board, int _lookAheadDepth)
        {

            double alpha = Double.NegativeInfinity;
            double beta = Double.PositiveInfinity;



            ComputerMove nextMove = GetBestMove(_nextColor, _board, _lookAheadDepth, alpha, beta);



            return nextMove;
        }


        // This function uses look ahead to evaluate all valid moves for a
        // given player color and returns the best move it can find. This
        // method will only be called if there is at least one valid move
        // for the player of the designated color.
        //
        private ComputerMove GetBestMove(int color, Board board, int depth, double alpha, double beta)
        {
            //TODO: the lab

            ComputerMove bestMove = null;
            double bestRank = color == 1 ? Double.NegativeInfinity : Double.PositiveInfinity;
            List<ComputerMove> ValidMoves = new List<ComputerMove>();

            for (int row = 0; row < Board.Width; row++)
            {
                for (int col = 0; col < Board.Height; col++)
                {
                    if (board.IsValidMove(color, row, col))
                    {

                        ValidMoves.Add(new ComputerMove(row, col));
                    }
                }
            }
            foreach (ComputerMove move in ValidMoves)
            {
                Board newBoard = new Board();
                newBoard.Copy(board);
                newBoard.MakeMove(color, move.row, move.col);

                if (newBoard.IsTerminalState() || depth == 0)
                {
                    move.rank = Evaluate(newBoard);
                }
                else if (depth > 0)
                {
                    move.rank = GetBestMove(GetNextPlayer(color, newBoard), newBoard, depth - 1, alpha, beta).rank;
                }

                if ((color == 1 && move.rank > bestRank) || (color == -1 && move.rank < bestRank))
                {
                    bestMove = move;
                    bestRank = move.rank;
                }

                if (color == 1)
                {
                    alpha = Math.Max(alpha, bestRank);
                }
                else
                {
                    beta = Math.Min(beta, bestRank);
                }

                if (alpha >= beta)
                {
                    break;
                }


            }

            //throw new NotImplementedException();
            return bestMove;
        }

        #region Recommended Helper Functions

        private int GetNextPlayer(int player, Board gameState)
        {
            if (gameState.HasAnyValidMove(-player))
            {
                return -player;

            }
            else
            {
                return player;
            }
        }

        private int Evaluate(Board _board)
        {
            //TODO: determine score based on position of pieces
            //tweak this
            int[,] multipliers = new int[,]
        {
       { 100, 10,  10,  10,  10,  10,  10, 100 },
       { 10 , 1,   1,   1,   1,   1,   1,  10 },
       { 10,  1,   1,   1,   1,   1,   1,  10 },
       { 10,  1,   1,   1,   1,   1,   1,  10 },
       { 10,  1,   1,   1,   1,   1,   1,  10 },
       { 10,  1,   1,   1,   1,   1,   1,  10 },
       { 10,  1,   1,   1,   1,   1,   1,  10 },
       { 100, 10,  10,  10,  10,  10,  10, 100 }
        };






            int num = 0;
            for (int i = 0; i < Board.Height; i++)
            {
                for (int j = 0; j < Board.Width; j++)
                {

                    int piece = _board[i, j];
                    int multiplier = multipliers[i, j];
                    num += piece * multiplier;
                }
            }

            if (_board.IsTerminalState())
            {
                if (num > 0)
                {
                    num += 10000;
                }
                else if (num < 0)
                {
                    num -= 10000;
                }
            }
            return num;
        }
        //  return ExampleAI.MinimaxAFI.EvaluateTest(_board); // TEST WITH THIS FIRST, THEN IMPLEMENT YOUR OWN EVALUATE


        #endregion

    }
}
