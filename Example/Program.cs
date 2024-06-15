// See https://aka.ms/new-console-template for more information

string[,] Board = new string[5,5];

Board[0, 0] = "w";
Board[0, 1] = "o";
Board[0, 2] = "r";
Board[0, 3] = "s";
Board[0, 4] = "t";

Board[1, 1] = "u";
Board[2, 1] = "r";

Board[1, 4] = "i";
Board[2, 4] = "m";
Board[3, 4] = "e";

Console.WriteLine(ScrambleBoardChecker.CheckBoard(Board));
